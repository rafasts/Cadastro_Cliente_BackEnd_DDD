namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.ValueObjects;

/// <summary>
/// VALUE OBJECT - Juros
/// Representa juros com taxa percentual e valor calculado
/// </summary>
public class Juros : IEquatable<Juros>
{
    public decimal TaxaPercentual { get; private set; }
    public decimal ValorCalculado { get; private set; }

    // Propriedade estática para representar juros zero
    public static Juros Zero => new Juros(0, 0);

    private Juros() { } // EF Core

    public Juros(decimal taxaPercentual, decimal valorBase)
    {
        if (taxaPercentual < 0)
            throw new ArgumentException("Taxa percentual não pode ser negativa", nameof(taxaPercentual));

        if (valorBase < 0)
            throw new ArgumentException("Valor base não pode ser negativo", nameof(valorBase));

        TaxaPercentual = taxaPercentual;
        ValorCalculado = valorBase * (taxaPercentual / 100);
    }

    public Juros Recalcular(decimal novoValorBase)
    {
        return new Juros(TaxaPercentual, novoValorBase);
    }

    public override bool Equals(object? obj) => Equals(obj as Juros);

    public bool Equals(Juros? other)
    {
        if (other is null) return false;
        return TaxaPercentual == other.TaxaPercentual &&
               ValorCalculado == other.ValorCalculado;
    }

    public override int GetHashCode() => HashCode.Combine(TaxaPercentual, ValorCalculado);

    public override string ToString() =>
        $"{TaxaPercentual}% (R$ {ValorCalculado:N2})";
}