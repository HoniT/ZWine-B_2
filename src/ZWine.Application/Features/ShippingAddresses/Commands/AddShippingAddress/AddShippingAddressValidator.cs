
using FluentValidation;

namespace ZWine.Application.Features.ShippingAddresses.Commands.AddShippingAddress;
public class AddShippingAddressValidator : AbstractValidator<AddShippingAddressCommand>
{
    public AddShippingAddressValidator()
    {
        RuleFor(x => x.AddShippingAddressInfo.Alias).NotEmpty().Length(2, 50);
        RuleFor(x => x.AddShippingAddressInfo.RecipientName).NotEmpty().Length(2, 100);
        RuleFor(x => x.AddShippingAddressInfo.Country).NotEmpty().Length(2); // ISO code
        RuleFor(x => x.AddShippingAddressInfo.City).NotEmpty().Length(2, 100);
        RuleFor(x => x.AddShippingAddressInfo.AddressLine).NotEmpty().Length(2, 200);
        RuleFor(x => x.AddShippingAddressInfo.ZipCode).NotEmpty().Length(3, 20);
    }
}