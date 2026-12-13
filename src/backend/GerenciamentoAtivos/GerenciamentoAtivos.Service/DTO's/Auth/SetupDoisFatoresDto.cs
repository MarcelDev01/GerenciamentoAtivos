using System;
using System.Collections.Generic;
using System.Text;

namespace GerenciamentoAtivos.Service.DTO_s.Auth
{
    public class SetupDoisFatoresDto
    {
        public string ChaveSecreta { get; set; } = string.Empty;
        public string UriAutenticador { get; set; } = string.Empty;
    }
}
