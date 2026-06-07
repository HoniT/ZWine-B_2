
using MediatR;
using ZWine.Application.Contracts.Wines;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.UpdateWine;
public record UpdateWineCommand(
    int Id,
    UpdateWineRequest UpdateWineInfo
) : IRequest<Result>;