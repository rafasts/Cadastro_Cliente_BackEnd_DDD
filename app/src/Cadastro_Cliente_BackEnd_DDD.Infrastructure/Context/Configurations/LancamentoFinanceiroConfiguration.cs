using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context.Configurations;

/// <summary>
/// Configuração do EF Core para LançamentoFinanceiro
/// Define mapeamento, relacionamentos, índices, constraints
/// </summary>
public class LancamentoFinanceiroConfiguration : IEntityTypeConfiguration<LancamentoFinanceiro>
{
    public void Configure(EntityTypeBuilder<LancamentoFinanceiro> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedNever();
        
        builder.Property(x => x.Descricao)
            .IsRequired()
            .HasMaxLength(500);
        
        // Value Object Valor
        builder.OwnsOne(x => x.Valor, v =>
        {
            v.Property(x => x.Quantidade)
                .HasColumnName("ValorQuantidade")
                .HasPrecision(18, 2);
            
            v.Property(x => x.Moeda)
                .HasColumnName("ValorMoeda")
                .HasMaxLength(3)
                .HasDefaultValue("BRL");
        });
        
        // Value Object Juros
        builder.OwnsOne(x => x.Juros, j =>
        {
            j.Property(x => x.TaxaPercentual)
                .HasColumnName("JurosTaxa")
                .HasPrecision(5, 2);
            
            j.Property(x => x.ValorCalculado)
                .HasColumnName("JurosValor")
                .HasPrecision(18, 2);
        });
        
        builder.Property(x => x.Tipo)
            .IsRequired()
            .HasConversion<int>();
        
        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();
        
        builder.Property(x => x.DataVencimento)
            .IsRequired();
        
        builder.Property(x => x.DataQuitacao)
            .IsRequired(false);
        
        // Propriedades de auditoria
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).HasMaxLength(255);
        builder.Property(x => x.UpdatedAt).IsRequired(false);
        builder.Property(x => x.UpdatedBy).HasMaxLength(255);
        builder.Property(x => x.DeletedAt).IsRequired(false);
        builder.Property(x => x.DeletedBy).HasMaxLength(255);
        
        builder.HasQueryFilter(x => !x.IsDeleted);
        
        // Índices para performance
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.PessoaId);
        builder.HasIndex(x => new { x.DataVencimento, x.Status });
        
        builder.ToTable("LancamentosFinanceiros");
    }
}
