
namespace ZWine.Application.Contracts.Auth;
public sealed class RegisterRequest
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public bool MarketingConsent { get; set; }
    public DateOnly DateOfBirth { get; set; }
}