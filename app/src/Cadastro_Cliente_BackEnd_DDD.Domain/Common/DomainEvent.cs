namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common;

/// <summary>
/// Classe base para todos os Domain Events
/// Domain Events representam algo importante que aconteceu no domínio
/// Exemplo: LancamentoQuitadoEvent
/// </summary>
public abstract class DomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
    
    public Guid AggregateId { get; protected set; }
}
