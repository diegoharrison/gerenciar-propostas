using Microsoft.EntityFrameworkCore;
using PropostaApp.Core.Entities;
using PropostaApp.Core.Interfaces;

namespace PropostaApp.Persistence.Repositories
{
    public class PropostaRepository : IPropostaRepository
    {
        private readonly PropostaContext _context;

        public PropostaRepository(PropostaContext context)
        {
            _context = context;
        }

        public async Task<Proposta> CriarPropostaAsync(Proposta proposta)
        {
            _context.Propostas.Add(proposta);
            await _context.SaveChangesAsync();
            return proposta;
        }

        public async Task<List<Proposta>> ListarPropostasAsync()
        {
            return await _context.Propostas.ToListAsync();
        }

        public async Task<Proposta> AlterarStatusAsync(int id, string status)
        {
            var proposta = await _context.Propostas.FindAsync(id);

            if (proposta != null)
            {
                proposta.Status = status;
                await _context.SaveChangesAsync();
            }
            return proposta;
        }

        public async Task<Proposta> BuscarPropostaPorIdAsync(int id)
        {
            return await _context.Propostas.FindAsync(id);
        }
    }
}