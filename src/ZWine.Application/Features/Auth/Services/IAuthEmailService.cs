using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Users;

namespace ZWine.Application.Features.Auth.Services;
public interface IAuthEmailService
{
    Task SendEmailVerificationAsync(User user, string code);
    Task SendSafetyWarningAsync(User user, string message);
    Task<Result> SendPasswordResetEmailAsync(User user, string token);
}