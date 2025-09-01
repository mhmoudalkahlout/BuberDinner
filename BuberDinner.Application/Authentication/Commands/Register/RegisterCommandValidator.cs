using FluentValidation;

namespace BuberDinner.Application.Authentication.Commands.Register
{
    public class LoginQueryValidator : AbstractValidator<RegisterCommand>
    {
        public LoginQueryValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().MinimumLength(6)
                .WithMessage("Password must be at least 6 characters");
        }
    }
}
