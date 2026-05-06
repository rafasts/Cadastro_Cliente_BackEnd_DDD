using Xunit;
using Moq;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Enums;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Exceptions;

namespace Cadastro_Cliente_BackEnd_DDD.Tests.Domain;

/// <summary>
/// Testes Unitários para LançamentoFinanceiro
/// 
/// Testes de domínio verificam as regras de negócio
/// Sem dependências de BD, HTTP, etc.
/// </summary>
public class LancamentoFinanceiroTests
{
    #region Criar Lançamento
    
    [Fact]
    public void Criar_ComDadosValidos_DeveRetornarLancamentoAberto()
    {
        // Arrange
        var descricao = "Venda de Produtos";
        var valor = 1000m;
        var dataVencimento = DateTime.UtcNow.AddDays(30);
        
        // Act
        var lancamento = LancamentoFinanceiro.Criar(
            descricao: descricao,
            valorQuantidade: valor,
            tipo: TipoLancamento.Receita,
            dataVencimento: dataVencimento,
            pessoaId: Guid.NewGuid(),
            contaBancariaId: Guid.NewGuid(),
            centroCustoId: Guid.NewGuid(),
            formaPagamentoId: Guid.NewGuid(),
            planoContaId: Guid.NewGuid(),
            criadoPor: "usuario-teste");
        
        // Assert
        Assert.NotNull(lancamento);
        Assert.Equal(descricao, lancamento.Descricao);
        Assert.Equal(valor, lancamento.Valor.Quantidade);
        Assert.Equal(StatusLancamento.Aberto, lancamento.Status);
    }
    
    [Fact]
    public void Criar_ComValorZero_DeveLancarExcecao()
    {
        // Assert
        Assert.Throws<ArgumentException>(() =>
            LancamentoFinanceiro.Criar(
                descricao: "Teste",
                valorQuantidade: 0,
                tipo: TipoLancamento.Receita,
                dataVencimento: DateTime.UtcNow.AddDays(30),
                pessoaId: Guid.NewGuid(),
                contaBancariaId: Guid.NewGuid(),
                centroCustoId: Guid.NewGuid(),
                formaPagamentoId: Guid.NewGuid(),
                planoContaId: Guid.NewGuid(),
                criadoPor: "usuario"));
    }
    
    [Fact]
    public void Criar_ComDescricaoVazia_DeveLancarExcecao()
    {
        // Assert
        Assert.Throws<ArgumentException>(() =>
            LancamentoFinanceiro.Criar(
                descricao: "",
                valorQuantidade: 1000,
                tipo: TipoLancamento.Receita,
                dataVencimento: DateTime.UtcNow.AddDays(30),
                pessoaId: Guid.NewGuid(),
                contaBancariaId: Guid.NewGuid(),
                centroCustoId: Guid.NewGuid(),
                formaPagamentoId: Guid.NewGuid(),
                planoContaId: Guid.NewGuid(),
                criadoPor: "usuario"));
    }
    
    #endregion
    
    #region Quitar Lançamento
    
    [Fact]
    public void Quitar_LancamentoAberto_DeveMudarStatusParaQuitado()
    {
        // Arrange
        var lancamento = LancamentoFinanceiro.Criar(
            descricao: "Teste",
            valorQuantidade: 1000,
            tipo: TipoLancamento.Receita,
            dataVencimento: DateTime.UtcNow.AddDays(30),
            pessoaId: Guid.NewGuid(),
            contaBancariaId: Guid.NewGuid(),
            centroCustoId: Guid.NewGuid(),
            formaPagamentoId: Guid.NewGuid(),
            planoContaId: Guid.NewGuid(),
            criadoPor: "usuario");
        
        // Act
        lancamento.Quitar(DateTime.UtcNow, "usuario");
        
        // Assert
        Assert.Equal(StatusLancamento.Quitado, lancamento.Status);
        Assert.NotNull(lancamento.DataQuitacao);
        Assert.Single(lancamento.GetDomainEvents()); // Deve gerar 1 evento
    }
    
    [Fact]
    public void Quitar_LancamentoJaQuitado_DeveLancarExcecao()
    {
        // Arrange
        var lancamento = LancamentoFinanceiro.Criar(
            descricao: "Teste",
            valorQuantidade: 1000,
            tipo: TipoLancamento.Receita,
            dataVencimento: DateTime.UtcNow.AddDays(30),
            pessoaId: Guid.NewGuid(),
            contaBancariaId: Guid.NewGuid(),
            centroCustoId: Guid.NewGuid(),
            formaPagamentoId: Guid.NewGuid(),
            planoContaId: Guid.NewGuid(),
            criadoPor: "usuario");
        
        lancamento.Quitar(DateTime.UtcNow, "usuario");
        
        // Act & Assert
        Assert.Throws<LancamentoJaQuitadoException>(() =>
            lancamento.Quitar(DateTime.UtcNow, "usuario"));
    }
    
    [Fact]
    public void Quitar_LancamentoExpirado_DeveLancarExcecao()
    {
        // Arrange
        var dataVencimento = DateTime.UtcNow.AddDays(-10);
        var lancamento = LancamentoFinanceiro.Criar(
            descricao: "Teste",
            valorQuantidade: 1000,
            tipo: TipoLancamento.Receita,
            dataVencimento: dataVencimento,
            pessoaId: Guid.NewGuid(),
            contaBancariaId: Guid.NewGuid(),
            centroCustoId: Guid.NewGuid(),
            formaPagamentoId: Guid.NewGuid(),
            planoContaId: Guid.NewGuid(),
            criadoPor: "usuario");
        
        var dataQuitacao = DateTime.UtcNow.AddDays(31); // Mais de 30 dias após vencimento
        
        // Act & Assert
        Assert.Throws<LancamentoExpiradoException>(() =>
            lancamento.Quitar(dataQuitacao, "usuario"));
    }
    
    #endregion
    
    #region Domain Events
    
    [Fact]
    public void Quitar_DeveGerarLancamentoQuitadoEvent()
    {
        // Arrange
        var lancamento = LancamentoFinanceiro.Criar(
            descricao: "Teste",
            valorQuantidade: 1000,
            tipo: TipoLancamento.Receita,
            dataVencimento: DateTime.UtcNow.AddDays(30),
            pessoaId: Guid.NewGuid(),
            contaBancariaId: Guid.NewGuid(),
            centroCustoId: Guid.NewGuid(),
            formaPagamentoId: Guid.NewGuid(),
            planoContaId: Guid.NewGuid(),
            criadoPor: "usuario");
        
        // Act
        lancamento.Quitar(DateTime.UtcNow, "usuario-teste");
        var domainEvents = lancamento.GetDomainEvents();
        
        // Assert
        Assert.Single(domainEvents);
        Assert.Equal("Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Events.LancamentoQuitadoEvent",
            domainEvents.First().GetType().FullName);
    }
    
    #endregion
}
