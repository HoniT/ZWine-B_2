
using MediatR;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.UpdateShippingAddress;
public record UpdateShippingAddressCommand(
    int UserId,
    int ShippingAddressId,
    UpdateShippingAddressRequest UpdateShippingAddressInfo
) : IRequest<Result>;