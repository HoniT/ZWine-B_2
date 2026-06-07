
using MediatR;
using ZWine.Application.Contracts.Carts;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Carts.Commands.GetCartItems;
public record GetCartItemsCommand(
    int UserId
) : IRequest<Result<IQueryable<CartItemDto>>>;