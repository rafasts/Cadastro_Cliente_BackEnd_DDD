namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.DTOs;

/// <summary>
/// DTO para quitar um lançamento financeiro
/// </summary>
public class QuitarLancamentoFinanceiroDto
{
    public Guid LancamentoId { get; set; }
    
    public DateTime DataQuitacao { get; set; }
}
