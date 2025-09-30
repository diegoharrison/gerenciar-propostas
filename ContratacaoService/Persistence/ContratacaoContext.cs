using Microsoft.EntityFrameworkCore;
using ContratacaoApp.Core.Entities;

namespace ContratacaoApp.Persistence
{
    public class ContratacaoContext : DbContext
    {
        public DbSet<Contratacao> Contratacoes { get; set; }

        public ContratacaoContext(DbContextOptions<ContratacaoContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contratacao>()
                .Property(c => c.Valor)
                .HasColumnType("decimal(18,2)");  
        }
    }
}