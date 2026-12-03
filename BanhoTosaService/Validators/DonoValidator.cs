using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class DonoValidator : AbstractValidator<Dono>
    {
        public DonoValidator()
        {
            RuleFor(dono => dono.Nome)
                .NotEmpty();

            RuleFor(dono => dono.CPF)
                .NotEmpty()
                .Matches(@"^\d{11}$");

            RuleFor(dono => dono.Telefone)
                .NotEmpty()
                .Matches(@"^\d{10,11}$");

            RuleFor(dono => dono.QntServicos)
                .GreaterThanOrEqualTo(0);
        }
    }
}
