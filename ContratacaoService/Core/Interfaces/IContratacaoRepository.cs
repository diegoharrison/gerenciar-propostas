using ContratacaoApp.Core.Entities;

namespace ContratacaoApp.Core.Interfaces
{
    public interface IContratacaoRepository
    {
        Task<Contratacao> CriarContratacaoAsync(Contratacao contratacao);
        Task<List<Contratacao>> ListarContratacoesAsync();
        Task<Contratacao> BuscarContratacaoPorIdAsync(int id);
    }
}