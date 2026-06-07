
using FluentValidation;

namespace ZWine.Application.Features.Auth.Commands.ChangePassword;
public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        // Validate Password Strength
        RuleFor(x => x.ChangePasswordInfo.NewPassword)
            .NotEmpty().WithMessage("Password is required")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,128}$")
            .WithMessage("Password must be 8-128 characters and contain at least one uppercase letter, lowercase letter, number, and special character");
    }
}