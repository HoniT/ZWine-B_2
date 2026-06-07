
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Contracts.Regions;
public sealed class RegionDto
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public RegionDto(Region region)
    {
        Id = region.Id;
        Name = region.Name;
    }
}