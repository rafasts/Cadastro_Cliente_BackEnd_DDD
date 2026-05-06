using Microsoft.Extensions.DependencyInjection;
using MediatR;
using FluentValidation;
using Cadastro_Cliente_BackEnd_DDD.Application.Behaviors;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Extensions;

/// <summary>
/// Extensão para registrar dependências da Application
/// 
/// Registra:
/// - MediatR e Handlers
/// - FluentValidation
/// - MediatR Behaviors (pipeline)
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR - registra handlers automaticamente
        services.AddMediatR(config =>
            config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        
        // FluentValidation - registra validadores automaticamente
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        
        // MediatR Behaviors (Pipeline) - executam em ordem
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
        
        return services;
    }
}
