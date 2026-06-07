
using MediatR;
using ZWine.Application.Contracts.Regions;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Regions.Commands.CreateRegion;
public record CreateRegionCommand(
    CreateRegionRequest CreateRegionInfo
) : IRequest<Result<RegionDto>>;