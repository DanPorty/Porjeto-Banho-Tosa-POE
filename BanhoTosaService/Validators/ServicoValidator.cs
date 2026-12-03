
using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class ServicoValidator : AbstractValidator<Servico>
    {
        public ServicoValidator()
        {
            RuleFor(servico => servico.Tarefa)
                .IsInEnum().WithMessage("A tarefa deve ser informada corretamente.");

            RuleFor(servico => servico.Valor)
                .GreaterThan(0).WithMessage("O valor do serviço deve ser maior que zero.");
        }
    }
}
