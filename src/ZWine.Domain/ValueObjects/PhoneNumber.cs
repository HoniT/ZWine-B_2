using System.Text.RegularExpressions;
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Models;
using ZWine.Domain.Common.Results;

namespace ZWine.Domain.ValueObjects;

public class PhoneNumber : ValueObject
{
    public string Value { get; private set; } = string.Empty;

    public PhoneNumber() { }
    private PhoneNumber(string value) => Value = value;

    public static Result<PhoneNumber> Create(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return Result<PhoneNumber>.Failure(Errors.Invalid("Please enter a phone number"));

        phoneNumber = phoneNumber.Trim();
        Regex e164Regex = new Regex(@"^\+[1-9]\d{1,14}$", RegexOptions.Compiled);
    
        // Checking validity
        if (!e164Regex.IsMatch(phoneNumber))
        {
            return Result<PhoneNumber>.Failure(
                Errors.Invalid("Invalid format. Required: +[CountryCode][Number] (e.g., +995123456789)"));
        }
        var phoneNumberRangeRes = Guard.AgainstStringRange(phoneNumber, 8, 16, Errors.Invalid("Phone number must be between 8 and 16 characters"));
        if(phoneNumberRangeRes.IsFailure)
            return Result<PhoneNumber>.Failure(phoneNumberRangeRes.Error!);

        return Result<PhoneNumber>.Success(new PhoneNumber(phoneNumber));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}