using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Application.Common;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.DTOs;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Queries;

/// <summary>
/// QUERY: ObterLancamentoFinanceiroPorId
/// 
/// Queries representam LEITURAS do sistema
/// Não podem modificar estado
/// Padrão CQRS: separação entre escrita (Commands) e leitura (Queries)
/// 
/// Nota: Queries retornam dados de um ReadDb (CQRS real)
/// Isso garante alta performance para leituras
/// </summary>
public class ObterLancamentoFinanceiroPorIdQuery : IRequest<Result<LancamentoFinanceiroResponseDto>>
{
    public Guid LancamentoId { get; set; }
    
    public ObterLancamentoFinanceiroPorIdQuery(Guid lancamentoId)
    {
        LancamentoId = lancamentoId;
    }
}
