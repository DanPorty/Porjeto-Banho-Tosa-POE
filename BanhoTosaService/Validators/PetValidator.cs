using BanhoTosaDomain.Classes;
using FluentValidation;

namespace BanhoTosaService.Validators
{
    public class PetValidator : AbstractValidator<Pet>
    {
        public PetValidator()
        {
            RuleFor(pet => pet.Nome)
                .NotEmpty();

            RuleFor(pet => pet.Especie)
                .NotEmpty();

            RuleFor(pet => pet.Porte)
                .IsInEnum();
        }
    }
}
