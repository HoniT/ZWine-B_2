
using MediatR;
using Microsoft.EntityFrameworkCore;
using ZWine.Application.Contracts.Carts;
using ZWine.Application.Contracts.Regions;
using ZWine.Application.Contracts.Wines;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Carts.Commands.GetCartItems;

public class GetCartItemsHandler : IRequestHandler<GetCartItemsCommand, Result<IQueryable<CartItemDto>>>
{
    private readonly IDataContext _db;
    public GetCartItemsHandler(IDataContext db) => _db = db;

    public async Task<Result<IQueryable<CartItemDto>>> Handle(GetCartItemsCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, ct);
        if(user is null) return Result<IQueryable<CartItemDto>>.Failure(Errors.NotFound("User not found"));

        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.UserId == request.UserId, ct);
        if(cart is null) return Result<IQueryable<CartItemDto>>.Failure(Errors.NotFound("Cart not found for this user"));

        var items = _db.CartItems
            .Include(c => c.Wine)
            .Include(c => c.Wine.Region)
            .Where(c => c.CartId == cart.Id)
            .AsNoTracking();

        return Result<IQueryable<CartItemDto>>.Success(items.Select(c => new CartItemDto
        {
            Wine = new WineCartDto
            {
                Id = c.Wine.Id,
                Name = c.Wine.Name,
                Region = new RegionDto(c.Wine.Region),
                VintageYear = c.Wine.VintageYear,
                Price = c.Wine.Price,
                ImageUrl = c.Wine.ImageUrl
            },
            Quantity = c.Quantity
        }));
    }
}