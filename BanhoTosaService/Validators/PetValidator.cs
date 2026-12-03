
using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class PetValidator : AbstractValidator<Pet>
    {
        public PetValidator()
        {
            RuleFor(pet => pet.Nome)
                .NotEmpty().NotNull().WithMessage("O nome do pet é obrigatório.")
                .MaximumLength(100).WithMessage("O nome do pet deve ter no máximo 100 caracteres.");

            RuleFor(pet => pet.Especie)
                .NotEmpty().NotNull().WithMessage("A espécie do pet é obrigatória.")
                .MaximumLength(50).WithMessage("A espécie do pet deve ter no máximo 50 caracteres.");

            RuleFor(pet => pet.Porte)
                .IsInEnum().WithMessage("O porte do pet deve ser informado corretamente.");

            RuleFor(pet => pet.Dono)
                .NotNull().WithMessage("O dono do pet deve ser informado.");
        }
    }
}
