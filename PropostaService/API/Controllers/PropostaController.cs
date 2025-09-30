using Microsoft.AspNetCore.Mvc;
using PropostaApp.Core.Entities;
using PropostaApp.Core.Services;

namespace PropostaApp.API.Controllers
{
    [ApiController]
    [Route("api/propostas")]
    public class PropostaController : ControllerBase
    {
        private readonly IPropostaService _propostaService;

        public PropostaController(IPropostaService propostaService)
        {
            _propostaService = propostaService;
        }

        [HttpPost]
        public async Task<ActionResult<Proposta>> CriarProposta([FromBody] Proposta proposta)
        {
            var createdProposta = await _propostaService.CriarProposta(proposta);
            return CreatedAtAction(nameof(ListarPropostas), new { id = createdProposta.Id }, createdProposta);
        }

        [HttpGet]
        public async Task<ActionResult<List<Proposta>>> ListarPropostas()
        {
            var propostas = await _propostaService.ListarPropostas();
            return Ok(propostas);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Proposta>> AlterarStatus(int id, [FromBody] string status)
        {
            var proposta = await _propostaService.AlterarStatus(id, status);
            return Ok(proposta);
        }
    }
}