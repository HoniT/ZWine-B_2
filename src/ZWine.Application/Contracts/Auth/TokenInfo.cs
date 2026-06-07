
namespace ZWine.Application.Contracts.Auth;
public sealed record TokenInfo(
    string AccessToken, 
    string RefreshToken
);
