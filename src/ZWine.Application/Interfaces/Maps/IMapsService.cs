
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Orders;

namespace ZWine.Application.Interfaces.Maps;
public interface IMapsService
{
    Task<Result<float>> GetDistanceAsync(float destinationLat, float destinationLng);
    Task<Result<(float Lat, float Lng)>> ValidateAddressAsync(OrderAddress address);
}