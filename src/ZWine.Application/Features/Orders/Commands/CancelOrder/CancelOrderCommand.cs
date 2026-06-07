
using MediatR;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.CancelOrder;
public record CancelOrderCommand(
    int UserId,
    int OrderId
) : IRequest<Result>;