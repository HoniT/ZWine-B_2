
using MediatR;
using ZWine.Application.Contracts.Grapes;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Grapes.Commands.CreateGrape;
public record CreateGrapeCommand(
    CreateGrapeRequest CreateGrapeInfo
) : IRequest<Result<GrapeDto>>;