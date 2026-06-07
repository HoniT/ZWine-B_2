
using MediatR;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.DeleteWine;
public record DeleteWineCommand(
    int Id
) : IRequest<Result>;