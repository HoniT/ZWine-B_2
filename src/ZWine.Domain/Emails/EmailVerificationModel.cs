namespace ZWine.Domain.Emails;

public sealed record EmailVerificationModel(
    string VerificationLink,
    string Username,
    string Code
);
