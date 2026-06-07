
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Orders;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.GetOrders;

public class GetOrdersHandler : IRequestHandler<GetOrdersCommand, Result<IQueryable<OrderDto>>>
{
    private readonly IDataContext _db;
    public GetOrdersHandler(IDataContext db)
    {
        _db = db;
    }

    public async Task<Result<IQueryable<OrderDto>>> Handle(GetOrdersCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if(user is null) return Result<IQueryable<OrderDto>>.Failure(Errors.NotFound("User not found"));

        var orders = _db.Orders
            .Include(x => x.Items)
            .Where(o => o.UserId == request.UserId);
        return Result<IQueryable<OrderDto>>.Success(orders.Select(o => new OrderDto(o)));
    }
}