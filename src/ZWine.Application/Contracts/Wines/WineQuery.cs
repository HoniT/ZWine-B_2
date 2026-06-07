using ZWine.Domain.Enums.Wine;

namespace ZWine.Application.Contracts.Wines;
public sealed class WineQuery{
    public string? Search { get; set; } = null;
    public List<WineColor>? Colors { get; set; } = null;
    public List<WineSugarCategory>? Sugars { get; set; } = null;
    public List<int>? RegionIds { get; set; } = null;
    public List<int>? GrapeIds { get; set; } = null;
    public decimal? MinPrice { get; set; } = null;
    public decimal? MaxPrice { get; set; } = null;
    public string SortBy { get; set; } = "name_asc";
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}