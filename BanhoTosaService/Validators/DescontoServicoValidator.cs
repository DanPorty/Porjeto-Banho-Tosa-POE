using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class DescontoServicoValidator : AbstractValidator<DescontoServico>
    {
        public DescontoServicoValidator()
        {
            RuleFor(desconto => desconto.Porcentagem)
                .InclusiveBetween(0, 100);

            RuleFor(desconto => desconto.Tipo)
                .IsInEnum();
        }
    }
}
