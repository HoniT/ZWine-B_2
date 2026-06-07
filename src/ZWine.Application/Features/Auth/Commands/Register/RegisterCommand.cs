
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.Register;
public sealed record RegisterCommand(
    RegisterRequest RegisterInfo
) : IRequest<Result>;