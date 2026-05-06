namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Events;

using Common;

/// <summary>
/// Domain Event que representa quando um lançamento financeiro foi quitado
/// Eventos de domínio são importantes para comunicação entre agregados
/// </summary>
public class LancamentoQuitadoEvent : DomainEvent
{
    public Guid LancamentoId { get; set; }
    
    public string DescricaoLancamento { get; set; }
    
    public decimal ValorLiquido { get; set; }
    
    public DateTime DataQuitacao { get; set; }
    
    public string QuitadoPor { get; set; }
    
    public LancamentoQuitadoEvent(
        Guid lancamentoId,
        string descricaoLancamento,
        // decimal valorLiquido,
        DateTime dataQuitacao,
        string quitadoPor) 
    {
        AggregateId = lancamentoId;
        LancamentoId = lancamentoId;
        DescricaoLancamento = descricaoLancamento;
        // ValorLiquido = valorLiquido;
        DataQuitacao = dataQuitacao;
        QuitadoPor = quitadoPor;
    }
}
