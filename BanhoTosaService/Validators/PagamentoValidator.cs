using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class PagamentoValidator : AbstractValidator<Pagamento>
    {
        public PagamentoValidator()
        {
            RuleFor(pagamento => pagamento.ValorTotal)
                .GreaterThanOrEqualTo(0);

            RuleFor(pagamento => pagamento.MetodoPag)
                .NotEmpty();
        }
    }
}
