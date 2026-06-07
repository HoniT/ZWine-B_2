
using MediatR;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Regions.Commands.DeleteRegion;
public record DeleteRegionCommand(
    int Id
) : IRequest<Result>;