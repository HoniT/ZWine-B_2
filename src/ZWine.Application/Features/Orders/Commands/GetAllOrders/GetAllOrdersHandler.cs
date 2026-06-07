
using MediatR;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using ZWine.Application.Contracts.Orders;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Commands.GetAllOrders;

public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersCommand, Result<StaticPagedList<OrderDto>>>
{
    private readonly IDataContext _db;
    public GetAllOrdersHandler(IDataContext db) => _db = db;

    public async Task<Result<StaticPagedList<OrderDto>>> Handle(GetAllOrdersCommand request, CancellationToken ct)
    {
        if(request.Query.PageNumber <= 0 || request.Query.PageSize <= 0) return Result<StaticPagedList<OrderDto>>.Failure(Errors.Invalid("Invalid pagination parameters"));

        var query = _db.Orders
            .Include(x => x.Items)
            .Include(x => x.ShippingAddress)
            .AsNoTracking()
            .AsQueryable();

        if (request.Query.OrderStatuses is { Count: > 0 })
            query = query.Where(w => request.Query.OrderStatuses.Contains(w.Status));

        var sortKey = request.Query.SortBy?.ToLower() ?? "date_asc";
        query = sortKey switch
        {
            "date_asc" => query.OrderBy(w => w.OrderDate),
            "date_desc" => query.OrderByDescending(w => w.OrderDate),
            "price_asc" => query.OrderBy(w => w.TotalAmount),
            "price_desc" => query.OrderByDescending(w => w.TotalAmount),
            _ => query.OrderBy(w => w.OrderDate) 
        };

        var totalCount = await query.CountAsync(ct);

        var dbItems = await query
            .Skip((request.Query.PageNumber - 1) * request.Query.PageSize)
            .Take(request.Query.PageSize)
            .ToListAsync(ct);

        var items = dbItems.Select(w => new OrderDto(w)).ToList();

        return Result<StaticPagedList<OrderDto>>.Success(new StaticPagedList<OrderDto>(items, request.Query.PageNumber, request.Query.PageSize, totalCount));
    }
}