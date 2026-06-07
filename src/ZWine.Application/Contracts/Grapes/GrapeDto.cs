
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Contracts.Grapes;
public sealed class GrapeDto
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public GrapeDto(Grape grape)
    {
        Id = grape.Id;
        Name = grape.Name;
    }
}