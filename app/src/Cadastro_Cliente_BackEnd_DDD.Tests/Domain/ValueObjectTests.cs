using Xunit;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.ValueObjects;

namespace Cadastro_Cliente_BackEnd_DDD.Tests.Domain;

/// <summary>
/// Testes Unitários para Value Objects
/// Value Objects devem ser imutáveis e testáveis isoladamente
/// </summary>
public class ValueObjectTests
{
    #region Valor
    
    [Fact]
    public void Valor_ComMesmaQuantidadeEMoeda_DevemSerIguais()
    {
        // Arrange
        var valor1 = new Valor(100, "BRL");
        var valor2 = new Valor(100, "BRL");
        
        // Act & Assert
        Assert.Equal(valor1, valor2);
    }
    
    [Fact]
    public void Valor_ComQuantidadeDiferente_NaoDevemSerIguais()
    {
        // Arrange
        var valor1 = new Valor(100, "BRL");
        var valor2 = new Valor(200, "BRL");
        
        // Act & Assert
        Assert.NotEqual(valor1, valor2);
    }
    
    [Fact]
    public void Valor_Adicionar_DeveRetornarNovoValorComSoma()
    {
        // Arrange
        var valor1 = new Valor(100, "BRL");
        var valor2 = new Valor(200, "BRL");
        
        // Act
        var resultado = valor1.Adicionar(valor2);
        
        // Assert
        Assert.Equal(300, resultado.Quantidade);
    }
    
    [Fact]
    public void Valor_Subtrair_DeveRetornarNovoValorComDiferenca()
    {
        // Arrange
        var valor1 = new Valor(200, "BRL");
        var valor2 = new Valor(100, "BRL");
        
        // Act
        var resultado = valor1.Subtrair(valor2);
        
        // Assert
        Assert.Equal(100, resultado.Quantidade);
    }
    
    [Fact]
    public void Valor_ComQuantidadeNegativa_DeveLancarExcecao()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Valor(-100, "BRL"));
    }
    
    #endregion
    
    #region Juros
    
    [Fact]
    public void Juros_Zero_DeveRetornarZero()
    {
        // Act
        var juros = Juros.Zero;
        
        // Assert
        Assert.Equal(0, juros.TaxaPercentual);
        Assert.Equal(0, juros.ValorCalculado);
    }
    
    [Fact]
    public void Juros_ComTaxaNegativa_DeveLancarExcecao()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Juros(-5, 10));
    }
    
    #endregion
}
