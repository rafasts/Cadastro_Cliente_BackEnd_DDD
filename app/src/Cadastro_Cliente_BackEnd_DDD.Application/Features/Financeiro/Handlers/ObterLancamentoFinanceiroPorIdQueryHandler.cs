using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Application.Common;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.DTOs;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Queries;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Handlers;

/// <summary>
/// HANDLER: ObterLancamentoFinanceiroPorIdQueryHandler
/// 
/// Responsável por executar a lógica de leitura (Query) para obter um lançamento
/// 
/// Nota: Queries NÃO utilizam TransactionBehavior
/// Queries leem de um ReadDb separado (CQRS real)
/// Isso garante menor latência em leituras
/// 
/// Padrão CQRS:
/// - Commands modificam o domain (escritas caram em Outbox)
/// - Depois o BackgroundService processa Outbox e atualiza ReadDb
/// - Queries leem do ReadDb (mais rápido)
/// </summary>
public class ObterLancamentoFinanceiroPorIdQueryHandler 
    : IRequestHandler<ObterLancamentoFinanceiroPorIdQuery, Result<LancamentoFinanceiroResponseDto>>
{
    // TODO: Injetar IReadDbContext (SQL Server separado apenas para leitura)
    // Por enquanto usaremos a mesma conexão
    
    public async Task<Result<LancamentoFinanceiroResponseDto>> Handle(
        ObterLancamentoFinanceiroPorIdQuery request,
        CancellationToken cancellationToken)
    {
        // Este é um exemplo simplificado
        // Em produção, isso viria de um ReadDb separado
        
        // TODO: Implementar com ReadDb
        // var readDb = await _readDbContext.Lancamentos
        //     .Where(l => l.Id == request.LancamentoId)
        //     .Select(l => new LancamentoFinanceiroResponseDto
        //     {
        //         Id = l.Id,
        //         Descricao = l.Descricao,
        //         ...
        //     })
        //     .FirstOrDefaultAsync(cancellationToken);
        
        await Task.Delay(100, cancellationToken); // Simular delay de BD
        
        return Result<LancamentoFinanceiroResponseDto>.Ok(
            new LancamentoFinanceiroResponseDto
            {
                Id = request.LancamentoId,
                Descricao = "Lançamento simulado",
                Valor = 1000m,
                Juros = 0,
                Tipo = "Receita",
                Status = "Aberto",
                DataVencimento = DateTime.UtcNow.AddDays(30),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "sistema"
            },
            "Lançamento obtido com sucesso");
    }
}
