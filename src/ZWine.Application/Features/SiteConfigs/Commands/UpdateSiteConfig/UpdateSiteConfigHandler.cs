
using MediatR;
using ZWine.Application.Interfaces.Persistence;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.SiteConfigs.Commands.UpdateSiteConfig;

public class UpdateSiteConfigHandler : IRequestHandler<UpdateSiteConfigCommand, Result>
{
    private readonly IDataContext _db;
    public UpdateSiteConfigHandler(IDataContext db) => _db = db;

    public async Task<Result> Handle(UpdateSiteConfigCommand request, CancellationToken ct)
    {
        var config = _db.SiteConfigs.First();
        if(config is null) return Result.Failure(Errors.NotFound("Site config not found, please contact your developer"));

        var configRes = config.Edit(request.UpdateInfo.GelPerKilometer, request.UpdateInfo.MaxShippingCosts);
        if(configRes.IsFailure) return Result.Failure(configRes.Error!);

        await _db.SaveChangesAsync(ct);
        return Result.Success();
    }
}