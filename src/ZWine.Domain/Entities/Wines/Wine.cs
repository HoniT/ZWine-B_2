using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Enums.Wine;

namespace ZWine.Domain.Entities.Wines;
public sealed class Wine : Entity<int>
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; } = null;

    public decimal Price { get; private set; }

    // Categories
    public WineColor Color { get; private set; }
    public WineSugarCategory SugarCategory { get; private set; }
    public SpecialWineCategory? SpecialCategory { get; private set; } = null;

    public decimal AlcoholPercentage { get; private set; }
    public int VolumeMilliliters { get; private set; }
    public int VintageYear { get; private set; }

    public int RegionId { get; private set; }
    public Region Region { get; private set; } = null!;

    private readonly List<Grape> _grapeVarieties = new();
    public IReadOnlyCollection<Grape> GrapeVarieties => _grapeVarieties.AsReadOnly();

    public int Stock { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    private Wine() { }
    private Wine(
        string name,
        string? description,
        decimal price,
        WineColor color,
        WineSugarCategory sugarCategory,
        SpecialWineCategory? specialWineCategory,
        decimal alcohol,
        int volume,
        int vintage,
        int regionId,
        List<Grape> grapes,
        int stock,
        string imageUrl
    )
    {
        Name = name;
        Description = description;
        Price = price;
        Color = color;
        SugarCategory = sugarCategory;
        SpecialCategory = specialWineCategory;
        AlcoholPercentage = alcohol;
        VolumeMilliliters = volume;
        VintageYear = vintage;
        RegionId = regionId;
        _grapeVarieties = new List<Grape>(grapes);
        Stock = stock;
        ImageUrl = imageUrl;
    }

    public static Result<Wine> Create(
        string name,
        string? description,
        decimal price,
        WineColor color,
        WineSugarCategory sugarCategory,
        SpecialWineCategory? specialWineCategory,
        decimal alcohol,
        int volume,
        int vintage,
        int regionId,
        List<Grape> grapes,
        int stock,
        string imageUrl
    )
    {
        var nameRange = (2, 100);
        var nameRangeCheck = Guard.AgainstStringRange(name, nameRange.Item1, nameRange.Item2,
            Errors.Invalid($"Wine name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
        if(nameRangeCheck.IsFailure) return Result<Wine>.Failure(nameRangeCheck.Error!);

        if(price <= 0) return Result<Wine>.Failure(Errors.Invalid("Price must be positive"));
        if(alcohol < 0) return Result<Wine>.Failure(Errors.Invalid("Alcohol contents must be non-negative"));
        if(volume <= 0) return Result<Wine>.Failure(Errors.Invalid("Volume must be positive"));
        if(stock < 0) return Result<Wine>.Failure(Errors.Invalid("Stock must be non-negative"));

        // Checking sugar content validity
        if(sugarCategory >= WineSugarCategory.ExtraBrut && sugarCategory < WineSugarCategory.Dry)
            if(specialWineCategory is null || specialWineCategory != SpecialWineCategory.Sparkling)
                return Result<Wine>.Failure(Errors.Invalid("Wine sugar contents can't be dryer than 'Dry' if it isn't sparkling"));
    
        if(grapes is null || grapes.Count <= 0) return Result<Wine>.Failure(Errors.Invalid("Wine must contain at least one grape variety"));
        if(grapes.Any(g => g is null))return Result<Wine>.Failure(Errors.Invalid("One or more grape variety not found"));

        if(vintage > DateTime.UtcNow.Year) return Result<Wine>.Failure(Errors.Invalid("Invalid vintage year"));


        return Result<Wine>.Success(new Wine(
            name,
            description,
            price,
            color,
            sugarCategory,
            specialWineCategory,
            alcohol,
            volume,
            vintage,
            regionId,
            grapes,
            stock,
            imageUrl
        ));
    }

    public Result Edit(
        string? name = null,
        string? description = null,
        decimal? price = null,
        WineColor? color = null,
        WineSugarCategory? sugarCategory = null,
        SpecialWineCategory? specialWineCategory = null,
        decimal? alcohol = null,
        int? volume = null,
        int? vintage = null,
        int? regionId = null,
        List<Grape>? grapes = null,
        int? stock = null,
        string? imageUrl = null
    )
    {
        if (name is not null)
        {
            var nameRange = (2, 100);
            var nameRangeCheck = Guard.AgainstStringRange(name, nameRange.Item1, nameRange.Item2,
                Errors.Invalid($"Wine name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
            if (nameRangeCheck.IsFailure) return Result.Failure(nameRangeCheck.Error!);
        }

        if (price.HasValue && price.Value <= 0) 
            return Result.Failure(Errors.Invalid("Price must be positive"));
        
        if (alcohol.HasValue && alcohol.Value < 0) 
            return Result.Failure(Errors.Invalid("Alcohol contents must be non-negative"));
        
        if (volume.HasValue && volume.Value <= 0) 
            return Result.Failure(Errors.Invalid("Volume must be positive"));
        
        if (stock.HasValue && stock.Value < 0) 
            return Result.Failure(Errors.Invalid("Stock must be non-negative"));

        if (vintage.HasValue && vintage.Value > DateTime.UtcNow.Year) 
            return Result.Failure(Errors.Invalid("Invalid vintage year"));

        // Checking sugar content validity
        if(sugarCategory >= WineSugarCategory.ExtraBrut && sugarCategory < WineSugarCategory.Dry)
            if(specialWineCategory is null || specialWineCategory != SpecialWineCategory.Sparkling)
                return Result<Wine>.Failure(Errors.Invalid("Wine sugar contents can't be dryer than 'Dry' if it isn't sparkling"));

        if (grapes is not null)
        {
            if (grapes.Count <= 0) return Result.Failure(Errors.Invalid("Wine must contain at least one grape variety"));
            if (grapes.Any(g => g is null)) return Result.Failure(Errors.Invalid("One or more grape variety not found"));
        }

        if (name is not null) Name = name;
        if (description is not null) Description = description;
        if (price.HasValue) Price = price.Value;
        if (color.HasValue) Color = color.Value;
        if (sugarCategory.HasValue) SugarCategory = sugarCategory.Value;
        if (alcohol.HasValue) AlcoholPercentage = alcohol.Value;
        if (volume.HasValue) VolumeMilliliters = volume.Value;
        if (vintage.HasValue) VintageYear = vintage.Value;
        if (regionId.HasValue) RegionId = regionId.Value;
        if (stock.HasValue) Stock = stock.Value;
        if (imageUrl is not null) ImageUrl = imageUrl;

        if (grapes is not null)
        {
            _grapeVarieties.Clear();
            _grapeVarieties.AddRange(grapes);
        }

        if (specialWineCategory.HasValue) SpecialCategory = specialWineCategory.Value;

        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public void SetRegion(Region region) => Region = region;
    public void UpdateStock(int quantity) => Stock += quantity;
}