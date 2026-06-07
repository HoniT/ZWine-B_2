
using MediatR;
using ZWine.Application.Features.Orders.Services;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.CalculateShipping;

public class CalculateShippingHandler : IRequestHandler<CalculateShippingCommand, Result<decimal>>
{
    private readonly IShippingService _shipping;
    public CalculateShippingHandler(IShippingService shipping) => _shipping = shipping;

    public async Task<Result<decimal>> Handle(CalculateShippingCommand request, CancellationToken ct)
    {
        return await _shipping.GetShippingCostsAsync(request.ShippingInfo.AddressLat, request.ShippingInfo.AddressLng);
    }
}