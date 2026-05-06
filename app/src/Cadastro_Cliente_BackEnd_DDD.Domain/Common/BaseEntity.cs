namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common;

/// <summary>
/// Entidade base com propriedades de auditoria e gestão de eventos
/// Toda entidade do DDD herda desta classe
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    
    public DateTime CreatedAt { get; protected set; }
    
    public string? CreatedBy { get; protected set; }
    
    public DateTime? UpdatedAt { get; protected set; }
    
    public string? UpdatedBy { get; protected set; }
    
    // Domain Events não persistidos no BD, apenas em memória durante a sessão
    protected readonly List<DomainEvent> _domainEvents = [];
    
    public IReadOnlyList<DomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();
    
    public void ClearDomainEvents() => _domainEvents.Clear();
    
    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
    
    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }
}
