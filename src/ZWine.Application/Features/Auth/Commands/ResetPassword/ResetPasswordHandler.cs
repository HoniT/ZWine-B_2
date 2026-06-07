
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.ResetPassword;

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, Result>
{
    private readonly IDataContext _db;
    public ResetPasswordHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var user = await _db.Users
            .Include(u => u.PasswordResetTokens)
            .FirstOrDefaultAsync(u => u.PasswordResetTokens.Any(t => t.Token == request.ResetPasswordInfo.Token), ct);
        if (user is null)
            return Result.Failure(Errors.Invalid("Invalid or expired reset token"));
        
        var token = user.PasswordResetTokens.First(t => t.Token == request.ResetPasswordInfo.Token);
        if(!token.IsActive) return Result.Failure(Errors.Invalid("Invalid or expired reset token"));

        // Update Password
        user.SetPassword(BCrypt.Net.BCrypt.HashPassword(request.ResetPasswordInfo.NewPassword));
        user.RevokePasswordResetToken(token.Token);

        // Revoking all refresh tokens for security
        user.RevokeAllRefreshTokens();

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}