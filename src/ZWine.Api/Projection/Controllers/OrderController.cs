using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Orders.Commands.AddOrder;
using ZWine.Application.Features.Orders.Commands.CalculateShipping;
using ZWine.Application.Features.Orders.Commands.CancelOrder;
using ZWine.Application.Features.Orders.Commands.GetAllOrders;
using ZWine.Application.Features.Orders.Commands.GetOrderById;
using ZWine.Application.Features.Orders.Commands.GetOrders;
using ZWine.Application.Contracts.Orders;
using ZWine.Application.Features.Stripe.Commands.CreateCheckoutSession;
using ZWine.Application.Features.Orders.Commands.SetOrderStatus;

namespace ZWine.Api.Projection.Controllers;
[ApiController]
[Route("api/orders")]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrderController(IMediator mediator) => _mediator = mediator;

    [HttpPost("checkout")]
    [Authorize]
    public async Task<IActionResult> ProcessCheckout([FromBody] CheckoutRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var orderCmd = new AddOrderCommand(userId, request.ShippingAddressId);
        var orderResult = await _mediator.Send(orderCmd, ct);
        
        if (!orderResult.IsSuccess)
            return BadRequest(new { detail = orderResult.Error?.Message });

        var order = orderResult.Value!;

        long amountInCents = (long)(order.TotalAmount * 100);

        var stripeCmd = new CreateCheckoutSessionCommand(userId, order.Id, amountInCents);
        var stripeResult = await _mediator.Send(stripeCmd, ct);

        if (!stripeResult.IsSuccess)
            return BadRequest(new { detail = stripeResult.Error?.Message });

        return Ok(new { url = stripeResult.Value });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetOrders(CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new GetOrdersCommand(userId);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetOrderById([FromRoute] int id, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new GetOrderByIdCommand(userId, id);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> CancelOrder(int orderId, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new CancelOrderCommand(userId, orderId);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPatch("set-status")]
    [Authorize (Roles = "Admin")]
    public async Task<IActionResult> SetOrderStatus([FromBody] SetOrderStatusRequest request, CancellationToken ct)
    {
        var cmd = new SetOrderStatusCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet("all")]
    [Authorize (Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders([FromQuery] GetAllOrdersQuery query, CancellationToken ct)
    {
        var cmd = new GetAllOrdersCommand(query);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost("calculate-shipping")]
    public async Task<IActionResult> CalculateShipping([FromBody] CalculateShippingRequest request, CancellationToken ct)
    {
        var cmd = new CalculateShippingCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}