using Microsoft.AspNetCore.Mvc;
using ContratacaoApp.Core.Services;

namespace ContratacaoApp.API.Controllers
{
    [ApiController]
    [Route("api/contratacoes")]
    public class ContratacaoController : ControllerBase
    {
        private readonly ContratacaoService _contratacaoService;

        public ContratacaoController(ContratacaoService contratacaoService)
        {
            _contratacaoService = contratacaoService;
        }

        [HttpPost("{id}")]
        public async Task<ActionResult<string>> ContratarProposta(int id)
        {
            var resultado = await _contratacaoService.ContratarProposta(id);
            return Ok(resultado);
        }
    }
}