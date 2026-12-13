using GerenciamentoAtivos.Service.DTO_s.Auth;

namespace GerenciamentoAtivos.Service.Interfaces
{
    public interface IAuthService
    {
        Task RegistrarAsync(CriarUsuarioDto usuario);
        Task<AuthDto> LoginAsync(LoginDto login);
        Task<AuthDto> VerificarDoisFatoresAsync(VerificarDoisFatoresDto data);
        Task<SetupDoisFatoresDto> GerarSetupDoisFatoresAsync(Guid usuarioId);
        Task AtivarDoisFatoresAsync(Guid usuarioId, string codigo);
        Task DesativarDoisFatoresAsync(Guid usuarioId, string codigo);
    }
}
