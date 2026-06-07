
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.RefreshToken;
public record RefreshTokenCommand(
    TokenInfo Tokens
) : IRequest<Result<TokenInfo>>;