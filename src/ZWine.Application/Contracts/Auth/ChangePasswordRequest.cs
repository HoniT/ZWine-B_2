
namespace ZWine.Application.Contracts.Auth;
public sealed class ChangePasswordRequest
{
    public int UserId { get; private set; }
    public string OldPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;

    public void SetUserId(int userId) => UserId = userId;
}