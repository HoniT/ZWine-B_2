using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Carts.Commands.RemoveCartItem;

public class RemoveCartItemHandler : IRequestHandler<RemoveCartItemCommand, Result>
{
    private readonly IDataContext _db;
    public RemoveCartItemHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(RemoveCartItemCommand request, CancellationToken ct)
    {
        var info = request.RemoveCartItemInfo;
        if (info.Quantity <= 0) return Result.Failure(Errors.Invalid("Quantity must be greater than zero"));

        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.UserId == request.UserId, ct);
        if (cart is null) return Result.Failure(Errors.NotFound("Cart not found for this user"));

        var existingItem = await _db.CartItems
            .FirstOrDefaultAsync(c => c.CartId == cart.Id && c.WineId == info.WineId, ct);
            
        if (existingItem is null) return Result.Failure(Errors.NotFound("Cart item not found"));

        // This bypasses any strict domain rules inside AddQuantity that prevent 0 stock.
        if (info.Quantity >= existingItem.Quantity)
        {
            _db.CartItems.Remove(existingItem);
        }
        else
        {
            // Only adjust the quantity if we are leaving at least 1 item behind
            existingItem.AddQuantity(-info.Quantity);
        }

        await _db.SaveChangesAsync(ct);
        
        return Result.Success();
    }
}