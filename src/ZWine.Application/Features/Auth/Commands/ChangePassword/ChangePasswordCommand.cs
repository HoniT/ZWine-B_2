
using MediatR;
using ZWine.Application.Contracts.Auth;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Auth.Commands.ChangePassword;
public record ChangePasswordCommand(
    ChangePasswordRequest ChangePasswordInfo
) : IRequest<Result>;