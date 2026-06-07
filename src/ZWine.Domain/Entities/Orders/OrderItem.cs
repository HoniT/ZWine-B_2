
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Results;

namespace ZWine.Domain.Entities.Orders;
public sealed class OrderItem : Entity<int>
{
    public int WineId { get; private set; }

    public string WineName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice => UnitPrice * Quantity;

    public OrderItem() { }
    internal OrderItem(int wineId, string wineName,
        int quantity, decimal unitPrice)
    {
        WineId = wineId;
        WineName = wineName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal static Result<OrderItem> Create(int wineId, string wineName,
        int quantity, decimal unitPrice)
    {
        if(unitPrice <= 0) return Result<OrderItem>.Failure(Errors.Invalid("Unit price must be positive"));
        if(quantity <= 0) return Result<OrderItem>.Failure(Errors.Invalid("Quantity must be positive"));
        if(string.IsNullOrWhiteSpace(wineName)) return Result<OrderItem>.Failure(Errors.Invalid("Wine name must be provided"));

        return Result<OrderItem>.Success(new OrderItem(wineId, wineName, quantity, unitPrice));
    }
}