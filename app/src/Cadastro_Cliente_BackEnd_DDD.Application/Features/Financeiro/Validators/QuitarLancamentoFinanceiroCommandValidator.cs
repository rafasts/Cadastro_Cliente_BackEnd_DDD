using FluentValidation;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Validators;

/// <summary>
/// Validador para o Command QuitarLancamentoFinanceiro
/// FluentValidation oferece uma forma limpa e fluída de validar
/// </summary>
public class QuitarLancamentoFinanceiroCommandValidator : AbstractValidator<Commands.QuitarLancamentoFinanceiroCommand>
{
    public QuitarLancamentoFinanceiroCommandValidator()
    {
        RuleFor(x => x.LancamentoId)
            .NotEmpty()
            .WithMessage("Id do lançamento é obrigatório");
        
        RuleFor(x => x.DataQuitacao)
            .NotEmpty()
            .WithMessage("Data de quitação é obrigatória")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Data de quitação não pode ser no futuro");
    }
}
