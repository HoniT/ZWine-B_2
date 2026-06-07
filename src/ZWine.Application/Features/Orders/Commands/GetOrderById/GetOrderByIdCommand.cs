
using MediatR;
using ZWine.Application.Contracts.Orders;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.GetOrderById;
public record GetOrderByIdCommand(
    int UserId,
    int OrderId
) : IRequest<Result<OrderDto>>;