using GerenciamentoAtivos.Domain.Models;
using GerenciamentoAtivos.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoAtivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LookupController(ILookupService lookupService) : ControllerBase
    {
        [Authorize]
        [HttpGet("Segmentos")]
        public async Task<IActionResult> GetSegmentos()
        {
            var result = await lookupService.GetLookupAsync<Segmento>();
            return Ok(result);
        }

        [Authorize]
        [HttpGet("Administradoras")]
        public async Task<IActionResult> GetAdministradoras()
        {
            var result = await lookupService.GetLookupAsync<Administradora>();
            return Ok(result);
        }
    }
}
