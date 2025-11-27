using FluentValidation;
using MyWebAPIMongoDB.Models;

namespace MyWebAPIMongoDB.Validators
{
    public class PlayerValidator: AbstractValidator<PlayerItem>
    {
        public PlayerValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ім'я гравця є обов'язковим.")
                .MinimumLength(2).WithMessage("Ім'я має містити щонайменше 2 символи.")
                .MaximumLength(100).WithMessage("Ім'я не може бути довшим за 100 символів.")
                .Matches(@"^[a-zA-Zа-яА-ЯёЁіІїЇєЄґҐ'\-\s]+$")
                .WithMessage("Ім'я може містити тільки літери, пробіли, дефіси та апострофи.");
        }
    }
}