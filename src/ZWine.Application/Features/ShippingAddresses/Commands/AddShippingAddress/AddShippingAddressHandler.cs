
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Application.Interfaces.Maps;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Orders;
using ZWine.Domain.Entities.Users;

namespace ZWine.Application.Features.ShippingAddresses.Commands.AddShippingAddress;

public class AddShippingAddressHandler : IRequestHandler<AddShippingAddressCommand, Result<ShippingAddressDto>>
{
    private readonly IDataContext _db;
    private readonly IMapsService _maps;
    public AddShippingAddressHandler(IDataContext db, IMapsService maps)
    {
        _db = db;
        _maps = maps;
    }

    public async Task<Result<ShippingAddressDto>> Handle(AddShippingAddressCommand request, CancellationToken ct)
    {
        var user = await _db.Users
            .Include(x => x.ShippingAddresses)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if(user is null) return Result<ShippingAddressDto>.Failure(Errors.NotFound("User not found"));

        var addressInfo = request.AddShippingAddressInfo;

        var addressValidationRes = await _maps.ValidateAddressAsync(new OrderAddress(addressInfo.Alias, addressInfo.RecipientName, addressInfo.PhoneNumber,
            addressInfo.Country, addressInfo.StateOrProvince, addressInfo.City, addressInfo.AddressLine, addressInfo.OtherDetails, addressInfo.ZipCode));
        if(addressValidationRes.IsFailure) return Result<ShippingAddressDto>.Failure(addressValidationRes.Error!);

        // Validating info
        var shippingAddressesRes = ShippingAddress.Create(
            request.UserId,
            addressInfo.Alias,
            addressInfo.RecipientName,
            addressInfo.PhoneNumber,
            addressInfo.Country,
            addressInfo.StateOrProvince,
            addressInfo.City,
            addressInfo.AddressLine,
            addressInfo.OtherDetails,
            addressInfo.ZipCode,
            addressValidationRes.Value.Lat,
            addressValidationRes.Value.Lng
        );
        if(shippingAddressesRes.IsFailure) return Result<ShippingAddressDto>.Failure(shippingAddressesRes.Error!);

        // Checking if address already exists
        var existingAddress = await _db.ShippingAddresses
            .FirstOrDefaultAsync(s => s.UserId == request.UserId && s.Alias == addressInfo.Alias);
        if(existingAddress is not null) return Result<ShippingAddressDto>.Failure(Errors.AlreadyExists());

        _db.ShippingAddresses.Add(shippingAddressesRes.Value!);
        await _db.SaveChangesAsync(ct);

        return Result<ShippingAddressDto>.Success(new ShippingAddressDto(shippingAddressesRes.Value!), SuccessResult.Created());
    }
}