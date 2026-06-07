
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.ResendVerify;
public record ResendVerifyCommand(
    ResendVerifyRequest ResendVerifyInfo
) : IRequest<Result>;