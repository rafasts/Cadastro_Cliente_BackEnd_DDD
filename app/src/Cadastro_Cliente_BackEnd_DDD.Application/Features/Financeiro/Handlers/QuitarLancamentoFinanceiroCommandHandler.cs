using MediatR;
using Cadastro_Cliente_BackEnd_DDD.Application.Common;
using Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Commands;
using Cadastro_Cliente_BackEnd_DDD.Domain.Common.Interfaces;
using Cadastro_Cliente_BackEnd_DDD.Domain.Aggregates.Financeiro.Exceptions;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Handlers;

/// <summary>
/// HANDLER: QuitarLancamentoFinanceiroCommandHandler
/// 
/// Responsável por executar a lógica de negócio do Command QuitarLancamentoFinanceiro
/// 
/// FLUXO DE EXECUÇÃO (conforme requisito obrigatório):
/// 1. Validar request                      ← Delegado ao ValidationBehavior ✓
/// 2. Verificar permissão                  ← Delegado ao AuthorizationBehavior ✓
/// 3. Abrir transação                      ← Delegado ao TransactionBehavior ✓
/// 4. Carregar aggregate                   ← Aqui (linha 35)
/// 5. Executar regra de domínio            ← Aqui (linha 42)
/// 6. Gerar Domain Event                   ← Aqui (dentro de Quitar())
/// 7. Salvar banco                         ← Delegado ao TransactionBehavior ✓
/// 8. Gravar Outbox                        ← Delegado à Infrastructure ✓
/// 9. Commit                               ← Delegado ao TransactionBehavior ✓
/// 10. Processar evento depois             ← Delegado ao BackgroundService ✓
/// </summary>
public class QuitarLancamentoFinanceiroCommandHandler : IRequestHandler<QuitarLancamentoFinanceiroCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    
    public QuitarLancamentoFinanceiroCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }
    
    public async Task<Result<Guid>> Handle(
        QuitarLancamentoFinanceiroCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Passo 4: Carregar o agregado do banco de dados
            var lancamento = await _unitOfWork.LancamentoFinanceiroRepository
                .GetByIdAsync(request.LancamentoId, cancellationToken);
            
            if (lancamento == null)
                return Result<Guid>.NotFound($"Lançamento {request.LancamentoId} não encontrado");
            
            // Passo 5: Executar a regra de domínio (Quitar)
            // Isso também gera o Domain Event (Passo 6)
            lancamento.Quitar(request.DataQuitacao, _currentUser.Username!);
            
            // Passo 7: Atualizar o agregado no repositório
            _unitOfWork.LancamentoFinanceiroRepository.Update(lancamento);
            
            // Passos 8-9: SaveChangesAsync salva no BD e em Outbox, depois faz commit
            // (Delegado ao TransactionBehavior)
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            // Passo 10: Processar evento depois é delegado ao BackgroundService
            // que processa a tabela Outbox
            
            return Result<Guid>.Ok(
                lancamento.Id,
                $"Lançamento {lancamento.Id} quitado com sucesso");
        }
        catch (LancamentoJaQuitadoException ex)
        {
            return Result<Guid>.Conflict(ex.Message, ex.ErrorCode);
        }
        catch (LancamentoExpiradoException ex)
        {
            return Result<Guid>.Conflict(ex.Message, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            return Result<Guid>.ServerError($"Erro ao quitar lançamento: {ex.Message}");
        }
    }
}
