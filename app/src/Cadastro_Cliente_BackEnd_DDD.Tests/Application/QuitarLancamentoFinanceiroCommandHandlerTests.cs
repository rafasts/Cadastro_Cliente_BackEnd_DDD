using Xunit;
using Moq;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Commands;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Handlers;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Enums;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Interfaces.Repositories;

namespace Cadastro_Cliente_BackEnd_DDD.Tests.Application;

/// <summary>
/// Testes de Integração para Handlers
/// Testa a lógica de aplicação com mocks de dependências
/// </summary>
public class QuitarLancamentoFinanceiroCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<ILancamentoFinanceiroRepository> _mockRepository;
    private readonly Mock<ICurrentUser> _mockCurrentUser;
    
    public QuitarLancamentoFinanceiroCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockRepository = new Mock<ILancamentoFinanceiroRepository>();
        _mockCurrentUser = new Mock<ICurrentUser>();
        
        // Setup padrão
        _mockUnitOfWork.Setup(u => u.LancamentoFinanceiroRepository)
            .Returns(_mockRepository.Object);
        
        _mockCurrentUser.Setup(c => c.IsAuthenticated).Returns(true);
        _mockCurrentUser.Setup(c => c.Username).Returns("usuario-teste");
    }
    
    [Fact]
    public async Task Handle_ComLancamentoValido_DeveQuitarComSucesso()
    {
        // Arrange
        var lancamentoId = Guid.NewGuid();
        var dataQuitacao = DateTime.UtcNow;
        
        var lancamento = LancamentoFinanceiro.Criar(
            descricao: "Teste",
            valorQuantidade: 1000,
            tipo: TipoLancamento.Receita,
            dataVencimento: dataQuitacao.AddDays(30),
            pessoaId: Guid.NewGuid(),
            contaBancariaId: Guid.NewGuid(),
            centroCustoId: Guid.NewGuid(),
            formaPagamentoId: Guid.NewGuid(),
            planoContaId: Guid.NewGuid(),
            criadoPor: "usuario");
        
        _mockRepository.Setup(r => r.GetByIdAsync(lancamentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lancamento);
        
        var handler = new QuitarLancamentoFinanceiroCommandHandler(_mockUnitOfWork.Object, _mockCurrentUser.Object);
        var command = new QuitarLancamentoFinanceiroCommand(lancamentoId, dataQuitacao);
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(lancamentoId, result.Data);
        _mockRepository.Verify(r => r.Update(It.IsAny<LancamentoFinanceiro>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Fact]
    public async Task Handle_ComLancamentoNaoEncontrado_DeveRetornarNotFound()
    {
        // Arrange
        var lancamentoId = Guid.NewGuid();
        var dataQuitacao = DateTime.UtcNow;
        
        _mockRepository.Setup(r => r.GetByIdAsync(lancamentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((LancamentoFinanceiro?)null);
        
        var handler = new QuitarLancamentoFinanceiroCommandHandler(_mockUnitOfWork.Object, _mockCurrentUser.Object);
        var command = new QuitarLancamentoFinanceiroCommand(lancamentoId, dataQuitacao);
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
    }
}
