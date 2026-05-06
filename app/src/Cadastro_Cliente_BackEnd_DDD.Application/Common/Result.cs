using System.Net;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Common;

/// <summary>
/// Padrão Result para retorno de operações
/// Encapsula sucesso/falha com status codes padronizados
/// Sem dados genéricos
/// </summary>
public class Result
{
    public bool IsSuccess { get; protected set; }
    public int StatusCode { get; protected set; }
    public string Message { get; protected set; }
    public string? ErrorCode { get; protected set; }
    public Dictionary<string, string[]>? Errors { get; protected set; }
    
    protected Result()
    {
        IsSuccess = false;
        StatusCode = (int)HttpStatusCode.InternalServerError;
        Message = "Erro desconhecido";
    }
    
    protected Result(bool isSuccess, int statusCode, string message, string? errorCode = null, Dictionary<string, string[]>? errors = null)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        Message = message;
        ErrorCode = errorCode;
        Errors = errors;
    }
    
    public static Result Ok(string message = "Operação realizada com sucesso")
        => new(true, (int)HttpStatusCode.OK, message);
    
    public static Result Created(string message = "Recurso criado com sucesso")
        => new(true, (int)HttpStatusCode.Created, message);
    
    public static Result BadRequest(string message, string? errorCode = null, Dictionary<string, string[]>? errors = null)
        => new(false, (int)HttpStatusCode.BadRequest, message, errorCode, errors);
    
    public static Result Unauthorized(string message = "Não autorizado")
        => new(false, (int)HttpStatusCode.Unauthorized, message, "UNAUTHORIZED");
    
    public static Result Forbidden(string message = "Acesso proibido")
        => new(false, (int)HttpStatusCode.Forbidden, message, "FORBIDDEN");
    
    public static Result NotFound(string message = "Recurso não encontrado")
        => new(false, (int)HttpStatusCode.NotFound, message, "NOT_FOUND");
    
    public static Result Conflict(string message, string? errorCode = null)
        => new(false, (int)HttpStatusCode.Conflict, message, errorCode);
    
    public static Result ValidationFailed(Dictionary<string, string[]> errors)
        => new(false, (int)HttpStatusCode.BadRequest, "Uma ou mais validações falharam", "VALIDATION_FAILED", errors);
    
    public static Result ServerError(string message = "Erro interno do servidor")
        => new(false, (int)HttpStatusCode.InternalServerError, message, "INTERNAL_SERVER_ERROR");
}

/// <summary>
/// Padrão Result genérico com dados de retorno
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; set; }
    
    private Result() { }
    
    private Result(bool isSuccess, int statusCode, string message, T? data = default, string? errorCode = null, Dictionary<string, string[]>? errors = null)
        : base(isSuccess, statusCode, message, errorCode, errors)
    {
        Data = data;
    }
    
    public static Result<T> Ok(T data, string message = "Operação realizada com sucesso")
        => new(true, (int)HttpStatusCode.OK, message, data);
    
    public static Result<T> Created(T data, string message = "Recurso criado com sucesso")
        => new(true, (int)HttpStatusCode.Created, message, data);
    
    public new static Result<T> BadRequest(string message, string? errorCode = null, Dictionary<string, string[]>? errors = null)
        => new(false, (int)HttpStatusCode.BadRequest, message, default, errorCode, errors);
    
    public new static Result<T> Unauthorized(string message = "Não autorizado")
        => new(false, (int)HttpStatusCode.Unauthorized, message, default, "UNAUTHORIZED");
    
    public new static Result<T> Forbidden(string message = "Acesso proibido")
        => new(false, (int)HttpStatusCode.Forbidden, message, default, "FORBIDDEN");
        
    public new static Result<T> NotFound(string message = "Recurso não encontrado")
        => new(false, (int)HttpStatusCode.NotFound, message, default, "NOT_FOUND");
    
    public new static Result<T> Conflict(string message, string? errorCode = null)
        => new(false, (int)HttpStatusCode.Conflict, message, default, errorCode);
    
    public new static Result<T> ValidationFailed(Dictionary<string, string[]> errors)
        => new(false, (int)HttpStatusCode.BadRequest, "Uma ou mais validações falharam", default, "VALIDATION_FAILED", errors);
    
    public new static Result<T> ServerError(string message = "Erro interno do servidor")
        => new(false, (int)HttpStatusCode.InternalServerError, message, default, "INTERNAL_SERVER_ERROR");
}