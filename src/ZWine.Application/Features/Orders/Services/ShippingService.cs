
using ZWine.Application.Interfaces.Maps;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Services;

public class ShippingService : IShippingService
{
    private readonly IMapsService _maps;
    private readonly decimal _gelPerKm;
    private readonly decimal _maxShipping;
    public ShippingService(IMapsService maps, IDataContext db) {
        _maps = maps;
        var config = db.SiteConfigs.First();
        if(config is null) throw new Exception("Site configs not found. Please contact developer");
        _gelPerKm = config.GelPerKilometer;
        _maxShipping = config.MaxShippingCost;
    }

    public async Task<Result<decimal>> GetShippingCostsAsync(float lat, float lng)
    {
        var costsRes = await _maps.GetDistanceAsync(lat, lng);
        if(costsRes.IsFailure) return Result<decimal>.Failure(costsRes.Error!);
        decimal costs = Math.Min(Math.Round((decimal)costsRes.Value! * _gelPerKm, 2), _maxShipping);
        return Result<decimal>.Success(costs);
    }
}