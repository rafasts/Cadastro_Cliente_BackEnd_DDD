using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Application.Common;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Commands;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.DTOs;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Queries;

namespace Cadastro_Cliente_BackEnd_DDD.Api.Controllers.Financeiro;

/// <summary>
/// Controller - Camada de apresentação da API
/// 
/// Responsabilidades (Controller ENXUTO):
/// 1. Receber requisição HTTP
/// 2. Fazer dispatch do Command/Query via MediatR
/// 3. Retornar resultado (Result pattern)
/// 
/// O que NÃO faz aqui:
/// - Validação (delegado ao Application via validators)
/// - Autorização (delegado ao Application via behaviors)
/// - Lógica de negócio (delegado ao Domain)
/// - Acesso a dados (delegado ao Repositories/Infrastructure)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LancamentosFinanceirosController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<LancamentosFinanceirosController> _logger;
    
    public LancamentosFinanceirosController(
        IMediator mediator,
        ILogger<LancamentosFinanceirosController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    
    /// <summary>
    /// GET /api/lancamentosfinanceiros/{id}
    /// 
    /// Query: ObterLancamentoFinanceiroPorId
    /// Fluxo:
    /// 1. Controller recebe request ✓ (aqui)
    /// 2. MediatR dispatch Query ✓ (linha 37)
    /// 3. ValidationBehavior valida
    /// 4. Handler executa lógica de leitura
    /// 5. Retorna Result com dados
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(Result<LancamentoFinanceiroResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObterPorId(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Obtendo lançamento {LancamentoId}", id);
        
        var query = new ObterLancamentoFinanceiroPorIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);
        
        return StatusCode(result.StatusCode, result);
    }
    
    /// <summary>
    /// POST /api/lancamentosfinanceiros/{id}/quitar
    /// 
    /// Command: QuitarLancamentoFinanceiro
    /// Fluxo completo (conforme requisito obrigatório):
    /// 1. Controller recebe request ✓ (aqui)
    /// 2. MediatR dispatch Command ✓ (linha 62)
    /// 3. ValidationBehavior valida request
    /// 4. AuthorizationBehavior verifica permissão
    /// 5. TransactionBehavior abre transação
    /// 6. Handler carrega aggregate
    /// 7. Handler executa regra (Quitar) gera evento
    /// 8. Handler atualiza no repositório
    /// 9. TransactionBehavior: SaveChangesAsync
    /// 10. SaveChangesAsync: grava em BD + Outbox
    /// 11. TransactionBehavior: CommitAsync
    /// 12. BackgroundService processa Outbox
    /// </summary>
    [HttpPost("{id:guid}/quitar")]
    [Authorize]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Quitar(
        Guid id,
        [FromBody] QuitarLancamentoFinanceiroDto dto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Quitando lançamento {LancamentoId}", id);
        
        var command = new QuitarLancamentoFinanceiroCommand(id, dto.DataQuitacao);
        var result = await _mediator.Send(command, cancellationToken);
        
        return StatusCode(result.StatusCode, result);
    }
}
