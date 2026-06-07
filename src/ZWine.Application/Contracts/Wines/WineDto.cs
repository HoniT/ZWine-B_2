
using ZWine.Application.Contracts.Grapes;
using ZWine.Application.Contracts.Regions;
using ZWine.Domain.Entities.Wines;
using ZWine.Domain.Enums.Wine;

namespace ZWine.Application.Contracts.Wines;
public class WineDto
{

    public int Id { get; private set; }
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

    public RegionDto Region { get; private set; }

    public List<GrapeDto> GrapeVarieties { get; private set; } = new();

    public int Stock { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;

    public WineDto(Wine wine)
    {
        Id = wine.Id;
        Name = wine.Name;
        Description = wine.Description;
        Price = wine.Price;
        Color = wine.Color;
        SugarCategory = wine.SugarCategory;
        SpecialCategory = wine.SpecialCategory;
        AlcoholPercentage = wine.AlcoholPercentage;
        VolumeMilliliters = wine.VolumeMilliliters;
        VintageYear = wine.VintageYear;
        Region = new RegionDto(wine.Region);
        GrapeVarieties = wine.GrapeVarieties.Select(g => new GrapeDto(g)).ToList();
        Stock = wine.Stock;
        ImageUrl = wine.ImageUrl;
    }
}