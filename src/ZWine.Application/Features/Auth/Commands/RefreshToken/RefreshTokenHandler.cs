
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Auth;
using ZWine.Application.Features.Auth.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Security;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, Result<TokenInfo>>
{
    private readonly IDataContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly IAuthEmailService _email;
    public RefreshTokenHandler(IDataContext db, 
        IJwtTokenService jwt, 
        IAuthEmailService email)
    {
        _db = db;
        _jwt = jwt;
        _email = email;
    }

    public async Task<Result<TokenInfo>> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        // This ensures we find the real owner of the refresh credential
        var user = await _db.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == request.Tokens.RefreshToken), ct);

        if (user is null)
            return Result<TokenInfo>.Failure(Errors.Invalid("Invalid refresh token"));

        var existingToken = user.RefreshTokens.First(t => t.Token == request.Tokens.RefreshToken);

        // SECURITY: Reuse Detection
        if (existingToken.IsRevoked)
        {
            user.RevokeAllRefreshTokens();
            await _db.SaveChangesAsync(ct);

            await _email.SendSafetyWarningAsync(user, "We detected a reuse of an old login token. " +
                "This might indicate your session was compromised. We have logged you out of all devices.");

            return Result<TokenInfo>.Failure(Errors.Invalid("Security alert: Token reuse detected"));
        }

        if (existingToken.IsExpired)
            return Result<TokenInfo>.Failure(Errors.Invalid("Refresh token has expired"));

        user.RevokeRefreshToken(existingToken.Token);

        var newAccessToken = _jwt.GenerateAccessToken(user);
        var newRefreshToken = _jwt.GenerateRefreshToken(user);
        if(newRefreshToken.IsFailure) return Result<TokenInfo>.Failure(newRefreshToken.Error!);
        user.AddRefreshToken(newRefreshToken.Value!);

        await _db.SaveChangesAsync(ct);

        return Result<TokenInfo>.Success(new TokenInfo(newAccessToken, newRefreshToken.Value!.Token));
    }
}