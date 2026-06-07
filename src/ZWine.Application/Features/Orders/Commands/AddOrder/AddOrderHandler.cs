using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Orders;
using ZWine.Application.Features.Orders.Services;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Orders;

namespace ZWine.Application.Features.Orders.Commands.AddOrder;

public class AddOrderHandler : IRequestHandler<AddOrderCommand, Result<OrderDto>>
{
    private readonly IDataContext _db;
    private readonly IShippingService _shipping;
    public AddOrderHandler(IDataContext db, IShippingService shipping)
    {
        _db = db;
        _shipping = shipping;
    }

    public async Task<Result<OrderDto>> Handle(AddOrderCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if (user is null) return Result<OrderDto>.Failure(Errors.NotFound("User not found"));

        // Validate Address
        var address = await _db.ShippingAddresses
            .FirstOrDefaultAsync(s => s.Id == request.ShippingAddressId && s.UserId == request.UserId, ct);
            
        if (address is null) return Result<OrderDto>.Failure(Errors.NotFound("Shipping address not found"));
        
        // Calculating shipping cost
        var shippingCostsRes = await _shipping.GetShippingCostsAsync(address.AddressLat, address.AddressLng);
        if(shippingCostsRes.IsFailure) return Result<OrderDto>.Failure(shippingCostsRes.Error!);

        // Create the order entity
        var orderRes = Order.Create(request.UserId, address, shippingCostsRes.Value);
        if (orderRes.IsFailure) return Result<OrderDto>.Failure(orderRes.Error!);
        var order = orderRes.Value!;

        var cart = await _db.Carts
            .Include(c => c.CartItems)
                .ThenInclude(i => i.Wine)
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, ct);

        if (cart is null || !cart.CartItems.Any()) 
            return Result<OrderDto>.Failure(Errors.Invalid("No items in cart to place an order"));

        // Add cart items as order items
        foreach (var ci in cart.CartItems)
        {
            var addItemRes = order.AddItem(ci.WineId, ci.Wine.Name, ci.Quantity, ci.Wine.Price);
            
            if (addItemRes.IsFailure) 
                return Result<OrderDto>.Failure(addItemRes.Error!);
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        return Result<OrderDto>.Success(new OrderDto(order), SuccessResult.Created());
    }
}