using Moq;
using PropostaApp.Core.Services;
using PropostaApp.Core.Interfaces;
using PropostaApp.Core.Entities;

namespace PropostaApp.Tests
{
    public class PropostaServiceTests
    {
        private readonly Mock<IPropostaRepository> _mockPropostaRepository;
        private readonly PropostaService _propostaService;

        public PropostaServiceTests()
        {
            _mockPropostaRepository = new Mock<IPropostaRepository>();
            _propostaService = new PropostaService(_mockPropostaRepository.Object);
        }

        [Fact]
        public async Task CriarProposta_DeveRetornarPropostaCriada_QuandoDadosValidos()
        {
            // Arrange
            var proposta = new Proposta
            {
                Cliente = "Cliente Teste",
                Valor = 500.00m,
                Status = "Em Análise"
            };

            _mockPropostaRepository.Setup(repo => repo.CriarPropostaAsync(It.IsAny<Proposta>()))
                .ReturnsAsync(proposta);

            // Act
            var resultado = await _propostaService.CriarProposta(proposta);

            // Assert
            Assert.NotNull(resultado);  
            Assert.Equal("Cliente Teste", resultado.Cliente);  
            Assert.Equal(500.00m, resultado.Valor);  
            Assert.Equal("Em Análise", resultado.Status);  
        }

        [Fact]
        public async Task CriarProposta_DeveRetornarErro_QuandoDadosInvalidos()
        {
            // Arrange
            Proposta proposta = null;

            _mockPropostaRepository.Setup(repo => repo.CriarPropostaAsync(It.IsAny<Proposta>()))
                .ThrowsAsync(new ArgumentException("Dados inválidos"));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _propostaService.CriarProposta(proposta));
            Assert.Equal("Dados inválidos", exception.Message);  
        }
    }
}