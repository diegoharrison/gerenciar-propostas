using PropostaApp.Core.Entities;

namespace PropostaApp.Core.Interfaces
{
    public interface IPropostaRepository
    {
        Task<Proposta> CriarPropostaAsync(Proposta proposta);
        Task<List<Proposta>> ListarPropostasAsync();
        Task<Proposta> AlterarStatusAsync(int id, string status);
        Task<Proposta> BuscarPropostaPorIdAsync(int id);
    }
}