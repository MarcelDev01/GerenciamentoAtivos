using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciamentoAtivos.Service.DTO_s.Auth
{
    public class AuthDto
    {
        public bool RequerDoisFatores { get; set; }
        public string? Token { get; set; }
        public string? TokenTemporario { get; set; }
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public bool DoisFatoresAtivo { get; set; }
    }
}
