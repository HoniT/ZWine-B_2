
using MediatR;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.GetShippingAddressById;
public record GetShippingAddressByIdCommand(
    int UserId,
    int ShippingAddressId
) : IRequest<Result<ShippingAddressDto>>;