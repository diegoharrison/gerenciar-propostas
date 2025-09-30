using Microsoft.EntityFrameworkCore;
using PropostaApp.Core.Interfaces;
using PropostaApp.Core.Services;
using PropostaApp.Persistence;
using PropostaApp.Persistence.Repositories;

namespace PropostaApp.Configuration
{
    public static class ServiceConfiguration
    {
        public static void AddPropostaServices(this IServiceCollection services)
        {
            services.AddDbContext<PropostaContext>(options =>
                options.UseSqlServer(
                    "Server=localhost\\SQLEXPRESS;Database=PropostaAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
                ));

            services.AddScoped<IPropostaRepository, PropostaRepository>();
            services.AddScoped<IPropostaService, PropostaService>();

            services.AddControllers();
        }
    }
}