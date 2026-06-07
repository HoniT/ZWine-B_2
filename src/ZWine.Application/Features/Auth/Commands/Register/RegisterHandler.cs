using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Features.Auth.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.Entities.Carts;
using ZWine.Domain.Entities.Users;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Features.Auth.Commands.Register;

public sealed class RegisterHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IAuthEmailService _email;

    public RegisterHandler(IDataContext db, IAuthEmailService email)
    {
        _db = db;
        _email = email;
    }

    public async Task<Result> Handle(RegisterCommand request, CancellationToken ct)
    {
        // Domain Validation
        var emailResult = Email.Create(request.RegisterInfo.Email);
        if (!emailResult.IsSuccess)
            return Result.Failure(emailResult.Error!);
        var phoneResult = PhoneNumber.Create(request.RegisterInfo.PhoneNumber);
        if (!phoneResult.IsSuccess)
            return Result.Failure(phoneResult.Error!);

        // Check if user exists
        var existingUser = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == emailResult.Value, ct);

        if (existingUser is not null)
        {
            await _email.SendSafetyWarningAsync(existingUser, "Someone attempted to create a new account using this email address. " +
                "Since you already have an account, we blocked this attempt.");
            
            // We return Success to stop the flow here so hackers think they created an account.
            return Result.Success(SuccessResult.Created()); 
        }

        var userRes = User.Create(
            request.RegisterInfo.FirstName,
            request.RegisterInfo.LastName, 
            request.RegisterInfo.Email,
            request.RegisterInfo.PhoneNumber,
            request.RegisterInfo.MarketingConsent,
            request.RegisterInfo.DateOfBirth
        );
        
        if (!userRes.IsSuccess) return Result.Failure(userRes.Error!);
        var user = userRes.Value!;

        // Creating cart for user
        var cartResult = Cart.Create(user.Id);
        if(cartResult.IsFailure) return Result<Cart>.Failure(cartResult.Error!);
        await _db.Carts.AddAsync(cartResult.Value!, ct);
        user.SetCart(cartResult.Value!);

        user.SetPassword(BCrypt.Net.BCrypt.HashPassword(request.RegisterInfo.Password));

        var verification = EmailVerification.Create();
        user.SetEmailVerification(verification);

        await _db.Users.AddAsync(user, ct);
        await _db.SaveChangesAsync(ct);

        await _email.SendEmailVerificationAsync(user, verification.Code);

        return Result.Success(SuccessResult.Created());
    }
}