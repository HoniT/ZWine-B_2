
using MediatR;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.AddShippingAddress;
public record AddShippingAddressCommand(
    int UserId,
    AddShippingAddressRequest AddShippingAddressInfo
) : IRequest<Result<ShippingAddressDto>>;
