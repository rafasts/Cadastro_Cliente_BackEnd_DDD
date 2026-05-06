namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Enums;

/// <summary>
/// Enumeração para status de lançamento financeiro
/// </summary>
public enum StatusLancamento
{
    Aberto = 1,
    Parcialmente = 2,
    Quitado = 3,
    Cancelado = 4,
    Expirado = 5
}
