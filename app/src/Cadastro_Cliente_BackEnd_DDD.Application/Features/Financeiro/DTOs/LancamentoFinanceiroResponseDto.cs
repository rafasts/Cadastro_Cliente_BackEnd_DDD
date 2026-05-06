namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.DTOs;

/// <summary>
/// DTO de resposta para lançamento financeiro
/// Retorna apenas informações públicas do agregado
/// </summary>
public class LancamentoFinanceiroResponseDto
{
    public Guid Id { get; set; }
    
    public string Descricao { get; set; } = string.Empty;
    
    public decimal Valor { get; set; }
    
    public decimal Juros { get; set; }
    
    public string Tipo { get; set; } = string.Empty;
    
    public string Status { get; set; } = string.Empty;
    
    public DateTime DataVencimento { get; set; }
    
    public DateTime? DataQuitacao { get; set; }
    
    public Guid PessoaId { get; set; }
    
    public string? PessoaNome { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public string? CreatedBy { get; set; }
    
    public DateTime? UpdatedAt { get; set; }
    
    public string? UpdatedBy { get; set; }
}
