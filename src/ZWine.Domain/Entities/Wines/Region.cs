
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Results;

namespace ZWine.Domain.Entities.Wines;
public class Region : Entity<int>
{
    public string Name { get; private set; } = string.Empty;

    // Relation with wine (many to one)
    public List<Wine> Wines { get; private set; } = new();

    private Region() { }
    private Region(string name)
    {
        Name = name;
    }

    public static Result<Region> Create(string name)
    {
        var nameRange = (2, 30);
        var nameRangeCheck = Guard.AgainstStringRange(name, nameRange.Item1, nameRange.Item2,
            Errors.Invalid($"Region name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
        if(nameRangeCheck.IsFailure) return Result<Region>.Failure(nameRangeCheck.Error!);

        return Result<Region>.Success(new Region(name));
    }
}