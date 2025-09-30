using Moq;
using ContratacaoApp.Core.Services;
using ContratacaoApp.Core.Interfaces;
using PropostaApp.Core.Entities;
using ContratacaoApp.Core.Entities;
using PropostaApp.Core.Interfaces;

namespace ContratacaoApp.Tests
{
    public class ContratacaoServiceTests
    {
        private readonly Mock<IPropostaRepository> _mockPropostaRepository;
        private readonly Mock<IContratacaoRepository> _mockContratacaoRepository;
        private readonly ContratacaoService _contratacaoService;

        public ContratacaoServiceTests()
        {
            _mockPropostaRepository = new Mock<IPropostaRepository>();
            _mockContratacaoRepository = new Mock<IContratacaoRepository>();
            _contratacaoService = new ContratacaoService(_mockPropostaRepository.Object, _mockContratacaoRepository.Object);
        }

        [Fact]
        public async Task ContratarProposta_DeveRetornarSucesso_QuandoPropostaAprovada()
        {
            // Arrange
            var proposta = new Proposta
            {
                Id = 1,
                Cliente = "Cliente Teste",
                Valor = 1000.00m,
                Status = "Aprovada"
            };

            var contratacao = new Contratacao
            {
                PropostaId = proposta.Id,
                Cliente = proposta.Cliente,
                Valor = proposta.Valor,
                DataContratacao = DateTime.Now
            };

            _mockPropostaRepository.Setup(repo => repo.BuscarPropostaPorIdAsync(It.IsAny<int>())).ReturnsAsync(proposta);
            _mockContratacaoRepository.Setup(repo => repo.CriarContratacaoAsync(It.IsAny<Contratacao>())).ReturnsAsync(contratacao);

            // Act
            var resultado = await _contratacaoService.ContratarProposta(proposta.Id);

            // Assert
            Assert.Equal("Proposta contratada com sucesso!", resultado);
        }

        [Fact]
        public async Task ContratarProposta_DeveRetornarErro_QuandoPropostaNaoAprovada()
        {
            // Arrange
            var proposta = new Proposta
            {
                Id = 1,
                Cliente = "Cliente Teste",
                Valor = 1000.00m,
                Status = "Em Análise"
            };

            _mockPropostaRepository.Setup(repo => repo.BuscarPropostaPorIdAsync(It.IsAny<int>())).ReturnsAsync(proposta);

            // Act
            var resultado = await _contratacaoService.ContratarProposta(proposta.Id);

            // Assert
            Assert.Equal("A proposta precisa estar Aprovada para ser contratada.", resultado);
        }
    }
}
