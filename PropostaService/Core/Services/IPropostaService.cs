using PropostaApp.Core.Entities;

namespace PropostaApp.Core.Services
{
    public interface IPropostaService
    {
        Task<Proposta> CriarProposta(Proposta proposta);

        Task<List<Proposta>> ListarPropostas();

        Task<Proposta> AlterarStatus(int id, string status);
    }
}