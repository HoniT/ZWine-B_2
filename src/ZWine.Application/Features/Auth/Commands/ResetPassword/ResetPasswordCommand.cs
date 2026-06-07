
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.ResetPassword;
public record ResetPasswordCommand(
    ResetPasswordRequest ResetPasswordInfo
) : IRequest<Result>;