
using MediatR;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Grapes.Commands.DeleteGrape;
public record DeleteGrapeCommand(
    int Id
) : IRequest<Result>;