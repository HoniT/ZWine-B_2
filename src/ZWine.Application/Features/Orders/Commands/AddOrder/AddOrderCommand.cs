
using MediatR;
using ZWine.Application.Contracts.Orders;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.AddOrder;
public record AddOrderCommand(
    int UserId,
    int ShippingAddressId
) : IRequest<Result<OrderDto>>;