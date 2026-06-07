using System.Text.Json.Serialization;
using ZWine.Domain.Enums.Orders;

namespace ZWine.Application.Contracts.Orders;
public sealed class SetOrderStatusRequest
{
    public int OrderId { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public OrderStatus Status { get; set; }
}