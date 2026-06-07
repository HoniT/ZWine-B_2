
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Orders.Services;
public interface IShippingService
{
    Task<Result<decimal>> GetShippingCostsAsync(float lat, float lng);
}