using GerenciamentoAtivos.Domain.Models;

namespace GerenciamentoAtivos.Domain.Interfaces
{
    public interface IAtivoRepository : IBaseRepository<Ativo>
    {
        Task<IEnumerable<Ativo>> GetAllAtivosAsync();
        Task<Ativo?> GetByIdAtivoAsync(Guid id);
    }
}
