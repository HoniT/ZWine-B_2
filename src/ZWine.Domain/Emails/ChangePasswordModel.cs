namespace ZWine.Domain.Emails;

public sealed record ChangePasswordModel(
    string VerificationLink,
    string Username
);
