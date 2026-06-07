
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Auth;
using ZWine.Application.Features.Auth.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Security;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, Result<TokenInfo>>
{
    private readonly IDataContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly IAuthEmailService _email;
    public LoginHandler(
        IDataContext db,
        IJwtTokenService jwt,
        IAuthEmailService email
    )
    {
        _db = db;
        _jwt = jwt;
        _email = email;
    }
    
    public async Task<Result<TokenInfo>> Handle(LoginCommand request, CancellationToken ct)
    {
        var emailObj = Email.Create(request.LoginInfo.Email);
        if(!emailObj.IsSuccess)
            return Result<TokenInfo>.Failure(emailObj.Error!);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == emailObj.Value, ct);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.LoginInfo.Password, user.Password))
            return Result<TokenInfo>.Failure(Errors.InvalidCredentials());

        // Verifying first
        if (!user.IsVerified)
        {
            var existingVerification = await _db.EmailVerifications
                .FirstOrDefaultAsync(e => e.UserId == user.Id, ct);
            if (existingVerification is not null) 
                _db.EmailVerifications.Remove(existingVerification);

            var newVerification = EmailVerification.Create();
            newVerification.SetUserId(user.Id);

            await _db.EmailVerifications.AddAsync(newVerification, ct);

            await _db.SaveChangesAsync(ct);

            await _email.SendEmailVerificationAsync(user, newVerification.Code);
            return Result<TokenInfo>.Failure(Errors.Invalid("User not verified. A new verification email has been sent"));
        }

        string accessToken = _jwt.GenerateAccessToken(user);
        // Adding refresh token
        var refreshToken = _jwt.GenerateRefreshToken(user);
        if(refreshToken.IsFailure) return Result<TokenInfo>.Failure(refreshToken.Error!);
        user.AddRefreshToken(refreshToken.Value!);

        await _db.SaveChangesAsync(ct);

        return Result<TokenInfo>.Success(new TokenInfo(accessToken, refreshToken.Value!.Token));
    }
}