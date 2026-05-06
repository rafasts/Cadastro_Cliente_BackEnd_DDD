using Cadastro_Cliente_BackEnd_DDD.Domain.Common;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Entities;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Enums;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Exceptions;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Events;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.ValueObjects;

namespace Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro;

/// <summary>
/// AGGREGATE ROOT - LançamentoFinanceiro
/// 
/// Esta é a raiz de um agregado DDD que encapsula toda a lógica de negócio
/// relacionada a lançamentos financeiros (receitas, despesas, transferências).
/// 
/// Princípios DDD aplicados:
/// - Toda mudança passa pela AggregateRoot
/// - Validação de regras de negócio no domínio
/// - Domain Events para comunicação entre agregados
/// - Value Objects para conceitos como Valor
/// </summary>
public class LancamentoFinanceiro : AggregateRoot
{
    // Propriedades do lançamento
    public string Descricao { get; private set; }
    
    public Valor Valor { get; private set; }
    
    public Juros Juros { get; private set; }
    
    public TipoLancamento Tipo { get; private set; }
    
    public StatusLancamento Status { get; private set; }
    
    public DateTime DataVencimento { get; private set; }
    
    public DateTime? DataQuitacao { get; private set; }
    
    // Relacionamentos com outras entidades
    public Guid PessoaId { get; private set; }
    
    public Guid ContaBancariaId { get; private set; }
    
    public Guid CentroCustoId { get; private set; }
    
    public Guid FormaPagamentoId { get; private set; }
    
    public Guid PlanoContaId { get; private set; }
    
    // Referências para carregamento lazy
    public Pessoa? Pessoa { get; private set; }
    
    public ContaBancaria? ContaBancaria { get; private set; }
    
    public CentroCusto? CentroCusto { get; private set; }
    
    public FormaPagamento? FormaPagamento { get; private set; }
    
    public PlanoConta? PlanoConta { get; private set; }
    
    public string? Observacoes { get; private set; }
    
    // Construtores privados - uso de factory methods
    private LancamentoFinanceiro() => Status = StatusLancamento.Aberto;
    
    /// <summary>
    /// Factory method para criar um novo lançamento
    /// Aplica validações básicas no ato da criação
    /// </summary>
    public static LancamentoFinanceiro Criar(
        string descricao,
        decimal valorQuantidade,
        TipoLancamento tipo,
        DateTime dataVencimento,
        Guid pessoaId,
        Guid contaBancariaId,
        Guid centroCustoId,
        Guid formaPagamentoId,
        Guid planoContaId,
        string criadoPor)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição não pode ser vazia", nameof(descricao));
        
        if (valorQuantidade <= 0)
            throw new ArgumentException("Valor deve ser maior que zero", nameof(valorQuantidade));
        
        if (dataVencimento < DateTime.UtcNow.Date)
            throw new ArgumentException("Data de vencimento não pode ser no passado", nameof(dataVencimento));
        
        var lancamento = new LancamentoFinanceiro
        {
            Id = Guid.NewGuid(),
            Descricao = descricao,
            // Valor = new Valor(valorQuantidade, "BRL"),
            // Juros = Juros.Zero,
            Tipo = tipo,
            Status = StatusLancamento.Aberto,
            DataVencimento = dataVencimento,
            PessoaId = pessoaId,
            ContaBancariaId = contaBancariaId,
            CentroCustoId = centroCustoId,
            FormaPagamentoId = formaPagamentoId,
            PlanoContaId = planoContaId,
            CreatedBy = criadoPor,
            CreatedAt = DateTime.UtcNow,
            Version = 1
        };
        
        return lancamento;
    }
    
    /// <summary>
    /// REGRA DE NEGÓCIO: Quitar lançamento financeiro
    /// 
    /// Fluxo de execução (exatamente como descrito no requisito):
    /// 1. Validar request (delegado ao Command)
    /// 2. Verificar permissão (delegado ao Handler via Behavior)
    /// 3. Abrir transação (delegado ao Handler via Behavior)
    /// 4. Carregar aggregate (aqui) ✓
    /// 5. Executar regra de domínio (aqui) ✓
    /// 6. Gerar Domain Event (aqui) ✓
    /// 7. Salvar banco (delegado ao UnitOfWork)
    /// 8. Gravar Outbox (delegado ao UnitOfWork)
    /// 9. Commit (delegado ao UnitOfWork)
    /// 10. Processar evento depois (delegado ao BackgroundService)
    /// </summary>
    public void Quitar(DateTime dataQuitacao, string quitadoPor)
    {
        // Regra 1: Não pode quitar lançamento já quitado
        if (Status == StatusLancamento.Quitado)
            throw new LancamentoJaQuitadoException(Id);
        
        // Regra 2: Não pode quitar lançamento expirado
        if (dataQuitacao.Date > DataVencimento.AddDays(30).Date)
            throw new LancamentoExpiradoException(Id, DataVencimento.AddDays(30));
        
        // Aplicar regra de negócio
        Status = StatusLancamento.Quitado;
        DataQuitacao = dataQuitacao;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = quitadoPor;
        Version++;
        
        // Gerar Domain Event - será gravado em Outbox
        var evento = new LancamentoQuitadoEvent(
            lancamentoId: Id,
            descricaoLancamento: Descricao,
            // valorLiquido: Valor.Quantidade,
            dataQuitacao: dataQuitacao,
            quitadoPor: quitadoPor);
        
        AddDomainEvent(evento);
    }
    
    /// <summary>
    /// Regra: Atualizar lançamento
    /// </summary>
    public void Atualizar(
        string descricao,
        // decimal valor,
        DateTime dataVencimento,
        string atualizadoPor)
    {
        if (Status == StatusLancamento.Quitado)
            throw new InvalidOperationException("Não é possível atualizar lançamento quitado");
        
        Descricao = descricao;
        // Valor = new Valor(valor, "BRL");
        DataVencimento = dataVencimento;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = atualizadoPor;
        Version++;
    }
    
    /// <summary>
    /// Regra: Cancelar lançamento
    /// </summary>
    public void Cancelar(string canceladoPor)
    {
        if (Status == StatusLancamento.Quitado || Status == StatusLancamento.Cancelado)
            throw new InvalidOperationException("Não é possível cancelar este lançamento");
        
        Status = StatusLancamento.Cancelado;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = canceladoPor;
        Version++;
    }
}