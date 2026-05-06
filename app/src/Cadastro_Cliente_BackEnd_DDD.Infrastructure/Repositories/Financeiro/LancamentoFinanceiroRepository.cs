using Microsoft.EntityFrameworkCore;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Enums;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Interfaces.Repositories;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Repositories.Financeiro;

/// <summary>
/// Implementação do Repository para LançamentoFinanceiro
/// Repository Pattern encapsula a lógica de persistência
/// 
/// Paradigma DDD:
/// - Repository é um agregador de agregados
/// - Trabalha apenas com agregados (LancamentoFinanceiro é AggregateRoot)
/// - Não expõe detalhes de implementação do ORM
/// </summary>
public class LancamentoFinanceiroRepository : ILancamentoFinanceiroRepository
{
    private readonly MsGestaoDbContext _context;
    
    public LancamentoFinanceiroRepository(MsGestaoDbContext context)
    {
        _context = context;
    }
    
    public async Task<LancamentoFinanceiro?> GetByIdAsync(Guid id, CancellationToken cancellation = default)
    {
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id, cancellation);
    }
    
    public async Task<IEnumerable<LancamentoFinanceiro>> GetAllAsync(CancellationToken cancellation = default)
    {
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .ToListAsync(cancellation);
    }
    
    public void Add(LancamentoFinanceiro entity)
    {
        _context.LancamentosFinanceiros.Add(entity);
    }
    
    public void Update(LancamentoFinanceiro entity)
    {
        _context.LancamentosFinanceiros.Update(entity);
    }
    
    public void Remove(LancamentoFinanceiro entity)
    {
        // Soft delete - marcar como deletado sem remover do BD
        entity.MarkAsDeleted("System"); // TODO: passar usuário atual
        Update(entity);
    }
    
    public async Task<IEnumerable<LancamentoFinanceiro>> ObterPorPessoaAsync(
        Guid pessoaId,
        CancellationToken cancellation = default)
    {
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .Where(l => l.PessoaId == pessoaId)
            .ToListAsync(cancellation);
    }
    
    public async Task<IEnumerable<LancamentoFinanceiro>> ObterVencidosNaoQuitadosAsync(
        CancellationToken cancellation = default)
    {
        var dataAtual = DateTime.UtcNow;
        
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .Where(l =>
                l.DataVencimento < dataAtual &&
                l.Status != StatusLancamento.Quitado &&
                l.Status != StatusLancamento.Cancelado)
            .ToListAsync(cancellation);
    }
    
    public async Task<IEnumerable<LancamentoFinanceiro>> ObterPorStatusAsync(
        StatusLancamento status,
        CancellationToken cancellation = default)
    {
        return await _context.LancamentosFinanceiros
            .AsNoTracking()
            .Where(l => l.Status == status)
            .ToListAsync(cancellation);
    }
}