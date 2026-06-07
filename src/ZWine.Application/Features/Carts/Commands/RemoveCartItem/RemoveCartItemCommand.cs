
using MediatR;
using ZWine.Application.Contracts.Carts;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Carts.Commands.RemoveCartItem;
public record RemoveCartItemCommand(
    int UserId,
    CartItemRequest RemoveCartItemInfo
) : IRequest<Result>;