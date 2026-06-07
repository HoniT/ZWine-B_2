using MediatR;
using Microsoft.Extensions.Configuration;
using Stripe.Checkout;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Stripe.Commands.CreateCheckoutSession;

public class CreateCheckoutSessionHandler : IRequestHandler<CreateCheckoutSessionCommand, Result<string>>
{
    private readonly string _frontendUrl;
    public CreateCheckoutSessionHandler(IConfiguration config) => _frontendUrl = config["App:FrontendUrl"]!;

    public async Task<Result<string>> Handle(CreateCheckoutSessionCommand request, CancellationToken ct)
    {
        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = request.AmountInCents,
                        Currency = "gel",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"ZWine Order #{request.OrderId}",
                        },
                    },
                    Quantity = 1,
                },
            },
            Mode = "payment",
            SuccessUrl = $"{_frontendUrl}/success", 
            CancelUrl = $"{_frontendUrl}/cart",
            Metadata = new Dictionary<string, string>
            {
                { "OrderId", request.OrderId.ToString() },
                { "UserId", request.UserId.ToString() }
            }
        };

        var service = new SessionService();
        Session session = await service.CreateAsync(options, cancellationToken: ct);

        return Result<string>.Success(session.Url); 
    }
}