using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class ServicoValidator : AbstractValidator<Servico>
    {
        public ServicoValidator()
        {
            RuleFor(servico => servico.Tarefa)
                .IsInEnum();

            RuleFor(servico => servico.Valor)
                .GreaterThan(0);
        }
    }
}
