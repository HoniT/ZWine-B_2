
using MediatR;
using ZWine.Application.Contracts.Regions;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Regions.Commands.GetRegions;
public record GetRegionsCommand() : IRequest<Result<IReadOnlyList<RegionDto>>>;