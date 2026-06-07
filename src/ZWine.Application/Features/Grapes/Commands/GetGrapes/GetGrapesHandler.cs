
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Grapes;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Grapes.Commands.GetGrapes;

public class GetGrapesHandler : IRequestHandler<GetGrapesCommand, Result<IReadOnlyList<GrapeDto>>>
{
    private readonly IDataContext _db;
    public GetGrapesHandler(IDataContext db) => _db = db;

    public async Task<Result<IReadOnlyList<GrapeDto>>> Handle(GetGrapesCommand request, CancellationToken ct)
    {
        var grapes = await _db.Grapes
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GrapeDto(g))
            .ToListAsync(ct);

        return Result<IReadOnlyList<GrapeDto>>.Success(grapes);
    }
}