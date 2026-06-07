
namespace ZWine.Application.Contracts.Auth;
public sealed class LogoutRequest
{
    public int UserId { get; private set; }
    public string RefreshToken { get; set; } = null!;

    public void SetUserId(int userId) => UserId = userId;
}