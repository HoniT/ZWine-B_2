
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.Logout;

public class LogoutHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IDataContext _db;
    public LogoutHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(LogoutCommand request, CancellationToken ct)
    {
        var user = await _db.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == request.LogoutInfo.UserId, ct);
        if(user is null)
            return Result.Success();

        // Revoking session
        user.RevokeRefreshToken(request.LogoutInfo.RefreshToken);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}