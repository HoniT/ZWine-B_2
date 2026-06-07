using MediatR;
using Microsoft.AspNetCore.Mvc;
using ZWine.Application.Features.Stripe.Commands.HandleStripeWebhook;

namespace ZWine.Api.Projection.Controllers;
[ApiController]
[Route("api/stripe")]
public class StripeController : ControllerBase
{
    private readonly IMediator _mediator;
    public StripeController(IMediator mediator) => _mediator = mediator;

    [HttpPost("webhook")] 
    public async Task<IActionResult> HandleStripeWebhook(CancellationToken ct)
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"];

        var cmd = new HandleStripeWebhookCommand(json, signature);
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }
}