
using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class AgendamentoValidator : AbstractValidator<Agendamento>
    {
        public AgendamentoValidator()
        {
            RuleFor(agendamento => agendamento.Data)
                .NotEmpty().WithMessage("A data do agendamento é obrigatória.");

            RuleFor(agendamento => agendamento.Pet)
                .NotNull().WithMessage("O pet do agendamento deve ser informado.");

            RuleFor(agendamento => agendamento.Servico)
                .NotNull().WithMessage("O serviço do agendamento deve ser informado.");
        }
    }
}
