using System.Security.Claims;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Cadastro_Cliente_BackEnd_DDD.Infrastructure.Identity;

/// <summary>
/// Implementação de CurrentUser
/// Extrai informações do usuário a partir dos Claims do JWT
/// 
/// Fluxo:
/// 1. Requisição chega com Authorization: Bearer <token>
/// 2. Middleware válida o token e popula HttpContext.User com Claims
/// 3. CurrentUser extrai informações do Claims
/// 4. Handlers utilizam CurrentUser para validações de autorização
/// </summary>
public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    
    public Guid UserId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
            return Guid.TryParse(claim?.Value, out var id) ? id : Guid.Empty;
        }
    }
    
    public string? Username
    {
        get => _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Name)?.Value;
    }
    
    public string? Email
    {
        get => _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;
    }
    
    public IEnumerable<string> Roles
    {
        get => _httpContextAccessor.HttpContext?.User
            .FindAll(ClaimTypes.Role)
            .Select(c => c.Value) ?? [];
    }
    
    public IEnumerable<string> Permissions
    {
        get => _httpContextAccessor.HttpContext?.User
            .FindAll("permission")
            .Select(c => c.Value) ?? [];
    }
    
    public bool IsAuthenticated
    {
        get => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
    }
    
    public bool HasPermission(string permission)
    {
        return Permissions.Contains(permission);
    }
    
    public bool HasRole(string role)
    {
        return Roles.Contains(role);
    }
}
