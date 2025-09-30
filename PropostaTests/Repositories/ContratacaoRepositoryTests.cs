using Microsoft.EntityFrameworkCore;
using ContratacaoApp.Persistence;
using ContratacaoApp.Core.Entities;
using ContratacaoApp.Persistence.Repositories;

namespace ContratacaoApp.Tests
{
    public class ContratacaoRepositoryTests
    {
        private readonly ContratacaoContext _context;
        private readonly ContratacaoRepository _repository;

        public ContratacaoRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ContratacaoContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new ContratacaoContext(options);
            _repository = new ContratacaoRepository(_context);
        }

        [Fact]
        public async Task CriarContratacao_DeveSalvarContratacaoNoBanco()
        {
            // Arrange
            var contratacao = new Contratacao
            {
                PropostaId = 1,
                Cliente = "Cliente Teste",
                Valor = 1000.00m,
                DataContratacao = DateTime.Now
            };

            // Act
            await _repository.CriarContratacaoAsync(contratacao);
            var contratacaoSalva = await _context.Contratacoes.FirstOrDefaultAsync(c => c.Cliente == "Cliente Teste");

            // Assert
            Assert.NotNull(contratacaoSalva);  
            Assert.Equal("Cliente Teste", contratacaoSalva.Cliente);  
            Assert.Equal(1000.00m, contratacaoSalva.Valor); 
        }
    }
}