using GerenciamentoAtivos.Service.DTO_s.Ativo;
using GerenciamentoAtivos.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoAtivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AtivoController(IAtivoService ativoService) : ControllerBase
    {
        [Authorize]
        [HttpGet("Ativos/")]
        public async Task<IActionResult> Ativos()
        {
            var result = await ativoService.Ativos();
            return Ok(result);
        }

        [Authorize]
        [HttpGet("AtivoByID/{id:guid}")]
        public async Task<IActionResult> AtivoById(Guid id)
        {
            var result = await ativoService.AtivoById(id);

            if (result == null)
                return NotFound(new { mensagem = "Ativo não encontrado." });

            return Ok(result);
        }

        [Authorize]
        [HttpPost("CriarAtivo/")]
        public async Task<IActionResult> Create([FromBody] CriarAtivoDto data)
        {
            if (data == null)
                return BadRequest();

            var ativo = await ativoService.Create(data);

            return Ok(ativo);
        }

        [Authorize]
        [HttpPatch("AtualizarAtivo/")]
        public async Task<IActionResult> Update([FromBody] AtualizarAtivoDto data)
        {
            if (data == null)
                return BadRequest();

            var result = await ativoService.Update(data);

            if (!result)
                return NotFound(new { mensagem = "Segmento não encontrado para atualização." });

            return Ok();
        }

        [Authorize]
        [HttpDelete("ExcluirAtivo/{id}")]
        public async Task<IActionResult> DeleteById(Guid id)
        {
            var result = await ativoService.DeleteById(id);

            if (!result)
                return NotFound(new { mensagem = "Ativo não encontrado para exclusão." });

            return Ok(result);
        }
    }
}
