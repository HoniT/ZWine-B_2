
namespace ZWine.Domain.Entities.Users;
public sealed class EmailCountInfo
{
    public int WarningEmailCount { get; private set; } = 0;
    public DateTime WarningEmailLockout { get; private set; }

    public int PasswordResetEmailCount { get; private set; } = 0;
    public DateTime PasswordResetEmailLockout { get; private set; }

    public void SetWarningEmailTime() => WarningEmailLockout = DateTime.UtcNow;
    public void IncrementWarningEmails() => WarningEmailCount++;
    public void ClearWarningEmails() => WarningEmailCount = 0;

    public void SetPasswordResetEmailTime() => PasswordResetEmailLockout = DateTime.UtcNow;
    public void IncrementPasswordResetEmails() => PasswordResetEmailCount++;
    public void ClearPasswordResetEmails() => PasswordResetEmailCount = 0;

    public bool CanSendWarning(int maxBurst, int windowMins) => 
        CheckLimit(WarningEmailCount, WarningEmailLockout, maxBurst, windowMins, ClearWarningEmails);

    public bool CanSendPasswordReset(int maxBurst, int windowMins) => 
        CheckLimit(PasswordResetEmailCount, PasswordResetEmailLockout, maxBurst, windowMins, ClearPasswordResetEmails);

    private bool CheckLimit(int count, DateTime lockout, int maxBurst, int windowMins, Action resetAction)
    {
        if (count >= maxBurst)
        {
            if (DateTime.UtcNow > lockout.AddMinutes(windowMins))
            {
                resetAction();
                return true;
            }
            return false;
        }
        return true;
    }
}