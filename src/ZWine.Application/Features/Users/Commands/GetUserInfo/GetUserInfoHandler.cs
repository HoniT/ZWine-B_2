
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Users;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Users.Commands.GetUserInfo;

public class GetUserInfoHandler : IRequestHandler<GetUserInfoCommand, Result<GetUserInfoResponse>>
{
    private readonly IDataContext _db;
    public GetUserInfoHandler(IDataContext db) => _db = db;

    public async Task<Result<GetUserInfoResponse>> Handle(GetUserInfoCommand request, CancellationToken ct)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId);
        if(user is null) return Result<GetUserInfoResponse>.Failure(Errors.Invalid("User not found"));

        return Result<GetUserInfoResponse>.Success(new GetUserInfoResponse
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            DateOfBirth = user.DateOfBirth,
            MarketingConsent = user.MarketingConsent,
            Role = user.Role.ToString()
        });
    }   
}