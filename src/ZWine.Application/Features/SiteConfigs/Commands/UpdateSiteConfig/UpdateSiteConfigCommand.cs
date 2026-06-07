
using MediatR;
using ZWine.Application.Features.SiteConfigs.Contracts;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.SiteConfigs.Commands.UpdateSiteConfig;
public record UpdateSiteConfigCommand(
    UpdateSiteConfigRequest UpdateInfo
) : IRequest<Result>;