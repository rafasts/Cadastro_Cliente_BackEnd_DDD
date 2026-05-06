using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Behaviors;

/// <summary>
/// BEHAVIOR: AuthorizationBehavior
/// 
/// Este behavior verifica permissões ANTES de executar o handler
/// 
/// Ordem de Execução:
/// 1. ValidationBehavior
/// 2. AuthorizationBehavior ✓ (aqui)
/// 3. TransactionBehavior
/// 4. Handler
/// </summary>
public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ICurrentUser _currentUser;
    
    public AuthorizationBehavior(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Verificar se usuário está autenticado
        if (!_currentUser.IsAuthenticated)
        {
            throw new UnauthorizedAccessException("Usuário não está autenticado");
        }
        
        // Aqui você pode adicionar verificações de permissões específicas
        // Exemplo: if (!_currentUser.HasPermission("lancamento.quitar"))
        
        return await next();
    }
}
