using PropostaApp.Core.Entities;
using PropostaApp.Core.Interfaces;

namespace PropostaApp.Core.Services
{
    public class PropostaService : IPropostaService
    {
        private readonly IPropostaRepository _propostaRepository;

        public PropostaService(IPropostaRepository propostaRepository)
        {
            _propostaRepository = propostaRepository;
        }

        public async Task<Proposta> CriarProposta(Proposta proposta)
        {
            return await _propostaRepository.CriarPropostaAsync(proposta);
        }

        public async Task<List<Proposta>> ListarPropostas()
        {
            return await _propostaRepository.ListarPropostasAsync();
        }

        public async Task<Proposta> AlterarStatus(int id, string status)
        {
            return await _propostaRepository.AlterarStatusAsync(id, status);
        }
    }
}