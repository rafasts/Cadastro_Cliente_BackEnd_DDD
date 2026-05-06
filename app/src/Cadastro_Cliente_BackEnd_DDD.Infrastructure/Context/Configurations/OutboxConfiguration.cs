using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context.Configurations;

/// <summary>
/// Configuração da tabela Outbox
/// Padrão para armazenar Domain Events que serão processados assincronamente
/// </summary>
public class OutboxConfiguration : IEntityTypeConfiguration<OutboxEntry>
{
    public void Configure(EntityTypeBuilder<OutboxEntry> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.DomainEventType)
            .IsRequired()
            .HasMaxLength(500);
        
        builder.Property(x => x.DomainEventJson)
            .IsRequired();
        
        builder.Property(x => x.OccurredAt).IsRequired();
        
        builder.Property(x => x.ProcessedAt).IsRequired(false);
        
        builder.Property(x => x.Error).IsRequired(false);
        
        builder.HasIndex(x => x.ProcessedAt);
        
        builder.ToTable("Outbox");
    }
}

/// <summary>
/// Entidade para representar uma entrada na tabela Outbox
/// </summary>
public class OutboxEntry
{
    public Guid Id { get; set; }
    
    public string DomainEventType { get; set; } = string.Empty;
    
    public string DomainEventJson { get; set; } = string.Empty;
    
    public DateTime OccurredAt { get; set; }
    
    public DateTime? ProcessedAt { get; set; }
    
    public string? Error { get; set; }
}
