using System.Globalization;

namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.ValueObjects;

/// <summary>
/// VALUE OBJECT - Valor
/// Representa um valor monetário com moeda
/// </summary>
public class Valor : IEquatable<Valor>
{
    public decimal Quantidade { get; private set; }
    public string Moeda { get; private set; }

    private Valor() { } // EF Core

    public Valor(decimal quantidade, string moeda = "BRL")
    {
        if (quantidade < 0)
            throw new ArgumentException("Quantidade não pode ser negativa", nameof(quantidade));

        if (string.IsNullOrWhiteSpace(moeda))
            throw new ArgumentException("Moeda é obrigatória", nameof(moeda));

        Quantidade = quantidade;
        Moeda = moeda.ToUpper();
    }

    public Valor Adicionar(Valor outro)
    {
        if (Moeda != outro.Moeda)
            throw new InvalidOperationException("Não é possível adicionar valores de moedas diferentes");

        return new Valor(Quantidade + outro.Quantidade, Moeda);
    }

    public Valor Subtrair(Valor outro)
    {
        if (Moeda != outro.Moeda)
            throw new InvalidOperationException("Não é possível subtrair valores de moedas diferentes");

        return new Valor(Quantidade - outro.Quantidade, Moeda);
    }

    public override bool Equals(object? obj) => Equals(obj as Valor);

    public bool Equals(Valor? other)
    {
        if (other is null) return false;
        return Quantidade == other.Quantidade && Moeda == other.Moeda;
    }

    public override int GetHashCode() => HashCode.Combine(Quantidade, Moeda);

    public override string ToString() =>
        $"{Quantidade.ToString("C", new CultureInfo("pt-BR"))} {Moeda}";
}