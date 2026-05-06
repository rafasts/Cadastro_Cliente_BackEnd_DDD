using MediatR;
using Microsoft.Extensions.Logging;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Behaviors;

/// <summary>
/// BEHAVIOR: LoggingBehavior
/// 
/// Este behavior realiza logging estruturado de todas as operações
/// Implementa Serilog para logs em estrutura JSON
/// </summary>
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        try
        {
            _logger.LogInformation(
                "Iniciando execução de {RequestName} com dados: {@Request}",
                requestName,
                request);
            
            var response = await next();
            
            stopwatch.Stop();
            _logger.LogInformation(
                "Conclusão bem-sucedida de {RequestName} em {Milliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);
            
            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(
                ex,
                "Erro ao executar {RequestName} após {Milliseconds}ms",
                requestName,
                stopwatch.ElapsedMilliseconds);
            
            throw;
        }
    }
}
