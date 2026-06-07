using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Carts;

namespace ZWine.Application.Features.Carts.Commands.AddCartItem;

public class AddCartItemHandler : IRequestHandler<AddCartItemCommand, Result>
{
    private readonly IDataContext _db;
    
    public AddCartItemHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(AddCartItemCommand request, CancellationToken ct)
    {
        var info = request.CreateCartItemInfo;
        if (info.Quantity <= 0)
            return Result.Failure(Errors.Invalid("Quantity must be greater than zero"));

        var cart = await _db.Carts
            .FirstOrDefaultAsync(c => c.UserId == request.UserId, ct);
        if (cart is null)
            return Result.Failure(Errors.NotFound("Cart not found for this user"));

        var wine = await _db.Wines
            .FirstOrDefaultAsync(w => w.Id == info.WineId, ct);
        if (wine is null)
            return Result.Failure(Errors.NotFound("Wine not found"));

        var existingItem = await _db.CartItems
            .FirstOrDefaultAsync(c => c.CartId == cart.Id && c.WineId == info.WineId, ct);
        int newQuantity = existingItem is not null
            ? existingItem.Quantity + info.Quantity
            : info.Quantity;
        if (newQuantity > wine.Stock)
            return Result.Failure(Errors.Invalid("Cart item quantity is greater than product stock"));

        if (existingItem is not null)
        {
            existingItem.AddQuantity(info.Quantity);
        }
        else
        {
            var cartItemResult = CartItem.Create(cart.Id, info.WineId, info.Quantity);
            if (cartItemResult.IsFailure)
                return Result.Failure(cartItemResult.Error!);

            _db.CartItems.Add(cartItemResult.Value!);
        }

        await _db.SaveChangesAsync(ct);
        return Result.Success(SuccessResult.Ok());
    }
}