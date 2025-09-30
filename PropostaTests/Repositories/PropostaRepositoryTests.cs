using Microsoft.EntityFrameworkCore;
using PropostaApp.Persistence;
using PropostaApp.Core.Entities;
using PropostaApp.Persistence.Repositories;

namespace PropostaApp.Tests
{
    public class PropostaRepositoryTests
    {
        private readonly PropostaContext _context;
        private readonly PropostaRepository _repository;

        public PropostaRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<PropostaContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new PropostaContext(options);
            _repository = new PropostaRepository(_context);
        }

        [Fact]
        public async Task CriarProposta_DeveSalvarPropostaNoBanco()
        {
            // Arrange
            var proposta = new Proposta
            {
                Cliente = "Cliente Teste",
                Valor = 1000.00m,
                Status = "Em Análise"
            };

            // Act
            await _repository.CriarPropostaAsync(proposta);
            var propostaSalva = await _context.Propostas.FirstOrDefaultAsync(p => p.Cliente == "Cliente Teste");

            // Assert
            Assert.NotNull(propostaSalva);  
            Assert.Equal("Cliente Teste", propostaSalva.Cliente);  
            Assert.Equal(1000.00m, propostaSalva.Valor);  
            Assert.Equal("Em Análise", propostaSalva.Status);  
        }
    }
}