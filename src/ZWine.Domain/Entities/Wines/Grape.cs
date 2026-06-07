
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Guards;
using ZWine.Domain.Common.Results;

namespace ZWine.Domain.Entities.Wines;
public class Grape : Entity<int>
{
    public string Name { get; private set; } = string.Empty;

    // Relation with wine (many to many)
    public List<Wine> Wines { get; private set; } = new();

    private Grape() { }
    private Grape(string name)
    {
        Name = name;
    }

    public static Result<Grape> Create(string name)
    {
        var nameRange = (2, 40);
        var nameRangeCheck = Guard.AgainstStringRange(name, nameRange.Item1, nameRange.Item2,
            Errors.Invalid($"Grape name must be between {nameRange.Item1} and {nameRange.Item2} characters"));
        if(nameRangeCheck.IsFailure) return Result<Grape>.Failure(nameRangeCheck.Error!);

        return Result<Grape>.Success(new Grape(name));
    }
}