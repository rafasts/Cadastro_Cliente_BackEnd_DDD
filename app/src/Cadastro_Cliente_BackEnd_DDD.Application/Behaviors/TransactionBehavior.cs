using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Behaviors;

/// <summary>
/// BEHAVIOR: TransactionBehavior
/// 
/// Este behavior gerencia transações de banco de dados
/// Abre transação, executa handler e commit/rollback conforme resultado
/// 
/// Ordem de Execução:
/// 1. ValidationBehavior
/// 2. AuthorizationBehavior
/// 3. TransactionBehavior ✓ (aqui)
/// 4. Handler
/// </summary>
public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    
    public TransactionBehavior(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Apenas aplicar transação em Commands, não em Queries
        // Queries não modificam estado
        if (request.GetType().Name.EndsWith("Query"))
        {
            return await next();
        }
        
        try
        {
            // Passo 3: Abrir transação (conforme requisito)
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            
            // Passo 4-6: Executar handler (carrega aggregate, executa regra, gera evento)
            var response = await next();
            
            // Passo 7-8: Salvar banco e gravar Outbox
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            // Passo 9: Commit
            await _unitOfWork.CommitAsync(cancellationToken);
            
            return response;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
