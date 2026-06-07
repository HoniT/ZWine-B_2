using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ZWine.Application.Features.Auth.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Security;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Features.Auth.Commands.ForgetPassword;

public class ForgetPasswordHandler : IRequestHandler<ForgetPasswordCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IAuthEmailService _email;
    private readonly IJwtTokenService _jwt;
    private readonly IConfiguration _config;
    public ForgetPasswordHandler(IDataContext db, 
        IAuthEmailService email,
        IJwtTokenService jwt,
        IConfiguration config
    ) {
        _db = db;
        _email = email;
        _jwt = jwt;
        _config = config;
    }

    public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken ct)
    {
        // Domain verification of email
        var email = Email.Create(request.ForgetPasswordInfo.Email);
        if(email.IsFailure) return Result.Failure(email.Error!);

        var user = await _db.Users
            .Include(u => u.PasswordResetTokens)
            .FirstOrDefaultAsync(u => u.Email == email.Value, ct);
        // Just returning success to prevent user enumeration
        if (user is null) return Result.Success();

        user.RevokeAllPasswordResetTokens(); // Cleaning old tokens

        // Adding new token
        var resetToken = PasswordResetToken.Create(
            _jwt.GeneratePasswordResetToken(),
            DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:ExpiryMinutes"]!)),
            user.Id
        );
        user.AddPasswordResetToken(resetToken.Value!);

        await _db.SaveChangesAsync(ct);

        // Send email
        var emailRes = await _email.SendPasswordResetEmailAsync(user, resetToken.Value!.Token);
        if(emailRes.IsFailure)
        {
            user.RevokeAllPasswordResetTokens();
            await _db.SaveChangesAsync(ct);
            return Result.Failure(emailRes.Error!);
        }

        return Result.Success();
    }
}