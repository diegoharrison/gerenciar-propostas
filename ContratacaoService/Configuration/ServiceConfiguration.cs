using Microsoft.EntityFrameworkCore;
using ContratacaoApp.Core.Interfaces;
using ContratacaoApp.Core.Services;
using ContratacaoApp.Persistence.Repositories;
using ContratacaoApp.Persistence;
using PropostaApp.Core.Interfaces; 
using PropostaApp.Persistence;
using PropostaApp.Persistence.Repositories;  

namespace ContratacaoApp.Configuration
{
    public static class ServiceConfiguration
    {
        public static void AddContratacaoServices(this IServiceCollection services)
        {
            services.AddDbContext<ContratacaoContext>(options =>
                options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=ContratacaoAppDb;Trusted_Connection=True;TrustServerCertificate=True;"));
          
            services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
            services.AddScoped<ContratacaoService>();

            services.AddDbContext<PropostaContext>(options =>
                options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=PropostaAppDb;Trusted_Connection=True;TrustServerCertificate=True;"));

            services.AddScoped<IPropostaRepository, PropostaRepository>();

            services.AddControllers();
        }
    }
}