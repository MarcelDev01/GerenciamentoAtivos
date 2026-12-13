using GerenciamentoAtivos.Service.DTO_s.Auth;
using GerenciamentoAtivos.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace GerenciamentoAtivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("registrar")]
        [AllowAnonymous]
        public async Task<IActionResult> Registrar([FromBody] CriarUsuarioDto request)
        {
            try
            {
                await authService.RegistrarAsync(request);
                return Ok(new { message = "Usuário cadastrado com sucesso." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthDto>> Login([FromBody] LoginDto request)
        {
            try
            {
                var response = await authService.LoginAsync(request);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("verificar-2fa")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthDto>> VerificarDoisFatores([FromBody] VerificarDoisFatoresDto request)
        {
            try
            {
                var response = await authService.VerificarDoisFatoresAsync(request);
                return Ok(response);
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityTokenException)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpGet("2fa/setup")]
        [Authorize]
        public async Task<ActionResult<SetupDoisFatoresDto>> GerarSetupDoisFatores()
        {
            var usuarioId = ObterUsuarioIdLogado();
            var setup = await authService.GerarSetupDoisFatoresAsync(usuarioId);
            return Ok(setup);
        }

        [HttpPost("2fa/ativar")]
        [Authorize]
        public async Task<IActionResult> AtivarDoisFatores([FromBody] ConfigurarDoisFatoresDto request)
        {
            try
            {
                var usuarioId = ObterUsuarioIdLogado();
                await authService.AtivarDoisFatoresAsync(usuarioId, request.Codigo);
                return Ok(new { message = "Autenticação em dois fatores ativada com sucesso." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("2fa/desativar")]
        [Authorize]
        public async Task<IActionResult> DesativarDoisFatores([FromBody] ConfigurarDoisFatoresDto request)
        {
            try
            {
                var usuarioId = ObterUsuarioIdLogado();
                await authService.DesativarDoisFatoresAsync(usuarioId, request.Codigo);
                return Ok(new { message = "Autenticação em dois fatores desativada." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private Guid ObterUsuarioIdLogado()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("Usuário não identificado no token.");

            return Guid.Parse(idClaim);
        }
    }
}
