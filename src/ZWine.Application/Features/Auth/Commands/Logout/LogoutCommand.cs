
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.Logout;
public record LogoutCommand(
    LogoutRequest LogoutInfo
) : IRequest<Result>;