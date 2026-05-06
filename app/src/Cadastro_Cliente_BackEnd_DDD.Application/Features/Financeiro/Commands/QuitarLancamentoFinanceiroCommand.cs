using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Application.Common;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Commands;

/// <summary>
/// COMMAND: QuitarLancamentoFinanceiro
/// 
/// Commands representam AÇÕES que mudam o estado do sistema
/// Padrão CQRS: separação entre Command (escrita) e Query (leitura)
/// 
/// MediatR é usado para fazer o dispatch deste comando para o handler correspondente
/// </summary>
public class QuitarLancamentoFinanceiroCommand : IRequest<Result<Guid>>
{
    public Guid LancamentoId { get; set; }
    
    public DateTime DataQuitacao { get; set; }
    
    public QuitarLancamentoFinanceiroCommand(Guid lancamentoId, DateTime dataQuitacao)
    {
        LancamentoId = lancamentoId;
        DataQuitacao = dataQuitacao;
    }
}
