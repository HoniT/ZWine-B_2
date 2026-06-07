using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Storage;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Features.Wines.Commands.UpdateWine;

public class UpdateWineHandler : IRequestHandler<UpdateWineCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IStaticUploadService _storage;
    public UpdateWineHandler(IDataContext db, IStaticUploadService storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<Result> Handle(UpdateWineCommand request, CancellationToken ct)
    {
        var info = request.UpdateWineInfo;

        var wine = await _db.Wines
            .Include(w => w.GrapeVarieties)
            .FirstOrDefaultAsync(w => w.Id == request.Id, ct);

        if (wine is null)
            return Result.Failure(Errors.NotFound($"Wine not found"));

        if (!string.IsNullOrWhiteSpace(info.Name) && info.Name != wine.Name)
        {
            var nameExists = await _db.Wines
                .AnyAsync(w => w.Name.ToLower() == info.Name.ToLower() && w.Id != wine.Id, ct);
            if (nameExists)
                return Result.Failure(Errors.Conflict($"Wine name '{info.Name}' is already in use."));
        }

        if (info.RegionId.HasValue)
        {
            var regionExists = await _db.Regions.AnyAsync(r => r.Id == info.RegionId, ct);
            if (!regionExists)
                return Result.Failure(Errors.NotFound($"Region with ID {info.RegionId} not found"));
        }

        List<Grape>? existingGrapes = null;
        if (info.GrapeIds is not null && info.GrapeIds.Any())
        {
            existingGrapes = await _db.Grapes
                .Where(g => info.GrapeIds.Contains(g.Id))
                .ToListAsync(ct);

            if (existingGrapes.Count != info.GrapeIds.Count)
                return Result.Failure(Errors.NotFound("One or more grape varieties not found"));
        }

        string? newImageName = null;
        string? oldImageName = wine.ImageUrl;

        if (info.ImageUrl is not null)
        {
            var uploadResult = await _storage.UploadStaticImageAsync(info.ImageUrl);
            if (uploadResult.IsFailure)
                return Result.Failure(uploadResult.Error!);

            newImageName = uploadResult.Value;
        }

        var finalImageName = newImageName ?? oldImageName;

        var wineResult = wine.Edit(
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
            finalImageName);

        if (wineResult.IsFailure)
        {
            if (newImageName != null) _storage.DeleteStaticImage(newImageName);
            return Result.Failure(wineResult.Error!);
        }

        try
        {
            await _db.SaveChangesAsync(ct);

            if (newImageName != null && !string.IsNullOrEmpty(oldImageName))
            {
                _storage.DeleteStaticImage(oldImageName);
            }
        }
        catch (Exception)
        {
            if (newImageName != null) _storage.DeleteStaticImage(newImageName);
            throw;
        }

        return Result.Success();
    }
}