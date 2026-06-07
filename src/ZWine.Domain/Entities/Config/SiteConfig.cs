
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Common.Results;

namespace ZWine.Domain.Entities.Config;
public sealed class SiteConfig : Entity<int>
{
    public decimal GelPerKilometer { get; set; }
    public decimal MaxShippingCost { get; set; }

    public SiteConfig() { }
    public Result Edit(decimal gelPerKilometer, decimal maxShippingCost)
    {
        if(gelPerKilometer < 0) return Result.Failure(Errors.Invalid("Shipping cost per km can't be negative"));
        GelPerKilometer = gelPerKilometer;
        MaxShippingCost = maxShippingCost;
        return Result.Success();
    }
}