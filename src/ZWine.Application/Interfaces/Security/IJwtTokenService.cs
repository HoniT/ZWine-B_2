
using System.Security.Claims;
using ZWine.Domain.Common.Results;
using ZWine.Domain.Entities.Auth;
using ZWine.Domain.Entities.Users;

namespace ZWine.Application.Interfaces.Security;
public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    Result<RefreshToken> GenerateRefreshToken(User user);
    string GeneratePasswordResetToken();
    Result<ClaimsPrincipal> GetPrincipalFromExpiredToken(string token);
}