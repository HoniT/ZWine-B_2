
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Domain.Entities.Carts;
public sealed class CartItem : Entity<int>
{
    // Relationship with cart (many to one)
    public int CartId { get; private set; }
    public Cart Cart { get; private set; } = null!;

    // Relationship with wine (many to one)
    public int WineId { get; private set; }
    public Wine Wine { get; private set; } = null!;

    public int Quantity { get; private set; }

    public CartItem() { }
    private CartItem(int cartId, int wineId, int quantity)
    {
        CartId = cartId;
        WineId = wineId;
        Quantity = quantity;
    }

    public static Result<CartItem> Create(int cartId, int wineId, int quantity)
    {
        if(quantity <= 0) return Result<CartItem>.Failure(Errors.Invalid("Cart item quantity must be positive"));

        return Result<CartItem>.Success(new CartItem(cartId, wineId, quantity));
    }

    public void AddQuantity(int quantity)
    {
        if(Quantity + quantity > 0) Quantity += quantity;
    }
}