namespace ZWine.Domain.Enums.Orders;
public enum OrderStatus
{
    Pending,        // Created, waiting for payment
    Paid,           // Payment successful, ready to pack
    Processing,     // Being packed
    Shipped,        // Handed to the courier
    Delivered,      // Received by customer
    Cancelled,      // Cancelled by user or admin
    Refunded        // Payment returned
}