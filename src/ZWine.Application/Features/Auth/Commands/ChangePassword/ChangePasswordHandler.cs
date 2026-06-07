
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.ChangePassword;

public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Result>
{
    private readonly IDataContext _db;
    public ChangePasswordHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == request.ChangePasswordInfo.UserId, ct);
        if(user is null) return Result.Failure(Errors.NotFound("An unexpected error occured. Please try again later"));

        if (!BCrypt.Net.BCrypt.Verify(request.ChangePasswordInfo.OldPassword, user.Password))
            return Result.Failure(Errors.InvalidCredentials());

        // Setting new password
        user.SetPassword(BCrypt.Net.BCrypt.HashPassword(request.ChangePasswordInfo.NewPassword));
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}