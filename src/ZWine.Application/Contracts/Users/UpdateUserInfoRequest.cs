
namespace ZWine.Application.Contracts.Users;
public sealed class UpdateUserInfoRequest
{
    public string? FirstName { get; set; } = null;
    public string? LastName { get; set; } = null;
    public string? PhoneNumber { get; set; } = null;
    public DateOnly? DateOfBirth { get; set; } = null;
    public bool? MarketingConsent { get; set; } = null;
}