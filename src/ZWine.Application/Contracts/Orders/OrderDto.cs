
using ZWine.Domain.Entities.Orders;
using ZWine.Domain.Enums.Orders;

namespace ZWine.Application.Contracts.Orders;
public class OrderDto
{
    public int Id { get; private init; }
    public DateTime OrderDate { get; private init; }
    public OrderStatus Status { get; private init; }
    
    public OrderAddress ShippingAddress { get; private init; } = null!;
    public List<OrderItem> Items { get; private init; } = null!;

    public decimal TotalAmount { get; private init; }
    public decimal ShippingCosts { get; private init; }

    public OrderDto(Order o)
    {
        Id = o.Id;
        OrderDate = o.OrderDate;
        Status = o.Status;
        ShippingAddress = o.ShippingAddress;
        Items = o.Items.ToList();
        ShippingCosts = o.ShippingAmount;
        TotalAmount = o.TotalAmount + ShippingCosts;
    }
}