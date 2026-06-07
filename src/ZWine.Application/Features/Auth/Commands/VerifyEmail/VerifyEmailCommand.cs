using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.VerifyEmail;
public sealed record VerifyEmailCommand(
    VerifyEmailRequest VerifyInfo
) : IRequest<Result<TokenInfo>>;