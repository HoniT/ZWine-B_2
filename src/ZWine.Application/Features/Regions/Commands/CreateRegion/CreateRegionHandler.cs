
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Regions;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Features.Regions.Commands.CreateRegion;

public class CreateRegionHandler : IRequestHandler<CreateRegionCommand, Result<RegionDto>>
{
    private readonly IDataContext _db;
    public CreateRegionHandler(IDataContext db) => _db = db;
    
    public async Task<Result<RegionDto>> Handle(CreateRegionCommand request, CancellationToken ct)
    {
        var regionResult = Region.Create(request.CreateRegionInfo.Name);
        if(regionResult.IsFailure) return Result<RegionDto>.Failure(regionResult.Error!);
        var region = regionResult.Value!;

        var exists = await _db.Regions
            .AnyAsync(r => r.Name.ToLower() == request.CreateRegionInfo.Name.ToLower(), ct);
        if (exists) return Result<RegionDto>.Failure(Errors.Conflict($"Region '{request.CreateRegionInfo.Name}' already exists."));

        await _db.Regions.AddAsync(region, ct);
        await _db.SaveChangesAsync(ct);

        return Result<RegionDto>.Success(new RegionDto(region), SuccessResult.Created());
    }
}