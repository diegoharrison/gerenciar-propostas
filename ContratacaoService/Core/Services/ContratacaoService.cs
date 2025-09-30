using ContratacaoApp.Core.Interfaces;
using PropostaApp.Core.Interfaces;

namespace ContratacaoApp.Core.Services
{
    public class ContratacaoService
    {
        private readonly IPropostaRepository _propostaRepository;
        private readonly IContratacaoRepository _contratacaoRepository;

        public ContratacaoService(IPropostaRepository propostaRepository, IContratacaoRepository contratacaoRepository)
        {
            _propostaRepository = propostaRepository;
            _contratacaoRepository = contratacaoRepository;
        }

        public async Task<string> ContratarProposta(int id)
        {
            var proposta = await _propostaRepository.BuscarPropostaPorIdAsync(id);

            if (proposta?.Status != "Aprovada")
            {
                return "A proposta precisa estar Aprovada para ser contratada.";
            }

            var contratacao = new ContratacaoApp.Core.Entities.Contratacao
            {
                PropostaId = proposta.Id,
                Cliente = proposta.Cliente,
                Valor = proposta.Valor,
                DataContratacao = DateTime.Now
            };

            await _contratacaoRepository.CriarContratacaoAsync(contratacao);

            return "Proposta contratada com sucesso!";
        }
    }
}