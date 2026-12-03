
using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class DescontoServicoValidator : AbstractValidator<DescontoServico>
    {
        public DescontoServicoValidator()
        {
            RuleFor(desconto => desconto.Porcentagem)
                .InclusiveBetween(0, 100).WithMessage("A porcentagem do desconto deve estar entre 0 e 100.");

            RuleFor(desconto => desconto.Tipo)
                .IsInEnum().WithMessage("O tipo de desconto deve ser informado corretamente.");
        }
    }
}
