
using MediatR;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Orders;

namespace ZWine.Application.Features.Orders.Commands.GetOrderById;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdCommand, Result<OrderDto>>
{
    private readonly IDataContext _db;
    public GetOrderByIdHandler(IDataContext db)
    {
        _db = db;
    }

    public async Task<Result<OrderDto>> Handle(GetOrderByIdCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if(user is null) return Result<OrderDto>.Failure(Errors.NotFound("User not found"));

        var order = await _db.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(o => o.UserId == request.UserId && o.Id == request.OrderId, ct);
        if(order is null) return Result<OrderDto>.Failure(Errors.NotFound("Order not found for user"));

        return Result<OrderDto>.Success(new OrderDto(order));
    }
}