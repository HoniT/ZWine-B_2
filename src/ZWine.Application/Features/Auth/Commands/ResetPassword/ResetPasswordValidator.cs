
using FluentValidation;

namespace ZWine.Application.Features.Auth.Commands.ResetPassword;
public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        // Validate Password Strength
        RuleFor(x => x.ResetPasswordInfo.NewPassword)
            .NotEmpty().WithMessage("Password is required")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,128}$")
            .WithMessage("Password must be 8-128 characters and contain at least one uppercase letter, lowercase letter, number, and special character");
    }
}