namespace ZWine.Domain.Emails;

public sealed record SecurityWarningModel (
    string FirstName,
    string WarningMessage,
    DateTime Date
);