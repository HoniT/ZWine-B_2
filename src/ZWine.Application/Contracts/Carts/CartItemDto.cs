
using ZWine.Application.Contracts.Wines;

namespace ZWine.Application.Contracts.Carts;
public sealed class CartItemDto
{
    public WineCartDto Wine { get; set; } = null!;
    public int Quantity { get; set; }

    public CartItemDto() { }
}