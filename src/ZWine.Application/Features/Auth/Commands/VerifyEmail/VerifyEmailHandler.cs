using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Auth;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Security;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Features.Auth.Commands.VerifyEmail;
public sealed class VerifyEmailHandler : IRequestHandler<VerifyEmailCommand, Result<TokenInfo>>
{
    private readonly IDataContext _db;
    private readonly IJwtTokenService _jwt;
    public VerifyEmailHandler(
        IDataContext db,
        IJwtTokenService jwt
    )
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<Result<TokenInfo>> Handle(VerifyEmailCommand request, CancellationToken ct)
    {
        var emailObj = Email.Create(request.VerifyInfo.Email);
        if (!emailObj.IsSuccess)
            return Result<TokenInfo>.Failure(emailObj.Error!);

        var user = await _db.Users
            .Include(u => u.EmailVerification)
            .FirstOrDefaultAsync(u => u.Email == emailObj.Value, ct);
        if (user is null)
            return Result<TokenInfo>.Failure(Errors.Invalid("Invalid verification request"));

        if (user.EmailVerification is null)
            return Result<TokenInfo>.Failure(Errors.Invalid("No verification code found. Please request a new one."));

        if (user.IsVerified)
            return Result<TokenInfo>.Failure(Errors.Invalid("This account has already been verified"));

        if (user.EmailVerification.Attempts >= EmailVerification.MAX_ATTEMPTS)
            return Result<TokenInfo>.Failure(Errors.Invalid("Maximum attempts reached. Please request a new code."));

        // Verify Code
        if (user.EmailVerification.Code != request.VerifyInfo.Code)
        {
            // Increment attempts to prevent brute force
            user.EmailVerification.IncrementAttempts();
            await _db.SaveChangesAsync(ct); // Save the attempt count immediately
            return Result<TokenInfo>.Failure(Errors.Invalid("Invalid verification code"));
        }

        // Check Expiry
        if (user.EmailVerification.ExpiredAt < DateTime.UtcNow)
            return Result<TokenInfo>.Failure(Errors.Invalid("Code expired. Please request a new one."));

        user.EmailVerification.DeleteCode(); 
        
        user.Verify();

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken(user);
        if(refreshToken.IsFailure) return Result<TokenInfo>.Failure(refreshToken.Error!);
        user.AddRefreshToken(refreshToken.Value!);

        await _db.SaveChangesAsync(ct);

        return Result<TokenInfo>.Success(new TokenInfo(accessToken, refreshToken.Value!.Token));
    }
}