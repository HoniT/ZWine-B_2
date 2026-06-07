using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.ShippingAddresses.Commands.AddShippingAddress;
using ZWine.Application.Features.ShippingAddresses.Commands.DeleteShippingAddress;
using ZWine.Application.Features.ShippingAddresses.Commands.GetShippingAddressById;
using ZWine.Application.Features.ShippingAddresses.Commands.GetShippingAddresses;
using ZWine.Application.Features.ShippingAddresses.Commands.UpdateShippingAddress;
using ZWine.Application.Contracts.ShippingAddresses;

namespace ZWine.Api.Projection.Controllers;
[ApiController]
[Route("api/shipping-addresses")]
public class ShippingAddressController : ControllerBase
{
    private readonly IMediator _mediator;
    public ShippingAddressController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddShippingAddress(AddShippingAddressRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new AddShippingAddressCommand(userId, request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetShippingAddresses(CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new GetShippingAddressesCommand(userId);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetShippingAddressById([FromRoute] int id, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new GetShippingAddressByIdCommand(userId, id);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPut]
    [Authorize]
    public async Task<IActionResult> UpdateShippingAddress(int addressId, UpdateShippingAddressRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new UpdateShippingAddressCommand(userId, addressId, request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteShippingAddress(int addressId, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        var cmd = new DeleteShippingAddressCommand(userId, addressId);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}