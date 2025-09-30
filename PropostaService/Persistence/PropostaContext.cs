using Microsoft.EntityFrameworkCore;
using PropostaApp.Core.Entities;

namespace PropostaApp.Persistence
{
    public class PropostaContext : DbContext
    {
        public DbSet<Proposta> Propostas { get; set; }

        public PropostaContext(DbContextOptions<PropostaContext> options) : base(options) { }
    }
}
