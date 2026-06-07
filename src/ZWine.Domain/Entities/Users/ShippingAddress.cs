using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Results;
using ZWine.Domain.ValueObjects;

namespace ZWine.Domain.Entities.Users;

public sealed class ShippingAddress : Entity<int>
{
    public string Alias { get; private set; } = string.Empty; 
    public string RecipientName { get; private set; } = string.Empty; 
    public PhoneNumber PhoneNumber { get; private set; } = null!;

    public string Country { get; private set; } = string.Empty;
    public string? StateOrProvince { get; private set; }
    public string City { get; private set; } = string.Empty;
    public string AddressLine { get; private set; } = string.Empty;
    public string? OtherDetails { get; private set; }
    public string ZipCode { get; private set; } = string.Empty;

    public float AddressLat { get; private set; }
    public float AddressLng { get; private set; }
    
    public int UserId { get; private set; }
    public User User { get; private set; } = null!;

    private ShippingAddress() { }

    private ShippingAddress(
        int userId,
        string alias,
        string recipientName,
        PhoneNumber phoneNumber,
        string country,
        string? stateOrProvince,
        string city,
        string addressLine,
        string? details,
        string zipCode,
        float addressLat,
        float addressLng)
    {
        UserId = userId;
        Alias = alias;
        RecipientName = recipientName;
        PhoneNumber = phoneNumber;
        Country = country;
        StateOrProvince = stateOrProvince;
        City = city;
        AddressLine = addressLine;
        OtherDetails = details;
        ZipCode = zipCode;
        AddressLat = addressLat;
        AddressLng = addressLng;
    }

    public static Result<ShippingAddress> Create(
        int userId,
        string alias,
        string recipientName,
        string phoneNumber,
        string country,
        string? stateOrProvince,
        string city,
        string addressLine,
        string? details,
        string zipCode,
        float addressLat,
        float addressLng)
    {
        var aliasResult = Guard.AgainstNullOrEmpty(alias, Errors.Invalid("Alias is required"));
        if (aliasResult.IsFailure) return Result<ShippingAddress>.Failure(aliasResult.Error!);
        var aliasRangeResult = Guard.AgainstStringRange(alias, 2, 50, Errors.Invalid("Alias must be between 2 and 50 characters"));
        if (aliasRangeResult.IsFailure) return Result<ShippingAddress>.Failure(aliasRangeResult.Error!);

        var recipientResult = Guard.AgainstNullOrEmpty(recipientName, Errors.Invalid("Recipient name is required"));
        if (recipientResult.IsFailure) return Result<ShippingAddress>.Failure(recipientResult.Error!);
        var recipientRangeResult = Guard.AgainstStringRange(recipientName, 2, 100, Errors.Invalid("Recipient name must be between 2 and 100 characters"));
        if (recipientRangeResult.IsFailure) return Result<ShippingAddress>.Failure(recipientRangeResult.Error!);

        var phoneResult = PhoneNumber.Create(phoneNumber);
        if(phoneResult.IsFailure) return Result<ShippingAddress>.Failure(phoneResult.Error!);

        var countryResult = Guard.AgainstNullOrEmpty(country, Errors.Invalid("Country is required"));
        if (countryResult.IsFailure) return Result<ShippingAddress>.Failure(countryResult.Error!);
        var countryRangeResult = Guard.AgainstStringRange(country, 2, 2, Errors.Invalid("Country must be an ISO code"));
        if (countryRangeResult.IsFailure) return Result<ShippingAddress>.Failure(countryRangeResult.Error!);

        if (!string.IsNullOrWhiteSpace(stateOrProvince))
        {
            var stateRangeResult = Guard.AgainstStringRange(stateOrProvince, 2, 100, Errors.Invalid("State/Province must be between 2 and 100 characters"));
            if (stateRangeResult.IsFailure) return Result<ShippingAddress>.Failure(stateRangeResult.Error!);
        }

        var cityResult = Guard.AgainstNullOrEmpty(city, Errors.Invalid("City is required"));
        if (cityResult.IsFailure) return Result<ShippingAddress>.Failure(cityResult.Error!);
        var cityRangeResult = Guard.AgainstStringRange(city, 2, 100, Errors.Invalid("City must be between 2 and 100 characters"));
        if (cityRangeResult.IsFailure) return Result<ShippingAddress>.Failure(cityRangeResult.Error!);

        var addressLineResult = Guard.AgainstNullOrEmpty(addressLine, Errors.Invalid("Address line is required"));
        if (addressLineResult.IsFailure) return Result<ShippingAddress>.Failure(addressLineResult.Error!);
        var addressLineRangeResult = Guard.AgainstStringRange(addressLine, 2, 200, Errors.Invalid("Address line must be between 2 and 200 characters"));
        if (addressLineRangeResult.IsFailure) return Result<ShippingAddress>.Failure(addressLineRangeResult.Error!);

        var zipCodeResult = Guard.AgainstNullOrEmpty(zipCode, Errors.Invalid("Zip code is required"));
        if (zipCodeResult.IsFailure) return Result<ShippingAddress>.Failure(zipCodeResult.Error!);
        var zipCodeRangeResult = Guard.AgainstStringRange(zipCode, 3, 20, Errors.Invalid("Zip code must be between 3 and 20 characters"));
        if (zipCodeRangeResult.IsFailure) return Result<ShippingAddress>.Failure(zipCodeRangeResult.Error!);

        if (!string.IsNullOrWhiteSpace(details))
        {
            var detailsRangeResult = Guard.AgainstStringRange(details, 1, 500, Errors.Invalid("Address details must be between 1 and 500 characters"));
            if (detailsRangeResult.IsFailure) return Result<ShippingAddress>.Failure(detailsRangeResult.Error!);
        }

        if(Math.Abs(addressLat) > 90 || Math.Abs(addressLng) > 180) 
            return Result<ShippingAddress>.Failure(Errors.Invalid("Invalid address coordinates"));

        var address = new ShippingAddress(
            userId,
            alias.Trim(),
            recipientName.Trim(),
            phoneResult.Value!,
            country.Trim(),
            string.IsNullOrWhiteSpace(stateOrProvince) ? null : stateOrProvince.Trim(),
            city.Trim(),
            addressLine.Trim(),
            string.IsNullOrWhiteSpace(details) ? null : details.Trim(),
            zipCode.Trim(),
            addressLat,
            addressLng
        );

        return Result<ShippingAddress>.Success(address);
    }

