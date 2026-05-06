using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.Json;
using Cadastro_Cliente_BackEnd_DDD.Application.Common;

namespace Cadastro_Cliente_BackEnd_DDD.Api.Middleware;

/// <summary>
/// Middleware Global de tratamento de exceções
/// 
/// Centraliza o tratamento de erros da aplicação
/// Responsável por:
/// 1. Capturar exceções não tratadas
/// 2. Converter em resposta HTTP apropriada
/// 3. Logar erros estruturados
/// 4. Retornar JSON uniforme
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    
    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exceção não tratada: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }
    
    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        object response = exception switch
        {
            FluentValidation.ValidationException validationEx => new
            {
                status = HttpStatusCode.BadRequest,
                message = "Uma ou mais validações falharam",
                errorCode = "VALIDATION_FAILED",
                errors = validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
            },
            UnauthorizedAccessException => new
            {
                status = HttpStatusCode.Unauthorized,
                message = "Não autorizado",
                errorCode = "UNAUTHORIZED",
                errors = (object)null
            },
            _ => new
            {
                status = HttpStatusCode.InternalServerError,
                message = "Erro interno do servidor",
                errorCode = "INTERNAL_SERVER_ERROR",
                errors = (object)null
            }
        };
        
        context.Response.StatusCode = (int)((dynamic)response).status;
        return context.Response.WriteAsJsonAsync(response);
    }
}
