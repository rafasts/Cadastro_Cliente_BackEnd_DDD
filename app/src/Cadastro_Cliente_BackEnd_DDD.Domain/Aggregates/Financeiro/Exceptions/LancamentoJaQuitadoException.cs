namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Exceptions;

using Common.Exceptions;

/// <summary>
/// Exceção lançada quando tenta-se quitar um lançamento já quitado
/// </summary>
public class LancamentoJaQuitadoException : DomainException
{
    public Guid LancamentoId { get; private set; }
    
    public LancamentoJaQuitadoException(Guid lancamentoId) 
        : base($"O lançamento {lancamentoId} já foi quitado", "LANCAMENTO_JA_QUITADO")
    {
        LancamentoId = lancamentoId;
    }
}
