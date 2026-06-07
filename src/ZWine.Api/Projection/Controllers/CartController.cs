using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Carts.Commands.AddCartItem;
using ZWine.Application.Features.Carts.Commands.GetCartItems;
using ZWine.Application.Features.Carts.Commands.RemoveCartItem;
using ZWine.Application.Contracts.Carts;

namespace ZWine.Api.Projection.Controllers;
[ApiController, Route("api/cart-items")]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;
    public CartController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddCartItem(CartItemRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new AddCartItemCommand(userId, request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> RemoveCartItem(CartItemRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new RemoveCartItemCommand(userId, request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetCartItems(CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new GetCartItemsCommand(userId);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}