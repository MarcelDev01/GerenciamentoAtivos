using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GerenciamentoAtivos.Domain.Interfaces;
using GerenciamentoAtivos.Domain.Models;
using GerenciamentoAtivos.Service.DTO_s.Auth;
using GerenciamentoAtivos.Service.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OtpNet;

namespace GerenciamentoAtivos.Service.Services
{
    public class AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration) : IAuthService
    {
        public async Task RegistrarAsync(CriarUsuarioDto usuario)
        {
            var emailFormatado = usuario.Email.Trim().ToLower();
            var existente = await usuarioRepository.GetByEmailAsync(emailFormatado);

            if (existente is not null)
                throw new ArgumentException("Já existe um usuário cadastrado com este email!");

            var usuarioNovo = new Usuario
            {
                Nome = usuario.Nome.Trim(),
                Email = emailFormatado,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(usuario.Senha),
                TwoFactorEnabled = false
            };

            await usuarioRepository.AddAsync(usuarioNovo);
            await usuarioRepository.SaveChangesAsync();
        }

        public async Task<AuthDto> LoginAsync(LoginDto login)
        {
            var usuario = await usuarioRepository.GetByEmailAsync(login.Email.Trim().ToLower());

            if (usuario is null || !BCrypt.Net.BCrypt.Verify(login.Senha, usuario.SenhaHash))
                throw new UnauthorizedAccessException("E-mail ou senha inválidos.");

            // Se o 2FA estiver ativo, gera um token temporário curto (5 minutos)
            if (usuario.TwoFactorEnabled)
            {
                var tokenTemporario = GerarToken(usuario, isTempTwoFactor: true, minutosExpiracao: 5);
                return new AuthDto
                {
                    RequerDoisFatores = true,
                    TokenTemporario = tokenTemporario,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    DoisFatoresAtivo = true
                };
            }

            var token = GerarToken(usuario, isTempTwoFactor: false, minutosExpiracao: 480);
            return new AuthDto
            {
                RequerDoisFatores = false,
                Token = token,
                Nome = usuario.Nome,
                Email = usuario.Email,
                DoisFatoresAtivo = false
            };
        }

        public async Task<AuthDto> VerificarDoisFatoresAsync(VerificarDoisFatoresDto request)
        {
            var usuarioId = ValidarTokenTemporario(request.TokenTemporario);
            var usuario = await usuarioRepository.GetByIdAsync(usuarioId)
                ?? throw new UnauthorizedAccessException("Usuário não encontrado.");

            if (string.IsNullOrEmpty(usuario.TwoFactorSecret) || !ValidarCodigoTotp(usuario.TwoFactorSecret, request.Codigo))
                throw new UnauthorizedAccessException("Código 2FA inválido ou expirado.");

            var token = GerarToken(usuario, isTempTwoFactor: false, minutosExpiracao: 480);
            return new AuthDto
            {
                RequerDoisFatores = false,
                Token = token,
                Nome = usuario.Nome,
                Email = usuario.Email,
                DoisFatoresAtivo = usuario.TwoFactorEnabled
            };
        }

        public async Task<SetupDoisFatoresDto> GerarSetupDoisFatoresAsync(Guid usuarioId)
        {
            var usuario = await usuarioRepository.GetByIdAsync(usuarioId)
                ?? throw new KeyNotFoundException("Usuário não encontrado.");

            var secretBytes = KeyGeneration.GenerateRandomKey(20);
            var base32Secret = Base32Encoding.ToString(secretBytes);

            usuario.TwoFactorSecret = base32Secret;
            usuarioRepository.Update(usuario);

            var otpAuthUri = $"otpauth://totp/GerenciamentoAtivos:{Uri.EscapeDataString(usuario.Email)}?secret={base32Secret}&issuer=GerenciamentoAtivos";

            return new SetupDoisFatoresDto
            {
                ChaveSecreta = base32Secret,
                UriAutenticador = otpAuthUri
            };
        }

        public async Task AtivarDoisFatoresAsync(Guid usuarioId, string codigo)
        {
            var usuario = await usuarioRepository.GetByIdAsync(usuarioId)
                ?? throw new KeyNotFoundException("Usuário não encontrado.");

            if (string.IsNullOrEmpty(usuario.TwoFactorSecret) || !ValidarCodigoTotp(usuario.TwoFactorSecret, codigo))
                throw new ArgumentException("Código inválido. Verifique o aplicativo autenticador.");

            usuario.TwoFactorEnabled = true;
            usuarioRepository.Update(usuario);
        }

        public async Task DesativarDoisFatoresAsync(Guid usuarioId, string codigo)
        {
            var usuario = await usuarioRepository.GetByIdAsync(usuarioId)
                ?? throw new KeyNotFoundException("Usuário não encontrado.");

            if (string.IsNullOrEmpty(usuario.TwoFactorSecret) || !ValidarCodigoTotp(usuario.TwoFactorSecret, codigo))
                throw new ArgumentException("Código inválido para desativar o 2FA.");

            usuario.TwoFactorEnabled = false;
            usuario.TwoFactorSecret = null;
            usuarioRepository.Update(usuario);
        }

        private static bool ValidarCodigoTotp(string base32Secret, string codigo)
        {
            var secretBytes = Base32Encoding.ToBytes(base32Secret);
            var totp = new Totp(secretBytes);
            return totp.VerifyTotp(codigo.Trim(), out _, new VerificationWindow(previous: 1, future: 1));
        }

        private string GerarToken(Usuario usuario, bool isTempTwoFactor, int minutosExpiracao)
        {
            var jwtKey = configuration["Jwt:Key"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Email, usuario.Email),
            new(ClaimTypes.Name, usuario.Nome),
            new("stage", isTempTwoFactor ? "2fa_pending" : "authenticated")
        };

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(minutosExpiracao),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private Guid ValidarTokenTemporario(string tokenTemporario)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtKey = configuration["Jwt:Key"]!;
            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidateIssuer = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = configuration["Jwt:Audience"],
                ClockSkew = TimeSpan.Zero
            };

            var principal = handler.ValidateToken(tokenTemporario, parameters, out _);
            var stage = principal.FindFirst("stage")?.Value;

            if (stage != "2fa_pending")
                throw new SecurityTokenException("Token inválido para validação 2FA.");

            var idClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(idClaim!);
        }
    }
}
