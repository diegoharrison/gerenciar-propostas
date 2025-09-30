namespace ContratacaoApp.Core.Services
{
    public interface IContratacaoService
    {
        Task<string> ContratarProposta(int id);
    }
}