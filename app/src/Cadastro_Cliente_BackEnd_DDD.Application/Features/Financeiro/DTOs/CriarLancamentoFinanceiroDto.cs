namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.DTOs;

/// <summary>
/// DTO para criar um novo lançamento financeiro
/// DTOs são simples estruturas de dados sem lógica
/// </summary>
public class CriarLancamentoFinanceiroDto
{
    public string Descricao { get; set; } = string.Empty;
    
    public decimal Valor { get; set; }
    
    public int Tipo { get; set; } // 1=Receita, 2=Despesa, 3=Transferencia
    
    public DateTime DataVencimento { get; set; }
    
    public Guid PessoaId { get; set; }
    
    public Guid ContaBancariaId { get; set; }
    
    public Guid CentroCustoId { get; set; }
    
    public Guid FormaPagamentoId { get; set; }
    
    public Guid PlanoContaId { get; set; }
    
    public string? Observacoes { get; set; }
}
