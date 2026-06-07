
namespace ZWine.Application.Contracts.Carts;
public sealed class CartItemRequest
{
    public int WineId { get; set; }
    public int Quantity { get; set; }
}