namespace Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;

/// <summary>
/// Interface para obter informações do usuário atual
/// Implementação em Infrastructure usando Claims do JWT
/// </summary>
public interface ICurrentUser
{
    Guid UserId { get; }
    string? Username { get; }
    string? Email { get; }
    IEnumerable<string> Roles { get; }
    IEnumerable<string> Permissions { get; }
    
    bool IsAuthenticated { get; }
    
    bool HasPermission(string permission);
    bool HasRole(string role);
}
