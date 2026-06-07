
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Users.Commands.UpdateUserInfo;

public class UpdateUserInfoHandler : IRequestHandler<UpdateUserInfoCommand, Result>
{
    private readonly IDataContext _db;
    public UpdateUserInfoHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(UpdateUserInfoCommand request, CancellationToken ct)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId);
        if(user is null) return Result.Failure(Errors.NotFound("User not found"));

        var updateInfo = request.UpdateUserInfo;
        var userResult = user.Edit(updateInfo.FirstName, updateInfo.LastName, updateInfo.PhoneNumber,
            updateInfo.MarketingConsent, updateInfo.DateOfBirth);
        if(userResult.IsFailure) return Result.Failure(userResult.Error!);

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}