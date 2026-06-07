
namespace ZWine.Application.Contracts.ShippingAddresses;
public sealed class AddShippingAddressRequest
{
    public string Alias { get; set; } = string.Empty; 
    public string RecipientName { get; set; } = string.Empty; 
    public string PhoneNumber { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;
    public string? StateOrProvince { get; set; } = null;
    public string City { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string? OtherDetails { get; set; } = null;
    public string ZipCode { get; set; } = string.Empty;
}