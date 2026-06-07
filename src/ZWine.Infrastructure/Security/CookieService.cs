using Microsoft.AspNetCore.Http;
using ZWine.Application.Interfaces.Security;

namespace ZWine.Infrastructure.Security;

public class CookieService : ICookieService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly JwtSettings _s;

    public CookieService(IHttpContextAccessor httpContextAccessor, JwtSettings s)
    {
        _httpContextAccessor = httpContextAccessor;
        _s = s;
    }

    public void SetAuthCookies(string accessToken, string refreshToken)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return;

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddMinutes(_s.AccessTokenMinutes)
        };

        var refreshOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(_s.RefreshTokenDays)
        };

        context.Response.Cookies.Append("accessToken", accessToken, cookieOptions);
        context.Response.Cookies.Append("refreshToken", refreshToken, refreshOptions);
    }

    public void ClearAuthCookies()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return;

        context.Response.Cookies.Delete("accessToken");
        context.Response.Cookies.Delete("refreshToken");
    }

    public string? GetRefreshToken()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return null;

        context.Request.Cookies.TryGetValue("refreshToken", out var refreshToken);
        return refreshToken;
    }

    public string? GetAccessToken()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return null;

        context.Request.Cookies.TryGetValue("accessToken", out var refreshToken);
        return refreshToken;
    }
}