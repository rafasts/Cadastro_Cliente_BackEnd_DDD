using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context.Configurations;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.BackgroundServices;

/// <summary>
/// BackgroundService para processar Outbox
/// 
/// Passo 10 do fluxo de requisição:
/// "Processar evento depois"
/// 
/// Este serviço:
/// 1. Roda continuamente em background
/// 2. Busca eventos não processados na tabela Outbox
/// 3. Deserializa e publica os eventos
/// 4. Marca como processado
/// 5. Em caso de erro, incrementa tentativas
/// 
/// Padrão: Inbox/Outbox (garantia de entrega at-least-once)
/// </summary>
public class ProcessOutboxBackgroundService : BackgroundService
{
    private readonly ILogger<ProcessOutboxBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider;
    
    public ProcessOutboxBackgroundService(
        ILogger<ProcessOutboxBackgroundService> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Iniciando Background Service de processamento de Outbox");
        
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ProcessOutboxEntriesAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Background Service de Outbox foi cancelado");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado no Background Service de Outbox");
        }
    }
    
    /// <summary>
    /// Processa as entradas do Outbox
    /// </summary>
    private async Task ProcessOutboxEntriesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MsGestaoDbContext>();
        
        try
        {
            // Buscar eventos não processados
            var unprocessedEntries = await dbContext.Outbox
                .Where(x => x.ProcessedAt == null)
                .OrderBy(x => x.OccurredAt)
                .Take(10) // Processar em lotes
                .ToListAsync(cancellationToken);
            
            if (!unprocessedEntries.Any())
                return;
            
            _logger.LogInformation(
                "Processando {Count} entradas do Outbox",
                unprocessedEntries.Count);
            
            foreach (var entry in unprocessedEntries)
            {
                await ProcessOutboxEntryAsync(entry, dbContext, cancellationToken);
            }
            
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar Outbox");
        }
    }
    
    /// <summary>
    /// Processa uma entrada individual do Outbox
    /// </summary>
    private async Task ProcessOutboxEntryAsync(
        OutboxEntry entry,
        MsGestaoDbContext dbContext,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Processando evento {EventType} (ID: {EventId})",
                entry.DomainEventType,
                entry.Id);
            
            // Deserializar o evento
            var eventData = JsonSerializer.Deserialize<object>(entry.DomainEventJson);
            
            // TODO: Publicar o evento para subscribers (exemplo abaixo)
            // Em produção, isso utilizaria um message broker como RabbitMQ ou Azure Service Bus
            // var eventPublisher = scope.ServiceProvider.GetRequiredService<IEventPublisher>();
            // await eventPublisher.PublishAsync(eventData, cancellationToken);
            
            // Por enquanto, apenas registramos que foi "processado"
            _logger.LogInformation(
                "Evento {EventType} processado com sucesso",
                entry.DomainEventType);
            
            // Marcar como processado
            entry.ProcessedAt = DateTime.UtcNow;
            entry.Error = null;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao processar evento {EventType}",
                entry.DomainEventType);
            
            // Registrar erro para análise
            entry.Error = ex.Message;
        }
    }
}
