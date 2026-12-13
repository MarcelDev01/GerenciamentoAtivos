using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GerenciamentoAtivos.Service.DTO_s.Auth
{
    public class ConfigurarDoisFatoresDto
    {
        [Required(ErrorMessage = "O código de verificação é obrigatório.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "O código deve conter 6 dígitos.")]
        public string Codigo { get; set; } = string.Empty;
    }
}
