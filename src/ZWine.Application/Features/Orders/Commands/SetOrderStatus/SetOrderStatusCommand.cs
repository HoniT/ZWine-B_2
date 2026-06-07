using MediatR;
using ZWine.Application.Contracts.Orders;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.SetOrderStatus;
public sealed record SetOrderStatusCommand(
    SetOrderStatusRequest SetOrderStatusInfo
) : IRequest<Result>;