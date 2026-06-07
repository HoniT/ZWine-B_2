
using MediatR;
using ZWine.Application.Contracts.Users;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Users.Commands.UpdateUserInfo;
public record UpdateUserInfoCommand(
    int UserId,
    UpdateUserInfoRequest UpdateUserInfo
) : IRequest<Result>;