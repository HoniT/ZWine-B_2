namespace ZWine.Domain.Emails;

public record StuckOrderDto(
    int OrderId, 
    DateTime PaidDate, 
    string? CustomerEmail, 
    decimal TotalAmount
);

public record StuckOrdersSummaryEmailModel(
    int TotalStuckOrders,
    List<StuckOrderDto> OrdersRequiringAttention,
    string AdminDashboardUrl
);