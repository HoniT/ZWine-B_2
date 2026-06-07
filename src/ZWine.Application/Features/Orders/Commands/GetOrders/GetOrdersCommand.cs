
using MediatR;
using ZWine.Application.Contracts.Orders;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.GetOrders;
public record GetOrdersCommand(
    int UserId
) : IRequest<Result<IQueryable<OrderDto>>>;