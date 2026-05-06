namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Entities;

using Common;

/// <summary>
/// Entidade: Pessoa (cliente/fornecedor)
/// Entidades possuem identidade única
/// </summary>
public class Pessoa : BaseEntity
{
    public string Nome { get; private set; }
    
    public string Email { get; private set; }
    
    public string Telefone { get; private set; }
    
    public string Documento { get; private set; } // CPF ou CNPJ
    
    public string? Endereco { get; private set; }
    
    private Pessoa() { }
    
    public Pessoa(string nome, string email, string telefone, string documento)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser vazio", nameof(nome));
        
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email não pode ser vazio", nameof(email));
        
        if (string.IsNullOrWhiteSpace(documento))
            throw new ArgumentException("Documento não pode ser vazio", nameof(documento));
        
        Nome = nome;
        Email = email;
        Telefone = telefone;
        Documento = documento;
    }
    
    public void Atualizar(string nome, string email, string telefone, string? endereco, string atualizadoPor)
    {
        Nome = nome;
        Email = email;
        Telefone = telefone;
        Endereco = endereco;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = atualizadoPor;
    }
}
