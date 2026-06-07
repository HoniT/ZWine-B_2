
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Wines;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Storage;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Features.Wines.Commands.CreateWine;

public class CreateWineHandler : IRequestHandler<CreateWineCommand, Result<WineDto>>
{
    private readonly IDataContext _db;
    private readonly IStaticUploadService _storage;
    public CreateWineHandler(IDataContext db, IStaticUploadService storage) 
    {
        _db = db;
        _storage = storage;
    }

    public async Task<Result<WineDto>> Handle(CreateWineCommand request, CancellationToken ct)
    {
        var info = request.CreateWineInfo;
        var exists = await _db.Wines
            .AnyAsync(w => w.Name.ToLower() == info.Name.ToLower(), ct);
        if (exists) 
            return Result<WineDto>.Failure(Errors.Conflict($"Wine '{info.Name}' already exists"));

        var region = await _db.Regions.FirstOrDefaultAsync(r => r.Id == info.RegionId, ct);
        if (region is null)
            return Result<WineDto>.Failure(Errors.NotFound($"Region with ID {info.RegionId} not found"));

        var existingGrapes = new List<Grape>();
        if (info.GrapeIds is not null && info.GrapeIds.Any())
        {
            existingGrapes = await _db.Grapes
                .Where(g => info.GrapeIds.Contains(g.Id))
                .ToListAsync(ct);
                
            if (existingGrapes.Count != info.GrapeIds.Count)
            {
                return Result<WineDto>.Failure(Errors.NotFound("One or more grape varieties not found"));
            }
        }

        var uploadResult = await _storage.UploadStaticImageAsync(info.ImageUrl);
        if (uploadResult.IsFailure) 
            return Result<WineDto>.Failure(uploadResult.Error!);

        var wineResult = Wine.Create(
            info.Name,
            info.Description,
            info.Price,
            info.Color,
            info.SugarCategory,
            info.SpecialCategory,
            info.AlcoholPercentage,
            info.VolumeMilliliters,
            info.VintageYear,
            info.RegionId,
            existingGrapes,
            info.Stock,
            uploadResult.Value!);

        if (wineResult.IsFailure)
        {
            _storage.DeleteStaticImage(uploadResult.Value!);
            return Result<WineDto>.Failure(wineResult.Error!);
        }

        wineResult.Value!.SetRegion(region);

        try
        {
            await _db.Wines.AddAsync(wineResult.Value!, ct);
            await _db.SaveChangesAsync(ct);

            return Result<WineDto>.Success(new WineDto(wineResult.Value!), SuccessResult.Created());
        }
        catch
        {
            _storage.DeleteStaticImage(uploadResult.Value!);
            throw;
        }
    }
}