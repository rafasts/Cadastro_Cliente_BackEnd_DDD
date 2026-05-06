using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Interfaces.Repositories;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Repositories.Financeiro;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.UnitOfWork;

/// <summary>
/// Implementação de UnitOfWork
/// 
/// Padrão UnitOfWork oferece:
/// 1. Centraliza acesso aos repositórios
/// 2. Gerencia transações de forma atômica
/// 3. Garante que múltiplas mudanças sejam commitadas juntas
/// 
/// Fluxo (conforme requisito):
/// - Passo 7: SaveChangesAsync persiste no BD
/// - Passo 8: Grava Domain Events em Outbox (delegado ao DbContext)
/// - Passo 9: CommitAsync faz commit da transação
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly MsGestaoDbContext _context;
    
    private ILancamentoFinanceiroRepository? _lancamentoFinanceiroRepository;
    
    public UnitOfWork(MsGestaoDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Lazy loading do repositório de LancamentoFinanceiro
    /// </summary>
    public ILancamentoFinanceiroRepository LancamentoFinanceiroRepository
    {
        get
        {
            _lancamentoFinanceiroRepository ??= new LancamentoFinanceiroRepository(_context);
            return _lancamentoFinanceiroRepository;
        }
    }
    
    /// <summary>
    /// Salva todas as mudanças de forma assíncrona
    /// Inclui persistência no BD e gravação de eventos no Outbox
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellation = default)
    {
        return await _context.SaveChangesAsync(cancellation);
    }
    
    /// <summary>
    /// Inicia transação
    /// </summary>
    public async Task BeginTransactionAsync(CancellationToken cancellation = default)
    {
        await _context.BeginTransactionAsync(cancellation);
    }
    
    /// <summary>
    /// Commit da transação
    /// </summary>
    public async Task CommitAsync(CancellationToken cancellation = default)
    {
        await _context.CommitAsync(cancellation);
    }
    
    /// <summary>
    /// Rollback da transação
    /// </summary>
    public async Task RollbackAsync(CancellationToken cancellation = default)
    {
        await _context.RollbackAsync(cancellation);
    }
    
    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
    }
}
