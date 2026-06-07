namespace ZWine.Application.Interfaces.Security;

public interface ICookieService
{
    void SetAuthCookies(string accessToken, string refreshToken);
    void ClearAuthCookies();
    string? GetRefreshToken();
    string? GetAccessToken();
}