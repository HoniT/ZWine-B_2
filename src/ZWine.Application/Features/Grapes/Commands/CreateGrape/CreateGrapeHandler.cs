
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Grapes;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Wines;

namespace ZWine.Application.Features.Grapes.Commands.CreateGrape;

public class CreateGrapeHandler : IRequestHandler<CreateGrapeCommand, Result<GrapeDto>>
{
    private readonly IDataContext _db;
    public CreateGrapeHandler(IDataContext db) => _db = db;
    
    public async Task<Result<GrapeDto>> Handle(CreateGrapeCommand request, CancellationToken ct)
    {
        var grapeResult = Grape.Create(request.CreateGrapeInfo.Name);
        if(grapeResult.IsFailure) return Result<GrapeDto>.Failure(grapeResult.Error!);
        var grape = grapeResult.Value!;

        var exists = await _db.Grapes
            .AnyAsync(g => g.Name.ToLower() == request.CreateGrapeInfo.Name.ToLower(), ct);
        if (exists) return Result<GrapeDto>.Failure(Errors.Conflict($"Grape variety '{request.CreateGrapeInfo.Name}' already exists"));

        await _db.Grapes.AddAsync(grape, ct);
        await _db.SaveChangesAsync(ct);

        return Result<GrapeDto>.Success(new GrapeDto(grape), SuccessResult.Created());
    }
}