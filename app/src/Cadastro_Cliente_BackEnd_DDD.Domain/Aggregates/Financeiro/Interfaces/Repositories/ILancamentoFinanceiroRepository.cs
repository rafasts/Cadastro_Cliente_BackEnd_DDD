namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Interfaces.Repositories;

using Common.Interfaces;

/// <summary>
/// Interface específica para repositório de LançamentoFinanceiro
/// Herda de IRepository genérico + adiciona métodos específicos do domínio
/// </summary>
public interface ILancamentoFinanceiroRepository : IRepository<LancamentoFinanceiro>
{
    /// <summary>
    /// Buscar todos os lançamentos de uma pessoa
    /// </summary>
    Task<IEnumerable<LancamentoFinanceiro>> ObterPorPessoaAsync(Guid pessoaId, CancellationToken cancellation = default);
    
    /// <summary>
    /// Buscar lançamentos vencidos não quitados
    /// </summary>
    Task<IEnumerable<LancamentoFinanceiro>> ObterVencidosNaoQuitadosAsync(CancellationToken cancellation = default);
    
    /// <summary>
    /// Buscar lançamentos por status
    /// </summary>
    Task<IEnumerable<LancamentoFinanceiro>> ObterPorStatusAsync(Enums.StatusLancamento status, CancellationToken cancellation = default);
}
