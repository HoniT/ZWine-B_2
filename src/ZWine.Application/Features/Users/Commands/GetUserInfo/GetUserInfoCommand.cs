
using MediatR;
using ZWine.Application.Contracts.Users;
using ZWine.Domain.Common.Results;

namespace ZWine.Application.Features.Users.Commands.GetUserInfo;
public record GetUserInfoCommand(int UserId) : IRequest<Result<GetUserInfoResponse>>;