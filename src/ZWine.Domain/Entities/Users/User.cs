using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.Entities.Carts;
using ZWine.Domain.Enums.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Domain.Entities.Users;
public sealed class User : Entity<int>
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string? Password { get; private set; }
    public Email Email { get; private set; } = null!;
    public PhoneNumber PhoneNumber { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public DateOnly DateOfBirth { get; private set; }

    public bool MarketingConsent { get; private set; } = false;
    public DateTime? MarketingConsentUpdatedOn { get; private set; }

    public bool IsVerified { get; private set; } = false;
    public EmailVerification EmailVerification { get; private set; } = null!;

    // Relationship with refresh token (one to many)
    private readonly List<RefreshToken> _refreshTokens = new();
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    // Relationship with password reset token (one to many)
    private readonly List<PasswordResetToken> _passwordResetTokens = new();
    public IReadOnlyCollection<PasswordResetToken> PasswordResetTokens => _passwordResetTokens.AsReadOnly();

    public EmailCountInfo EmailCountInfo { get; private set; } = new();

    // Relationship with cart (one to one)
    public Cart Cart { get; private set; } = null!;

    // Relationship with shipping address (one to many)
    public List<ShippingAddress> ShippingAddresses { get; private set; } = new();

    public User() { }
    private User(string firstName, string lastName, Email email, 
        PhoneNumber phoneNumber, bool marketingConsent, DateOnly dateOfBirth)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        MarketingConsent = marketingConsent;
        MarketingConsentUpdatedOn = DateTime.UtcNow;
        DateOfBirth = dateOfBirth;
    }

    public static Result<User> Create(string firstName, string lastName, string email,
        string phoneNumber, bool marketingConsent, DateOnly dateOfBirth)
    {
        // Vallidation
        var nameRange = (2, 40);
        var firstNameResult = Guard.AgainstStringRange(firstName, nameRange.Item1, nameRange.Item2,
            Errors.Invalid($"First name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
        if (!firstNameResult.IsSuccess) return Result<User>.Failure(firstNameResult.Error!);

        var lastNameResult = Guard.AgainstStringRange(lastName, nameRange.Item1, nameRange.Item2,
            Errors.Invalid($"Last name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
        if (!lastNameResult.IsSuccess) return Result<User>.Failure(lastNameResult.Error!);

        var emailResult = Email.Create(email);
        if (!emailResult.IsSuccess) return Result<User>.Failure(emailResult.Error!);

        var phoneResult = PhoneNumber.Create(phoneNumber);
        if (!phoneResult.IsSuccess) return Result<User>.Failure(phoneResult.Error!);

        if(dateOfBirth.AddYears(18).ToDateTime(new TimeOnly(0, 0, 0)) > DateTime.UtcNow)
            return Result<User>.Failure(Errors.Invalid("User must be 18+ to register"));

        return Result<User>.Success(new User(firstName, lastName, emailResult.Value!, phoneResult.Value!, marketingConsent, dateOfBirth));
    }
    public void SetCart(Cart cart) => Cart = cart;

    public Result Edit(string? firstName, string? lastName,
        string? phoneNumber, bool? marketingConsent, DateOnly? dateOfBirth)
    {
        // Vallidation
        var nameRange = (2, 40);
        if(firstName is not null) {
            var firstNameResult = Guard.AgainstStringRange(firstName, nameRange.Item1, nameRange.Item2,
                Errors.Invalid($"First name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
            if (!firstNameResult.IsSuccess) return Result<User>.Failure(firstNameResult.Error!);
        }

        if(lastName is not null) {
            var lastNameResult = Guard.AgainstStringRange(lastName, nameRange.Item1, nameRange.Item2,
                Errors.Invalid($"Last name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
            if (!lastNameResult.IsSuccess) return Result<User>.Failure(lastNameResult.Error!);
        }

        Result<PhoneNumber> phoneResult = null!;
        if(phoneNumber is not null) {
            phoneResult = PhoneNumber.Create(phoneNumber);
            if (!phoneResult.IsSuccess) return Result<User>.Failure(phoneResult.Error!);
        }

        if(dateOfBirth.HasValue) {
            if(dateOfBirth.Value.AddYears(18).ToDateTime(new TimeOnly(0, 0, 0)) > DateTime.UtcNow)
                return Result<User>.Failure(Errors.Invalid("User must be 18+ to register"));
        }

        if(firstName is not null) FirstName = firstName; 
        if(lastName is not null) LastName = lastName; 
        if(phoneNumber is not null) PhoneNumber = phoneResult.Value!; 
        if(marketingConsent.HasValue) SetMarketingConsent(marketingConsent.Value);
        if(dateOfBirth.HasValue) DateOfBirth = dateOfBirth.Value; 

        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public void Verify() => IsVerified = true;

    public Result AddRefreshToken(RefreshToken token)
    {
        if(token is null) return Result.Failure(Errors.Invalid("Tried to add invalid refresh token"));
        _refreshTokens.Add(token);
        return Result.Success();
    }

    public void RevokeRefreshToken(string token)
    {
        var existingToken = _refreshTokens.FirstOrDefault(t => t.Token == token);
        if (existingToken is not null)
            existingToken.Revoke();
    }

    public void RevokeAllRefreshTokens()
    {
        foreach (var token in _refreshTokens)
            token.Revoke();
    }


    public Result AddPasswordResetToken(string token, int minutesToExpire)
    {
        var tokenResult = PasswordResetToken.Create(token, DateTime.UtcNow.AddMinutes(minutesToExpire), Id);
        if(tokenResult.IsFailure) return Result.Failure(tokenResult.Error!);
        
        _passwordResetTokens.Add(tokenResult.Value!);
        return Result.Success();
    }
    public Result AddPasswordResetToken(PasswordResetToken token)
    {
        if(token is null) return Result.Failure(Errors.Invalid("Tried to add invalid password reset token"));
        _passwordResetTokens.Add(token);
        return Result.Success();
    }

    public void RevokePasswordResetToken(string token)
    {
        var existingToken = _passwordResetTokens.FirstOrDefault(t => t.Token == token);
        if (existingToken is not null)
            existingToken.Revoke();
    }

    public void RevokeAllPasswordResetTokens()
    {
        foreach (var token in _passwordResetTokens)
            token.Revoke();
    }


    public void SetPassword(string password) => Password = password;
    public void SetEmailVerification(EmailVerification verification)
        => EmailVerification = verification;
    public void SetMarketingConsent(bool marketingConsent)
    {
        if (MarketingConsent != marketingConsent)
        {
            MarketingConsent = marketingConsent;
            MarketingConsentUpdatedOn = DateTime.UtcNow;
        }
    }
}