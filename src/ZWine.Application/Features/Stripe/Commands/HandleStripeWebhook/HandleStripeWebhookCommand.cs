
using MediatR;
using Microsoft.Extensions.Primitives;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Stripe.Commands.HandleStripeWebhook;
public record HandleStripeWebhookCommand(
    string Json,
    StringValues Signature
) : IRequest<Result>;