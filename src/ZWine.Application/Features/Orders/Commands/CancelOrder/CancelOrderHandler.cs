
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.CancelOrder;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, Result>
{
    private readonly IDataContext _db;
    public CancelOrderHandler(IDataContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if(user is null) return Result.Failure(Errors.NotFound("User not found"));

        var order = await _db.Orders.FirstOrDefaultAsync(o => o.UserId == request.UserId && o.Id == request.OrderId, ct);
        if(order is null) return Result.Failure(Errors.NotFound("Order not found for user"));

        var cancelRes = order.Cancel();
        if(cancelRes.IsFailure) return Result.Failure(cancelRes.Error!);

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}