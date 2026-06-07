
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Regions.Commands.CreateRegion;
using ZWine.Application.Features.Regions.Commands.DeleteRegion;
using ZWine.Application.Features.Regions.Commands.GetRegions;
using ZWine.Application.Contracts.Regions;

namespace ZWine.Api.Projection.Controllers;
[ApiController, Route("api/regions")]
public class RegionController : ControllerBase
{
    private readonly IMediator _mediator;
    public RegionController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetRegions(CancellationToken ct)
    {
        var cmd = new GetRegionsCommand();
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateRegion(CreateRegionRequest request, CancellationToken ct)
    {
        var cmd = new CreateRegionCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteRegion(int id, CancellationToken ct)
    {
        var cmd = new DeleteRegionCommand(id);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}