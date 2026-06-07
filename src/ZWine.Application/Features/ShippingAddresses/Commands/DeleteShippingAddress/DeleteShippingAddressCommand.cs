
using MediatR;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.DeleteShippingAddress;
public record DeleteShippingAddressCommand(
    int UserId,
    int ShippingAddressId
) : IRequest<Result>;