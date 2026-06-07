
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Grapes.Commands.DeleteGrape;

public class DeleteGrapeHandler : IRequestHandler<DeleteGrapeCommand, Result>
{
    private readonly IDataContext _db;
    public DeleteGrapeHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(DeleteGrapeCommand request, CancellationToken ct)
    {
        var grape = await _db.Grapes
            .FirstOrDefaultAsync(g => g.Id == request.Id);
        if(grape is null) return Result.Failure(Errors.NotFound("Grape not found"));

        var isInUse = await _db.Wines
            .AnyAsync(w => w.GrapeVarieties.Any(g => g.Id == request.Id), ct);
        if (isInUse)
            return Result.Failure(Errors.Conflict("Cannot delete this grape because it is currently assigned to one or more wines. Remove it from the wines first"));

        _db.Grapes.Remove(grape);
        await _db.SaveChangesAsync(ct);

        return Result.Success();
    }
}