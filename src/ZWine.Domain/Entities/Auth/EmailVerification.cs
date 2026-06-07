
using ZWine.Domain.Common.Entities;
using ZWine.Domain.Entities.Users;

namespace ZWine.Domain.Entities.Auth;
public class EmailVerification : Verification
{
    public static int MAX_ATTEMPTS = 3;

    public int UserId { get; private set; }
    public User User { get; private set; } = null!;

    public static EmailVerification Create()
    {
        Random random = new();
        string code = random.Next(100_000, 9999_99).ToString();

        return new EmailVerification() { Code = code };
    }

    public void SetUserId(int userId) => UserId = userId;
}