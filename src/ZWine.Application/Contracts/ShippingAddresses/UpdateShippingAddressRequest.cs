
namespace ZWine.Application.Contracts.ShippingAddresses;
public sealed class UpdateShippingAddressRequest
{
    public string? Alias { get; set; } = null; 
    public string? RecipientName { get; set; } = null; 
    public string? PhoneNumber { get; set; } = null;

    public string? Country { get; set; } = null;
    public string? StateOrProvince { get; set; } = null;
    public string? City { get; set; } = null;
    public string? AddressLine { get; set; } = null;
    public string? OtherDetails { get; set; } = null;
    public string? ZipCode { get; set; } = null;
}