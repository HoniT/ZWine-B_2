
using MediatR;
using ZWine.Application.Contracts.Carts;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Carts.Commands.AddCartItem;
public record AddCartItemCommand(
    int UserId,
    CartItemRequest CreateCartItemInfo
) : IRequest<Result>;