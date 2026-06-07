
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.ForgetPassword;
public record ForgetPasswordCommand(
    ForgetPasswordRequest ForgetPasswordInfo
) : IRequest<Result>;
