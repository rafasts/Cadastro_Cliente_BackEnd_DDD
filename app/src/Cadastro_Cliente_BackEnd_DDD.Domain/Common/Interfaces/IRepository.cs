namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;

/// <summary>
/// Interface de base para repositories
/// Repositories encapsulam a lógica de persistência
/// </summary>
public interface IRepository<T> where T : AggregateRoot
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellation = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellation = default);
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
}
