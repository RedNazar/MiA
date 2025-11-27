using FluentValidation;
using MyWebAPIMongoDB.Models;

namespace MyWebAPIMongoDB.Validators
{
    public class TeamValidator : AbstractValidator<TeamItem>
    {
        public TeamValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Назва команди є обов'язковою.")
                .MaximumLength(100).WithMessage("Назва команди не може бути довшою за 100 символів.");

            RuleFor(x => x.MaxPlayers)
                .GreaterThan(0).WithMessage("MaxPlayers має бути більшим за 0.")
                .LessThanOrEqualTo(30).WithMessage("MaxPlayers не може перевищувати 30.");
        }
    }
}