
using MediatR;
using ZWine.Application.Contracts.Orders;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.CalculateShipping;
public record CalculateShippingCommand (
    CalculateShippingRequest ShippingInfo
) : IRequest<Result<decimal>>;