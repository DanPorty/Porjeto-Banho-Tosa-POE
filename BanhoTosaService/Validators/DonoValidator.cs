
using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class DonoValidator : AbstractValidator<Dono>
    {
        public DonoValidator()
        {
            RuleFor(dono => dono.Nome)
                .NotEmpty().NotNull().WithMessage("O nome do dono é obrigatório.")
                .MaximumLength(100).WithMessage("O nome do dono deve ter no máximo 100 caracteres.");

            RuleFor(dono => dono.CPF)
                .NotEmpty().NotNull().WithMessage("O CPF do dono é obrigatório.")
                .Matches(@"^\d{11}$").WithMessage("O CPF deve conter 11 números.");

            RuleFor(dono => dono.Telefone)
                .NotEmpty().NotNull().WithMessage("O telefone do dono é obrigatório.")
                .Matches(@"^\d{10,11}$").WithMessage("O telefone deve conter 10 ou 11 números.");

            RuleFor(dono => dono.QntServicos)
                .GreaterThanOrEqualTo(0).WithMessage("A quantidade de serviços não pode ser negativa.");
        }
    }
}
