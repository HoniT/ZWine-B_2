
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.ShippingAddresses;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.GetShippingAddresses;

public class GetShippingAddressHandler : IRequestHandler<GetShippingAddressesCommand, Result<IQueryable<ShippingAddressDto>>>
{
    private readonly IDataContext _db;
    public GetShippingAddressHandler(IDataContext db)
    {
        _db = db;
    }

    public async Task<Result<IQueryable<ShippingAddressDto>>> Handle(GetShippingAddressesCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if(user is null) return Result<IQueryable<ShippingAddressDto>>.Failure(Errors.NotFound("User not found"));
    
        var addresses =  _db.ShippingAddresses
            .Where(s => s.UserId == request.UserId)
            .AsNoTracking();
            
        return Result<IQueryable<ShippingAddressDto>>.Success(
            addresses.Select(s => new ShippingAddressDto(s))
        );
    }
}