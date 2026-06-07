
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Features.Auth.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.ValueObjects;

namespace ZWine.Application.Features.Auth.Commands.ResendVerify;

public class ResendVerifyHandler : IRequestHandler<ResendVerifyCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IAuthEmailService _email;
    public ResendVerifyHandler(IDataContext db, IAuthEmailService email)
    {
        _db = db;
        _email = email;
    }

    public async Task<Result> Handle(ResendVerifyCommand request, CancellationToken ct)
    {
        var emailObj = Email.Create(request.ResendVerifyInfo.Email);
        if (!emailObj.IsSuccess)
            return Result.Failure(emailObj.Error!);

        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == emailObj.Value, ct);
        if (user is null)
            return Result.Success();

        // Check if already verified
        if (user.IsVerified) 
            return Result.Success();

        var existingVerification = await _db.EmailVerifications
            .FirstOrDefaultAsync(e => e.UserId == user.Id, ct);

        if (existingVerification is not null) 
            _db.EmailVerifications.Remove(existingVerification);

        // Creating the verification entity
        var verification = EmailVerification.Create();
        verification.SetUserId(user.Id);

        await _db.EmailVerifications.AddAsync(verification, ct);
        await _db.SaveChangesAsync(ct); 

        await _email.SendEmailVerificationAsync(user, verification.Code);
        return Result.Success();
    }
}