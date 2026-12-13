using GerenciamentoAtivos.Service.DTO_s.Segmento;
using GerenciamentoAtivos.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoAtivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SegmentoController(ISegmentoService segmentoService) : ControllerBase
    {
        [Authorize]
        [HttpGet("Segmentos/")]
        public async Task<IActionResult> Segmentos()
        {
            var result = await segmentoService.Segmentos();
            return Ok(result);
        }

        [Authorize]
        [HttpGet("SegmentoByID/{id:guid}")]
        public async Task<IActionResult> SegmentoById(Guid id)
        {
            var result = await segmentoService.SegmentoById(id);

            if (result == null)
                return NotFound(new { mensagem = "Segmento não encontrado." });

            return Ok(result);
        }

        [Authorize]
        [HttpPost("CriarSegmento/")]
        public async Task<IActionResult> Create([FromBody] CriarSegmentoDto data)
        {
            if (data == null)
                return BadRequest();

            var segmento = await segmentoService.Create(data);

            return Ok(segmento);
        }

        [Authorize]
        [HttpPatch("AtualizarSegmento/")]
        public async Task<IActionResult> Update([FromBody] AtualizarSegmentoDto data)
        {
            if (data == null)
                return BadRequest();

            var result = await segmentoService.Update(data);

            if (!result)
                return NotFound(new { mensagem = "Segmento não encontrado para atualização." });

            return Ok();
        }

        [Authorize]
        [HttpDelete("ExcluirSegmento/{id}")]
        public async Task<IActionResult> DeleteById(Guid id)
        {
            var result = await segmentoService.DeleteById(id);

            if (!result)
                return NotFound(new { mensagem = "Segmento não encontrado para exclusão." });

            return Ok();
        }
    }
}
