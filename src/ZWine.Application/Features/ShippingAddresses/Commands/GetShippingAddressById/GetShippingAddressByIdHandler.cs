
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.GetShippingAddressById;

public class GetShippingAddressByIdHandler : IRequestHandler<GetShippingAddressByIdCommand, Result<ShippingAddressDto>>
{
    private readonly IDataContext _db;
    public GetShippingAddressByIdHandler(IDataContext db)
    {
        _db = db;
    }

    public async Task<Result<ShippingAddressDto>> Handle(GetShippingAddressByIdCommand request, CancellationToken ct)
    {
        var address = await _db.ShippingAddresses
            .FirstOrDefaultAsync(s => s.Id == request.ShippingAddressId && s.UserId == request.UserId, ct);
        if(address is null) return Result<ShippingAddressDto>.Failure(Errors.NotFound("Shipping address not found for user"));

        return Result<ShippingAddressDto>.Success(new ShippingAddressDto(address));
    }
}