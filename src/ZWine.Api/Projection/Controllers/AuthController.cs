using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ZWine.Application.Features.Auth.Commands.ChangePassword;
using ZWine.Application.Features.Auth.Commands.ForgetPassword;
using ZWine.Application.Features.Auth.Commands.Login;
using ZWine.Application.Features.Auth.Commands.Logout;
using ZWine.Application.Features.Auth.Commands.RefreshToken;
using ZWine.Application.Features.Auth.Commands.Register;
using ZWine.Application.Features.Auth.Commands.ResendVerify;
using ZWine.Application.Features.Auth.Commands.ResetPassword;
using ZWine.Application.Features.Auth.Commands.VerifyEmail;
using ZWine.Application.Contracts.Auth;
using ZWine.Application.Interfaces.Security;

namespace ZWine.Api.Projection.Controllers;

[ApiController, Route("api/auth")]
// [EnableRateLimiting("AuthLimiter")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICookieService _cookie;
    
    public AuthController(IMediator mediator, ICookieService cookie)
    {
        _mediator = mediator;
        _cookie = cookie;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var cmd = new RegisterCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest request, CancellationToken ct)
    {
        var cmd = new VerifyEmailCommand(request);
        var result = await _mediator.Send(cmd, ct);
        if(result.IsFailure) return Ok(result);

        _cookie.SetAuthCookies(result.Value!.AccessToken, result.Value!.RefreshToken);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var cmd = new LoginCommand(request);
        var result = await _mediator.Send(cmd, ct);
        if(result.IsFailure) return Ok(result);
        
        _cookie.SetAuthCookies(result.Value!.AccessToken, result.Value!.RefreshToken);
        return Ok(result);
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(CancellationToken ct) 
    {
        var rtoken = _cookie.GetRefreshToken();
        var atoken = _cookie.GetAccessToken();
        
        if (string.IsNullOrEmpty(rtoken))
            return Unauthorized("No refresh token provided"); 

        var cmd = new RefreshTokenCommand(new TokenInfo(atoken ?? "", rtoken));
        var result = await _mediator.Send(cmd, ct);
        
        if (result.IsFailure) 
            return Unauthorized(result);

        _cookie.SetAuthCookies(result.Value!.AccessToken, result.Value!.RefreshToken);
        return Ok(result);
    }
    
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();

        // Manually construct the request since the frontend body is empty
        var request = new LogoutRequest();
        request.SetUserId(userId);
        
        // Grab the refresh token from the cookie so your command can invalidate it in the database
        request.RefreshToken = _cookie.GetRefreshToken()!;
        if(string.IsNullOrEmpty(request.RefreshToken)) return Unauthorized();

        var cmd = new LogoutCommand(request);
        var result = await _mediator.Send(cmd, ct);
        if(result.IsFailure) return Ok(result);
        
        _cookie.ClearAuthCookies();
        return Ok(result);
    }

    [HttpPost("resend-verify")]
    public async Task<IActionResult> ResendVerify(ResendVerifyRequest request, CancellationToken ct)
    {
        var cmd = new ResendVerifyCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out int userId))
            return Unauthorized();
        // Force the trusted ID onto the request
        request.SetUserId(userId);

        var cmd = new ChangePasswordCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost("forget-password")]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest request, CancellationToken ct)
    {
        var cmd = new ForgetPasswordCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken ct)
    {
        var cmd = new ResetPasswordCommand(request);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}