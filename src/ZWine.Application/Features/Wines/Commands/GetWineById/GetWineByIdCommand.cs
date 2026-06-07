
using MediatR;
using ZWine.Application.Contracts.Wines;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.GetWineById;
public record GetWineByIdCommand(
    int Id
) : IRequest<Result<WineDto>>;