
using MediatR;
using ZWine.Application.Contracts.Wines;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.CreateWine;
public record CreateWineCommand(
    CreateWineRequest CreateWineInfo
) : IRequest<Result<WineDto>>;