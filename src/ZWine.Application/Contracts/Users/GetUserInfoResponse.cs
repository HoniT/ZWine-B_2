
using ZWine.Domain.Enums.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Contracts.Users;
public sealed class GetUserInfoResponse
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Email Email { get; set; } = null!;
    public PhoneNumber PhoneNumber { get; set; } = null!;
    public DateOnly DateOfBirth { get; set; }
    public bool MarketingConsent { get; set; }
    public string Role { get; set; } = string.Empty;
}