using GerenciamentoAtivos.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciamentoAtivos.Domain.Interfaces
{
    public interface IUsuarioRepository : IBaseRepository<Usuario>
    {
        Task<Usuario?> GetByEmailAsync(string email);
    }
}
