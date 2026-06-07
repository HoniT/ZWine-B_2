using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.Login;
public record LoginCommand(
    LoginRequest LoginInfo
) : IRequest<Result<TokenInfo>>;
