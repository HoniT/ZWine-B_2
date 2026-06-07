
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Grapes.Commands.CreateGrape;
using ZWine.Application.Features.Grapes.Commands.DeleteGrape;
using ZWine.Application.Features.Grapes.Commands.GetGrapes;
using ZWine.Application.Contracts.Grapes;

namespace ZWine.Api.Projection.Controllers;
[ApiController, Route("api/grapes")]
public class GrapeController : ControllerBase
{
    private readonly IMediator _mediator;
    public GrapeController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetGrapes(CancellationToken ct)
    {
        var cmd = new GetGrapesCommand();
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateGrape(CreateGrapeRequest request, CancellationToken ct)
    {
        var cmd = new CreateGrapeCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGrape(int id, CancellationToken ct)
    {
        var cmd = new DeleteGrapeCommand(id);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}