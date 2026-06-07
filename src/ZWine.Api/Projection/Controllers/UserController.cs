using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Users.Commands.GetUserInfo;
using ZWine.Application.Features.Users.Commands.UpdateUserInfo;
using ZWine.Application.Contracts.Users;

namespace ZWine.Api.Projection.Controllers;
[ApiController, Route("api/me")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    public UserController(IMediator mediator) => _mediator = mediator;
    
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetUserInfo(CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();
            
        var cmd = new GetUserInfoCommand(userId);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPatch]
    [Authorize]
    public async Task<IActionResult> UpdateUserInfo(UpdateUserInfoRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();
            
        var cmd = new UpdateUserInfoCommand(userId, request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}