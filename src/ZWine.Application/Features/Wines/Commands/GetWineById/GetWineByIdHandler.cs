
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Wines;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.GetWineById;

public class GetWineByIdHandler : IRequestHandler<GetWineByIdCommand, Result<WineDto>>
{
    private readonly IDataContext _db;
    public GetWineByIdHandler(IDataContext db) => _db = db;

    public async Task<Result<WineDto>> Handle(GetWineByIdCommand request, CancellationToken ct)
    {
        var wine = await _db.Wines
            .Include(w => w.Region)
            .Include(w => w.GrapeVarieties)
            .FirstOrDefaultAsync(w => w.Id == request.Id, ct);
        if(wine is null) return Result<WineDto>.Failure(Errors.NotFound("Wine not found"));

        return Result<WineDto>.Success(new WineDto(wine));
    }
}