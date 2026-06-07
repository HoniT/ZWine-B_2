
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Regions.Commands.DeleteRegion;

public class DeleteRegionHandler : IRequestHandler<DeleteRegionCommand, Result>
{
    private readonly IDataContext _db;
    public DeleteRegionHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(DeleteRegionCommand request, CancellationToken ct)
    {
        var region = await _db.Regions
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        if(region is null) return Result.Failure(Errors.NotFound("Region not found"));

        var isInUse = await _db.Wines
            .AnyAsync(w => w.RegionId == request.Id, ct);
        if (isInUse)
            return Result.Failure(Errors.Conflict("Cannot delete this region because it is currently assigned to one or more wines. Remove it from the wines first"));

        _db.Regions.Remove(region);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}