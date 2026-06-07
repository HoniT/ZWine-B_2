
using ZWine.Domain.Entities.Users;

namespace ZWine.Application.Contracts.ShippingAddresses;
public class ShippingAddressDto
{
    public int Id { get; private set; }
    public string Alias { get; private set; } = string.Empty; 
    public string RecipientName { get; private set; } = string.Empty; 
    public string PhoneNumber { get; private set; } = string.Empty;

    public string Country { get; private set; } = string.Empty;
    public string? StateOrProvince { get; private set; }
    public string City { get; private set; } = string.Empty;
    public string AddressLine { get; private set; } = string.Empty;
    public string? OtherDetails { get; private set; }
    public string ZipCode { get; private set; } = string.Empty;

    public float AddressLatitude { get; set; }
    public float AddressLongitude { get; set; }

    public ShippingAddressDto(ShippingAddress address)
    {
        Id = address.Id;
        Alias = address.Alias;
        RecipientName = address.RecipientName;
        PhoneNumber = address.PhoneNumber.Value!;
        Country = address.Country;
        StateOrProvince = address.StateOrProvince;
        City = address.City;
        AddressLine = address.AddressLine;
        OtherDetails = address.OtherDetails;
        ZipCode = address.ZipCode;
        AddressLatitude = address.AddressLat;
        AddressLongitude = address.AddressLng;
    }
}