
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Wines.Commands.CreateWine;
using ZWine.Application.Features.Wines.Commands.DeleteWine;
using ZWine.Application.Features.Wines.Commands.GetWineById;
using ZWine.Application.Features.Wines.Commands.GetWines;
using ZWine.Application.Features.Wines.Commands.UpdateWine;
using ZWine.Application.Contracts.Wines;

namespace ZWine.Api.Projection.Controllers;
[ApiController, Route("api/wines")]
public class WineController : ControllerBase
{
    private readonly IMediator _mediator;
    public WineController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetWines([FromQuery] WineQuery query, CancellationToken ct)
    {
        var cmd = new GetWinesCommand(query);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetWineById([FromRoute] int id, CancellationToken ct)
    {
        var cmd = new GetWineByIdCommand(id);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateWine([FromForm] CreateWineRequest request, CancellationToken ct)
    {
        var cmd = new CreateWineCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteWine(int id, CancellationToken ct)
    {
        var cmd = new DeleteWineCommand(id);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPatch]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateWine(int id, [FromForm] UpdateWineRequest request, CancellationToken ct)
    {
        var cmd = new UpdateWineCommand(id, request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}