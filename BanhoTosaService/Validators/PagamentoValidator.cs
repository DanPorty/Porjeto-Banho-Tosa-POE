
using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class PagamentoValidator : AbstractValidator<Pagamento>
    {
        public PagamentoValidator()
        {
            RuleFor(pagamento => pagamento.ValorTotal)
                .GreaterThanOrEqualTo(0).WithMessage("O valor total não pode ser negativo.");

            RuleFor(pagamento => pagamento.MetodoPag)
                .NotEmpty().NotNull().WithMessage("O método de pagamento é obrigatório.")
                .MaximumLength(50).WithMessage("O método de pagamento deve ter no máximo 50 caracteres.");

            RuleFor(pagamento => pagamento.Agendamento)
                .NotNull().WithMessage("O agendamento do pagamento deve ser informado.");
        }
    }
}
