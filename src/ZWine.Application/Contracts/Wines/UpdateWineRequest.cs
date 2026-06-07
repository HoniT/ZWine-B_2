using Microsoft.AspNetCore.Http;
using ZWine.Domain.Enums.Wine;

namespace ZWine.Application.Contracts.Wines;
public class UpdateWineRequest
{
    public string? Name { get; set; } = string.Empty;
    public string? Description { get; set; } = null;

    public decimal? Price { get; set; }

    public WineColor? Color { get; set; }
    public WineSugarCategory? SugarCategory { get; set; }
    public SpecialWineCategory? SpecialCategory { get; set; } = null;

    public decimal? AlcoholPercentage { get; set; }
    public int? VolumeMilliliters { get; set; }
    public int? VintageYear { get; set; }
    public int? RegionId { get; set; }

    public List<int>? GrapeIds { get; set; } = new();

    public int? Stock { get; set; }

    public IFormFile? ImageUrl { get; set; } = null;
}