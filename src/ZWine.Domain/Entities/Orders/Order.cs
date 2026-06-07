using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Users;
using ZWine.Domain.Enums.Orders;

namespace ZWine.Domain.Entities.Orders;

public sealed class Order : Entity<int>
{
    public int UserId { get; private set; }
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    // The immutable snapshot of the address at the time the order was placed
    public OrderAddress ShippingAddress { get; private set; } = null!;

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public decimal TotalAmount => _items.Sum(item => item.TotalPrice);
    public decimal ShippingAmount { get; private set; }

    private Order() { }

    private Order(int userId, OrderAddress shippingAddress, decimal shippingCost)
    {
        UserId = userId;
        ShippingAddress = shippingAddress;
        ShippingAmount = shippingCost;
    }

    public static Result<Order> Create(int userId, ShippingAddress address, decimal shippingCost)
    {
        if (userId <= 0) 
            return Result<Order>.Failure(Errors.Invalid("Valid User ID is required"));
            
        if (address is null) 
            return Result<Order>.Failure(Errors.Invalid("Shipping address is required to create an order"));

        // Generate the permanent snapshot from the user's current mutable address
        var addressSnapshot = OrderAddress.FromShippingAddress(address);

        return Result<Order>.Success(new Order(userId, addressSnapshot, shippingCost));
    }

    // The Aggregate Root controls adding items to enforce business rules
    public Result AddItem(int wineId, string wineName, int quantity, decimal unitPrice)
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure(Errors.Invalid("Cannot add items to an order that is not pending"));

        var orderItemResult = OrderItem.Create(wineId, wineName, quantity, unitPrice);
        if (orderItemResult.IsFailure)
            return Result.Failure(orderItemResult.Error!);

        _items.Add(orderItemResult.Value!);
        
        return Result.Success();
    }

    public Result ConfirmPayment()
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure(Errors.Invalid("Only pending orders can be paid"));
        Status = OrderStatus.Paid;
        return Result.Success();
    }

    public Result Cancel()
    {
        if (Status == OrderStatus.Shipped || Status == OrderStatus.Delivered)
            return Result.Failure(Errors.Invalid("Cannot cancel an order that has already shipped"));
        Status = OrderStatus.Cancelled;
        return Result.Success();
    }

    public void SetStatus(OrderStatus s) => Status = s;
}