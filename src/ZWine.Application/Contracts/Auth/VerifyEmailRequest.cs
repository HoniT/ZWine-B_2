
namespace ZWine.Application.Contracts.Auth;
public sealed class VerifyEmailRequest
{
    public string Email { get; set; } = null!;
    public string Code { get; set; } = null!;
}