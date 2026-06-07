using ZWine.Domain.Entities.Users;
using ZWine.Domain.ValueObjects;

namespace ZWine.Domain.Entities.Orders;

public sealed record OrderAddress
{
    public string Alias { get; private init; } = string.Empty;
    public string RecipientName { get; private init; } = string.Empty;
    public string PhoneNumber { get; private init; } = string.Empty;
    public string Country { get; private init; } = string.Empty;
    public string? StateOrProvince { get; private init; }
    public string City { get; private init; } = string.Empty;
    public string AddressLine { get; private init; } = string.Empty;
    public string? OtherDetails { get; private init; }
    public string ZipCode { get; private init; } = string.Empty;

    private OrderAddress() { }

    public OrderAddress(
        string alias,
        string recipientName,
        string phoneNumber,
        string country,
        string? stateOrProvince,
        string city,
        string addressLine,
        string? details,
        string zipCode)
    {
        Alias = alias;
        RecipientName = recipientName;
        PhoneNumber = phoneNumber;
        Country = country;
        StateOrProvince = stateOrProvince;
        City = city;
        AddressLine = addressLine;
        OtherDetails = details;
        ZipCode = zipCode;
    }

    public static OrderAddress FromShippingAddress(ShippingAddress address)
    {
        return new OrderAddress(
            address.Alias,
            address.RecipientName,
            address.PhoneNumber.Value,
            address.Country,
            address.StateOrProvince,
            address.City,
            address.AddressLine,
            address.OtherDetails,
            address.ZipCode
        );
    }
}