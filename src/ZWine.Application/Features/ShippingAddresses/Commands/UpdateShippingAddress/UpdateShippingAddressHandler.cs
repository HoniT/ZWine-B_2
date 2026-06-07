
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Maps;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Orders;

namespace ZWine.Application.Features.ShippingAddresses.Commands.UpdateShippingAddress;

public class UpdateShippingAddressHandler : IRequestHandler<UpdateShippingAddressCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IMapsService _maps;
    public UpdateShippingAddressHandler(IDataContext db, IMapsService maps)
    {
        _db = db;
        _maps = maps;
    }

    public async Task<Result> Handle(UpdateShippingAddressCommand request, CancellationToken ct)
    {
        var address = await _db.ShippingAddresses.FirstOrDefaultAsync(s => s.Id == request.ShippingAddressId && s.UserId == request.UserId, ct);
        if(address is null) return Result.Failure(Errors.NotFound("Shipping address not found"));

        var updateInfo = request.UpdateShippingAddressInfo; 

        var addressValidationRes = await _maps.ValidateAddressAsync(new OrderAddress(updateInfo.Alias ?? address.Alias, 
            updateInfo.RecipientName ?? address.RecipientName, updateInfo.PhoneNumber ?? address.PhoneNumber.Value,
            updateInfo.Country ?? address.Country, updateInfo.StateOrProvince, updateInfo.City ?? address.City, 
            updateInfo.AddressLine ?? address.AddressLine, updateInfo.OtherDetails, updateInfo.ZipCode ?? address.ZipCode));
        if(addressValidationRes.IsFailure) return Result.Failure(addressValidationRes.Error!);

        var addressRes = address.Edit(
            updateInfo.Alias,
            updateInfo.RecipientName,
            updateInfo.PhoneNumber,
            updateInfo.Country,
            updateInfo.StateOrProvince,
            updateInfo.City,
            updateInfo.AddressLine,
            updateInfo.OtherDetails,
            updateInfo.ZipCode,
            addressValidationRes.Value.Lat,
            addressValidationRes.Value.Lng);
        if(addressRes.IsFailure) return Result.Failure(addressRes.Error!);

        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}