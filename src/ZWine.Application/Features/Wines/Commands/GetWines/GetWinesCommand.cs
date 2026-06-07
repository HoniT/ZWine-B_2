
using MediatR;
using X.PagedList;
using ZWine.Application.Contracts.Wines;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Wines.Commands.GetWines;
public record GetWinesCommand(
    WineQuery WineQuery
) : IRequest<Result<StaticPagedList<WineDto>>>;