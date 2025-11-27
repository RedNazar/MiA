using FluentValidation;
using MyWebAPI.Models;

namespace MyWebAPI.Validators
{
    public class TeamValidator : AbstractValidator<TeamItem>
    {
        public TeamValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Id має бути більшим за 0.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name є обов'язковим.")
                .MaximumLength(100).WithMessage("Name не може бути довшим за 100 символів.");

            RuleFor(x => x.MaxPlayers)
                .GreaterThan(1)
                .WithMessage("MaxPlayers має бути більшим за 1.")
                .LessThanOrEqualTo(30)
                .WithMessage("MaxPlayers не може бути більшим за 30.");
        }
    }
}