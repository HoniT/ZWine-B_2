
using ZWine.Domain.Enums.Orders;

namespace ZWine.Application.Contracts.Orders;
public sealed class GetAllOrdersQuery
{
    public List<OrderStatus>? OrderStatuses { get; set; } = null;
    public string SortBy { get; set; } = "date_asc";
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}