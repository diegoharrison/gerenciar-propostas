using Microsoft.EntityFrameworkCore;
using ContratacaoApp.Core.Interfaces;
using ContratacaoApp.Core.Entities;

namespace ContratacaoApp.Persistence.Repositories
{
    public class ContratacaoRepository : IContratacaoRepository
    {
        private readonly ContratacaoContext _context;

        public ContratacaoRepository(ContratacaoContext context)
        {
            _context = context;
        }

        public async Task<Contratacao> CriarContratacaoAsync(Contratacao contratacao)
        {
            _context.Contratacoes.Add(contratacao);
            await _context.SaveChangesAsync();
            return contratacao;
        }

        public async Task<List<Contratacao>> ListarContratacoesAsync()
        {
            return await _context.Contratacoes.ToListAsync();
        }

        public async Task<Contratacao> BuscarContratacaoPorIdAsync(int id)
        {
            return await _context.Contratacoes.FindAsync(id);
        }
    }
}