namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Exceptions;

using Common.Exceptions;

/// <summary>
/// Exceção lançada quando tenta-se quitar um lançamento expirado
/// </summary>
public class LancamentoExpiradoException : DomainException
{
    public Guid LancamentoId { get; private set; }
    
    public DateTime DataExpiracao { get; private set; }
    
    public LancamentoExpiradoException(Guid lancamentoId, DateTime dataExpiracao) 
        : base($"O lançamento {lancamentoId} expirou em {dataExpiracao:dd/MM/yyyy}", "LANCAMENTO_EXPIRADO")
    {
        LancamentoId = lancamentoId;
        DataExpiracao = dataExpiracao;
    }
}
