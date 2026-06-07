
using ZWine.Application.Contracts.Regions;

namespace ZWine.Application.Contracts.Wines;
public class WineCartDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public RegionDto Region { get; set; } = null!;
    public int VintageYear { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    public WineCartDto() { }
}