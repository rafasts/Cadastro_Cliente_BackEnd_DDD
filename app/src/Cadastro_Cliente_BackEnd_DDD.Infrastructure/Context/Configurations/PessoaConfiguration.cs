using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Entities;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context.Configurations;

/// <summary>
/// Configuração do EF Core para Pessoa
/// </summary>
public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedNever();
        
        builder.Property(x => x.Nome)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(255);
        
        builder.Property(x => x.Telefone)
            .IsRequired()
            .HasMaxLength(20);
        
        builder.Property(x => x.Documento)
            .IsRequired()
            .HasMaxLength(20);
        
        builder.Property(x => x.Endereco)
            .HasMaxLength(500);
        
        builder.ToTable("Pessoas");
    }
}
