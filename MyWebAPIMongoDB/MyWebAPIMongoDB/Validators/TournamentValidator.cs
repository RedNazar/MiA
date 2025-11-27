using FluentValidation;
using MyWebAPIMongoDB.Models;

namespace MyWebAPIMongoDB.Validators
{
    public class TournamentValidator : AbstractValidator<TournamentItem>
    {
        public TournamentValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Id має бути більшим за 0.");

            RuleFor(x => x.MaxTeams)
                .GreaterThan(1)
                .WithMessage("MaxTeams має бути більшим за 1.")
                .LessThanOrEqualTo(128)
                .WithMessage("MaxTeams не може бути більшим за 128.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name є обов'язковим.")
                .MaximumLength(100).WithMessage("Name не може бути довшим за 100 символів.");

            RuleFor(x => x.Format)
                .NotEmpty().WithMessage("Format є обов'язковим.")
                .MaximumLength(50).WithMessage("Format не може бути довшим за 50 символів.");
        }
    }
}