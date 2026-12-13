using GerenciamentoAtivos.Service.DTO_s.Administradora;
using GerenciamentoAtivos.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoAtivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdministradoraController(IAdministradoraService administradoraService) : ControllerBase
    {
        [Authorize]
        [HttpGet("Administradoras/")]
        public async Task<IActionResult> Administradoras()
        {
            var result = await administradoraService.Administradoras();
            return Ok(result);
        }

        [Authorize]
        [HttpGet("AdministradoraByID/{id:guid}")]
        public async Task<IActionResult> AdministradoraById(Guid id)
        {
            var result = await administradoraService.AdministradoraById(id);

            if (result == null)
                return NotFound(new { mensagem = "Administradora não encontrada." });

            return Ok(result);
        }

        [Authorize]
        [HttpPost("CriarAdministradora/")]
        public async Task<IActionResult> Create([FromBody] CriarAdministradoraDto data)
        {
            if (data == null)
                return BadRequest();

            var administradora = await administradoraService.Create(data);

            return Ok(administradora);
        }

        [Authorize]
        [HttpPatch("AtualizarAdministradora/")]
        public async Task<IActionResult> Update([FromBody] AtualizarAdministradoraDto data)
        {
            if (data == null)
                return BadRequest();

            var result = await administradoraService.Update(data);

            if (!result)
                return NotFound(new { mensagem = "Administradora não encontrada para atualização." });

            return Ok();
        }

        [Authorize]
        [HttpDelete("ExcluirAdministradora/{id}")]
        public async Task<IActionResult> DeleteById(Guid id)
        {
            var result = await administradoraService.DeleteById(id);

            if (!result)
                return NotFound(new { mensagem = "Administradora não encontrada para exclusão." });

            return Ok(result);
        }
    }
}
