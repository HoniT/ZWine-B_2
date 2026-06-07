
using MediatR;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.GetShippingAddresses;
public record GetShippingAddressesCommand(
    int UserId
) : IRequest<Result<IQueryable<ShippingAddressDto>>>;