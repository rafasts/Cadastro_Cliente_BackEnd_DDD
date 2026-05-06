namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common.Exceptions;

/// <summary>
/// Exceção base para todas as exceções de domínio
/// Exceções de domínio representam violações de regras de negócio
/// </summary>
public abstract class DomainException : Exception
{
    public string ErrorCode { get; protected set; }
    
    protected DomainException(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
    }
}
