namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common;

/// <summary>
/// AggregateRoot é a raiz de um agregado no DDD
/// Todas as mudanças no agregado devem passar pela AggregateRoot
/// Paradigma: LançamentoFinanceiro é a AggregateRoot
/// </summary>
public abstract class AggregateRoot : BaseEntity
{
    public int Version { get; protected set; }
    
    public bool IsDeleted { get; protected set; }
    
    public DateTime? DeletedAt { get; protected set; }
    
    public string? DeletedBy { get; protected set; }
    
    /// <summary>
    /// Método público para soft delete - pode ser chamado pelo Repository
    /// </summary>
    public void MarkAsDeleted(string deletedBy)
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        DeletedBy = deletedBy;
    }
}