    public Result Edit(
        string? alias = null,
        string? recipientName = null,
        string? phoneNumber = null,
        string? country = null,
        string? stateOrProvince = null,
        string? city = null,
        string? addressLine = null,
        string? details = null,
        string? zipCode = null,
        float? addressLat = null,
        float? addressLng = null)
    {
        PhoneNumber? validatedPhoneNumber = null;
        if (alias != null)
        {
            var result = Guard.AgainstNullOrEmpty(alias, Errors.Invalid("Alias is required"));
            if (result.IsFailure) return Result.Failure(result.Error!);
            var rangeResult = Guard.AgainstStringRange(alias, 2, 50, Errors.Invalid("Alias must be between 2 and 50 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (recipientName != null)
        {
            var result = Guard.AgainstNullOrEmpty(recipientName, Errors.Invalid("Recipient name is required"));
            if (result.IsFailure) return Result.Failure(result.Error!);
            var rangeResult = Guard.AgainstStringRange(recipientName, 2, 100, Errors.Invalid("Recipient name must be between 2 and 100 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (phoneNumber != null)
        {
            var phoneResult = PhoneNumber.Create(phoneNumber);
            if (phoneResult.IsFailure) return Result.Failure(phoneResult.Error!);
            validatedPhoneNumber = phoneResult.Value!;
        }

        if (country != null)
        {
            var result = Guard.AgainstNullOrEmpty(country, Errors.Invalid("Country is required"));
            if (result.IsFailure) return Result.Failure(result.Error!);
            var rangeResult = Guard.AgainstStringRange(country, 2, 2, Errors.Invalid("Country must be an ISO code"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (stateOrProvince != null && !string.IsNullOrWhiteSpace(stateOrProvince))
        {
            var rangeResult = Guard.AgainstStringRange(stateOrProvince, 2, 100, Errors.Invalid("State/Province must be between 2 and 100 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (city != null)
        {
            var result = Guard.AgainstNullOrEmpty(city, Errors.Invalid("City is required"));
            if (result.IsFailure) return Result.Failure(result.Error!);
            var rangeResult = Guard.AgainstStringRange(city, 2, 100, Errors.Invalid("City must be between 2 and 100 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (addressLine != null)
        {
            var result = Guard.AgainstNullOrEmpty(addressLine, Errors.Invalid("Address line is required"));
            if (result.IsFailure) return Result.Failure(result.Error!);
            var rangeResult = Guard.AgainstStringRange(addressLine, 2, 200, Errors.Invalid("Address line must be between 2 and 200 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (zipCode != null)
        {
            var result = Guard.AgainstNullOrEmpty(zipCode, Errors.Invalid("Zip code is required"));
            if (result.IsFailure) return Result.Failure(result.Error!);
            var rangeResult = Guard.AgainstStringRange(zipCode, 3, 20, Errors.Invalid("Zip code must be between 3 and 20 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (details != null && !string.IsNullOrWhiteSpace(details))
        {
            var rangeResult = Guard.AgainstStringRange(details, 1, 500, Errors.Invalid("Address details must be between 1 and 500 characters"));
            if (rangeResult.IsFailure) return Result.Failure(rangeResult.Error!);
        }

        if (addressLat.HasValue && Math.Abs(addressLat.Value) > 90)
        {
            return Result.Failure(Errors.Invalid("Invalid address latitude"));
        }

        if (addressLng.HasValue && Math.Abs(addressLng.Value) > 180)
        {
            return Result.Failure(Errors.Invalid("Invalid address longitude"));
        }

        // Update Phase

        if (alias != null) Alias = alias.Trim();
        if (recipientName != null) RecipientName = recipientName.Trim();
        if (phoneNumber != null) PhoneNumber = validatedPhoneNumber!;
        if (country != null) Country = country.Trim();
        
        if (stateOrProvince != null)
        {
            // Allows clearing an existing state/province
            StateOrProvince = string.IsNullOrWhiteSpace(stateOrProvince) ? null : stateOrProvince.Trim();
        }

        if (city != null) City = city.Trim();
        if (addressLine != null) AddressLine = addressLine.Trim();
        if (zipCode != null) ZipCode = zipCode.Trim();

        if (details != null)
        {
            // Allows clearing existing details
            OtherDetails = string.IsNullOrWhiteSpace(details) ? null : details.Trim();
        }

        if (addressLat.HasValue) AddressLat = addressLat.Value;
        if (addressLng.HasValue) AddressLng = addressLng.Value;

        return Result.Success();
    }
}