using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.SetOrderStatus;

public sealed class SetOrderStatusHandler : IRequestHandler<SetOrderStatusCommand, Result>
{
    private readonly IDataContext _db;
    public SetOrderStatusHandler(IDataContext db)
    {
        _db = db;
    }
    
    public async Task<Result> Handle(SetOrderStatusCommand request, CancellationToken ct)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == request.SetOrderStatusInfo.OrderId, ct);
        if(order is null) return Result.Failure(Errors.NotFound("Order not found"));

        order.SetStatus(request.SetOrderStatusInfo.Status);

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}