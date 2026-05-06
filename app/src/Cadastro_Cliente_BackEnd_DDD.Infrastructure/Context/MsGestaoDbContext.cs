using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Entities;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context.Configurations;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context;

/// <summary>
/// DbContext - Camada de acesso a dados com Entity Framework Core
/// 
/// Padrão: Um DbContext para comando (escrita/transações)
/// Em CQRS real, temos um DbContext separado para leitura (ReadDb)
/// 
/// Responsabilidades:
/// 1. Mapear entidades e agregados para tabelas
/// 2. Gerenciar transações
/// 3. Gravar Domain Events em Outbox
/// </summary>
public class MsGestaoDbContext : DbContext
{
    private IDbContextTransaction? _currentTransaction;
    
    public DbSet<LancamentoFinanceiro> LancamentosFinanceiros { get; set; } = null!;
    
    public DbSet<Pessoa> Pessoas { get; set; } = null!;
    
    public DbSet<ContaBancaria> ContasBancarias { get; set; } = null!;
    
    public DbSet<CentroCusto> CentrosCusto { get; set; } = null!;
    
    public DbSet<FormaPagamento> FormasPagamento { get; set; } = null!;
    
    public DbSet<PlanoConta> PlanosConta { get; set; } = null!;
    
    public DbSet<OutboxEntry> Outbox { get; set; } = null!;
    
    public MsGestaoDbContext(DbContextOptions<MsGestaoDbContext> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Registrar todas as configurações
        modelBuilder.ApplyConfiguration(new LancamentoFinanceiroConfiguration());
        modelBuilder.ApplyConfiguration(new PessoaConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxConfiguration());
        
        // TODO: Registrar outras configurações conforme necessário
        // modelBuilder.ApplyConfiguration(new ContaBancariaConfiguration());
        // etc...
    }
    
    /// <summary>
    /// Override de SaveChanges para capturar Domain Events e armazená-los em Outbox
    /// 
    /// Fluxo (conforme requisito):
    /// - Passo 7: SaveChanges salva entidades no BD
    /// - Passo 8: Grava Domain Events em Outbox
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Extrair todos os Domain Events dos agregados
        var domainEvents = ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(entry => entry.Entity.GetDomainEvents())
            .ToList();
        
        // Limpar eventos da memória (já serão salvos no Outbox)
        foreach (var entry in ChangeTracker.Entries<AggregateRoot>())
        {
            entry.Entity.ClearDomainEvents();
        }
        
        // Salvar as entidades
        var result = await base.SaveChangesAsync(cancellationToken);
        
        // Gravar eventos no Outbox para processamento assíncrono (Passo 10)
        if (domainEvents.Any())
        {
            await AddOutboxEntries(domainEvents, cancellationToken);
            await base.SaveChangesAsync(cancellationToken);
        }
        
        return result;
    }
    
    /// <summary>
    /// Adiciona os Domain Events à tabela Outbox
    /// </summary>
    private async Task AddOutboxEntries(List<DomainEvent> domainEvents, CancellationToken cancellationToken)
    {
        var outboxEntries = domainEvents.Select(domainEvent =>
            new OutboxEntry
            {
                Id = Guid.NewGuid(),
                DomainEventType = domainEvent.GetType().FullName!,
                DomainEventJson = System.Text.Json.JsonSerializer.Serialize(domainEvent),
                OccurredAt = domainEvent.OccurredAt,
                ProcessedAt = null
            }
        ).ToList();
        
        await Outbox.AddRangeAsync(outboxEntries, cancellationToken);
    }
    
    /// <summary>
    /// Inicia transação
    /// </summary>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _currentTransaction = await Database.BeginTransactionAsync(cancellationToken);
    }
    
    /// <summary>
    /// Confirma transação (Commit)
    /// </summary>
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.CommitAsync(cancellationToken);
            }
        }
        finally
        {
            _currentTransaction?.Dispose();
            _currentTransaction = null;
        }
    }
    
    /// <summary>
    /// Reverte transação (Rollback)
    /// </summary>
    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            _currentTransaction?.Dispose();
            _currentTransaction = null;
        }
    }
}
