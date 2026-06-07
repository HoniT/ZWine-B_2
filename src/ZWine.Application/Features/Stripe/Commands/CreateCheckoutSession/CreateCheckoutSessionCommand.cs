
using MediatR;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Stripe.Commands.CreateCheckoutSession;
public record CreateCheckoutSessionCommand(
    int UserId,
    int OrderId,
    long AmountInCents
) : IRequest<Result<string>>;