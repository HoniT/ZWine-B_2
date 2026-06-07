
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Application.Interfaces.Storage;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Enums.Orders;

namespace ZWine.Application.Features.Wines.Commands.DeleteWine;

public class DeleteWineHandler : IRequestHandler<DeleteWineCommand, Result>
{
    private readonly IDataContext _db;
    private readonly IStaticUploadService _storage;
    public DeleteWineHandler(IDataContext db, IStaticUploadService storage)
    {
        _db = db;
        _storage = storage;
    }

    public async Task<Result> Handle(DeleteWineCommand request, CancellationToken ct)
    {
        var wine = await _db.Wines
            .FirstOrDefaultAsync(w => w.Id == request.Id, ct);
        if(wine is null) return Result.Failure(Errors.NotFound("Wine not found"));

        List<OrderStatus> orderStatuses = new() {
            OrderStatus.Pending,
            OrderStatus.Paid,
            OrderStatus.Processing,
            OrderStatus.Shipped
        };
        var inOrder = await _db.Orders
            .Include(o => o.Items)
            .AnyAsync(o => orderStatuses.Contains(o.Status) && o.Items.Any(i => i.WineId == wine.Id), ct);
        if(inOrder) return Result.Failure(Errors.Conflict("This wine is in an active order and can't be deleted. Please change the stock to 0 instead"));

        _db.Wines.Remove(wine);
        await _db.SaveChangesAsync(ct);
        
        // Removing image
        _storage.DeleteStaticImage(wine.ImageUrl);

        return Result.Success();
    }
}