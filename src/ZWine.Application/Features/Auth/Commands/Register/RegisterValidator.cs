using FluentValidation;

namespace ZWine.Application.Features.Auth.Commands.Register;
public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        // Validate Email Format
        RuleFor(x => x.RegisterInfo.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        // Validate Password Strength
        RuleFor(x => x.RegisterInfo.Password)
            .NotEmpty().WithMessage("Password is required")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,128}$")
            .WithMessage("Password must be 8-128 characters and contain at least one uppercase letter, lowercase letter, number, and special character");
    }
}