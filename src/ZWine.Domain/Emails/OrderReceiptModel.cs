

namespace ZWine.Domain.Emails;
public sealed record OrderReceiptModel(
    string CustomerName,
    string OrderNumber,
    decimal Subtotal,
    decimal ShippingCost,
    decimal TotalAmount,
    List<OrderItemModel> Items
);

public class OrderItemModel
{
    public int Quantity { get; private init; }
    public string ProductName { get; private init; } = string.Empty;
    public decimal Price { get; private init; }

    public OrderItemModel(int quantity, string name, decimal price)
    {
        Quantity = quantity;
        ProductName = name;
        Price = price;
    }
}