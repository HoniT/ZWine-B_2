
using MediatR;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using ZWine.Application.Contracts.Wines;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.GetWines;

public class GetWinesHandler : IRequestHandler<GetWinesCommand, Result<StaticPagedList<WineDto>>>
{
    private readonly IDataContext _db;
    public GetWinesHandler(IDataContext db) => _db = db;

    public async Task<Result<StaticPagedList<WineDto>>> Handle(GetWinesCommand request, CancellationToken ct)
    {
        if(request.WineQuery.PageNumber <= 0 || request.WineQuery.PageSize <= 0) return Result<StaticPagedList<WineDto>>.Failure(Errors.Invalid("Invalid pagination parameters"));

        var query = _db.Wines
            .Include(w => w.GrapeVarieties)
            .Include(w => w.Region)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.WineQuery.Search))
        {
            var term = request.WineQuery.Search.ToLower();
            query = query.Where(w => w.Name.ToLower().Contains(term));
        }

        if (request.WineQuery.Colors is { Count: > 0 })
            query = query.Where(w => request.WineQuery.Colors.Contains(w.Color));

        if (request.WineQuery.Sugars is { Count: > 0 })
            query = query.Where(w => request.WineQuery.Sugars.Contains(w.SugarCategory));

        if (request.WineQuery.RegionIds is { Count: > 0 })
            query = query.Where(w => request.WineQuery.RegionIds.Contains(w.RegionId));

        if (request.WineQuery.GrapeIds is { Count: > 0 })
            query = query.Where(w => w.GrapeVarieties.Any(wg => request.WineQuery.GrapeIds.Contains(wg.Id)));

        if (request.WineQuery.MinPrice.HasValue)
            query = query.Where(w => w.Price >= request.WineQuery.MinPrice.Value);

        if (request.WineQuery.MaxPrice.HasValue)
            query = query.Where(w => w.Price <= request.WineQuery.MaxPrice.Value);

        var sortKey = request.WineQuery.SortBy?.ToLower() ?? "name_asc";
        query = sortKey switch
        {
            "name_asc" => query.OrderBy(w => w.Name),
            "name_desc" => query.OrderByDescending(w => w.Name),
            "price_asc" => query.OrderBy(w => w.Price),
            "price_desc" => query.OrderByDescending(w => w.Price),
            "vintage_asc" => query.OrderBy(w => w.VintageYear),
            "vintage_desc" => query.OrderByDescending(w => w.VintageYear),
            "added_asc" => query.OrderBy(w => w.CreatedAt),
            "added_desc" => query.OrderByDescending(w => w.CreatedAt),
            _ => query.OrderBy(w => w.Name) 
        };

        var totalCount = await query.CountAsync(ct);

        var dbItems = await query
            .Skip((request.WineQuery.PageNumber - 1) * request.WineQuery.PageSize)
            .Take(request.WineQuery.PageSize)
            .ToListAsync(ct);

        var items = dbItems.Select(w => new WineDto(w)).ToList();

        return Result<StaticPagedList<WineDto>>.Success(new StaticPagedList<WineDto>(items, request.WineQuery.PageNumber, request.WineQuery.PageSize, totalCount));
    }
}