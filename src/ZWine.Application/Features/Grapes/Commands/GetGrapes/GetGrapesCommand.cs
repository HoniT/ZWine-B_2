
using MediatR;
using ZWine.Application.Contracts.Grapes;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Grapes.Commands.GetGrapes;
public record GetGrapesCommand() : IRequest<Result<IReadOnlyList<GrapeDto>>>;