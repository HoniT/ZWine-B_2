
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Models;
using ZWine.Domain.Common.Results;

namespace ZWine.Domain.ValueObjects;
public sealed class Email : ValueObject
{
    public string Value { get; private set; } = string.Empty;

    private Email(string value) => Value = value;

    public static Result<Email> Create(string value)
    {
        // Vallidation
        var nullCheck = Guard.AgainstNullOrEmpty(value, Errors.Invalid("Email is required!"));
        if (!nullCheck.IsSuccess) return Result<Email>.Failure(nullCheck.Error!);

        var rangeCheck = Guard.AgainstStringRange(value, 1, 255, Errors.Invalid("Emails must not exceed 255 characters!"));
        if(!rangeCheck.IsSuccess) return Result<Email>.Failure(rangeCheck.Error!);

        var formatCheck =
            Guard.AgainstRegex(value, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", Errors.Invalid("Invalid email format!"));
        if (!formatCheck.IsSuccess) return Result<Email>.Failure(formatCheck.Error!);

        return Result<Email>.Success(new Email(value));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value.ToLowerInvariant();
    }
}