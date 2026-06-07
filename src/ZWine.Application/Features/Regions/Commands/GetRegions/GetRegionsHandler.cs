
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Regions;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Regions.Commands.GetRegions;

public class GetRegionsHandler : IRequestHandler<GetRegionsCommand, Result<IReadOnlyList<RegionDto>>>
{
    private readonly IDataContext _db;
    public GetRegionsHandler(IDataContext db) => _db = db;

    public async Task<Result<IReadOnlyList<RegionDto>>> Handle(GetRegionsCommand request, CancellationToken ct)
    {
        var regions = await _db.Regions
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new RegionDto(r))
            .ToListAsync(ct);

        return Result<IReadOnlyList<RegionDto>>.Success(regions);
    }
}