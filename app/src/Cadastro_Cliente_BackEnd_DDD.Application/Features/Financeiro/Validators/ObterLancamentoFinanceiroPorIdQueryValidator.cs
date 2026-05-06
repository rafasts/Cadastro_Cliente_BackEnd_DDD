using FluentValidation;

namespace Cadastro_Cliente_BackEnd_DDD.Application.Features.Financeiro.Validators;

/// <summary>
/// Validador para a Query ObterLancamentoFinanceiroPorId
/// </summary>
public class ObterLancamentoFinanceiroPorIdQueryValidator : AbstractValidator<Queries.ObterLancamentoFinanceiroPorIdQuery>
{
    public ObterLancamentoFinanceiroPorIdQueryValidator()
    {
        RuleFor(x => x.LancamentoId)
            .NotEmpty()
            .WithMessage("Id do lançamento é obrigatório");
    }
}
