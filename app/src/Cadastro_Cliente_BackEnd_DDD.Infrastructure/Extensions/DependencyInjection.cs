using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
// using Cadastro_Cliente_BackEnd_DDD.Application.Interfaces;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Context;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.Identity;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.UnitOfWork;
using Cadastro_Cliente_BackEnd_DDD.Infrastructure.BackgroundServices;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Extensions;

/// <summary>
/// Extensão para registrar dependências da Infrastructure na Injeção de Dependência
/// 
/// Padrão: Extension methods para organizar DI registrations
/// Isso mantém o Program.cs limpo e organizado
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string jwtSecretKey)
    {
        // DbContext
        services.AddDbContext<MsGestaoDbContext>(options =>
            options.UseSqlServer(connectionString,
                sqlOptions => sqlOptions
                    .MigrationsAssembly("Cadastro_Cliente_BackEnd_DDD.Infrastructure")
                    .CommandTimeout(30)
                    .EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null)));
        
        // UnitOfWork e Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        
        // // Identity e JWT
        // services.AddScoped<ITokenService>(_ =>
        //     new TokenService(
        //         jwtSecretKey,
        //         issuer: "MsGestao",
        //         audience: "MsGestaoApp"));
        
        services.AddScoped<ICurrentUser, CurrentUser>();
        
        // HttpContextAccessor para CurrentUser acessar Claims
        services.AddHttpContextAccessor();
        
        // BackgroundService para processar Outbox
        services.AddHostedService<ProcessOutboxBackgroundService>();
        
        return services;
    }
}
