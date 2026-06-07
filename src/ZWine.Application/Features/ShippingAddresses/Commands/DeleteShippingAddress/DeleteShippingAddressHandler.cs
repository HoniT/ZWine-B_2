
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.ShippingAddresses.Commands.DeleteShippingAddress;

public class DeleteShippingAddressHandler : IRequestHandler<DeleteShippingAddressCommand, Result>
{
    private readonly IDataContext _db;
    public DeleteShippingAddressHandler(IDataContext db)
    {
        _db = db;
    }

    public async Task<Result> Handle(DeleteShippingAddressCommand request, CancellationToken ct)
    {
        var address = await _db.ShippingAddresses.FirstOrDefaultAsync(s => s.Id == request.ShippingAddressId && s.UserId == request.UserId, ct);
        if(address is null) return Result.Failure(Errors.NotFound("Shipping address not found for user"));

        _db.ShippingAddresses.Remove(address);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}