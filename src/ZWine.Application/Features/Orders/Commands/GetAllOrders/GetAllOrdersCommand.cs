
using MediatR;
using X.PagedList;
using ZWine.Application.Contracts.Orders;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.GetAllOrders;
public record GetAllOrdersCommand(
    GetAllOrdersQuery Query
) : IRequest<Result<StaticPagedList<OrderDto>>>;