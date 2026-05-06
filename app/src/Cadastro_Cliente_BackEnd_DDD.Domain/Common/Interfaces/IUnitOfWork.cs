namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;

using Aggregates.Financeiro.Interfaces.Repositories;

/// <summary>
/// Interface de UnitOfWork
/// Padrão que faz parte da arquitetura limpa
/// Responsável por gerenciar transações e múltiplos repositórios
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    /// <summary>
    /// Repositório para LançamentoFinanceiro
    /// </summary>
    ILancamentoFinanceiroRepository LancamentoFinanceiroRepository { get; }
    
    /// <summary>
    /// Salva todas as mudanças de forma assíncrona
    /// Isso inclui salvar Domain Events em Outbox
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellation = default);
    
    /// <summary>
    /// Inicia uma transação
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellation = default);
    
    /// <summary>
    /// Commita a transação
    /// </summary>
    Task CommitAsync(CancellationToken cancellation = default);
    
    /// <summary>
    /// Reverte a transação (rollback)
    /// </summary>
    Task RollbackAsync(CancellationToken cancellation = default);
}
