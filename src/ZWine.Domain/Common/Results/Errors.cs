namespace ZWine.Domain.Common.Results;

public sealed record Errors(int Status, string Message)
{
    // --- 400 - Bad Request ---
    public static Errors Invalid(string msg) => new(400, msg);
    public static Errors Invalid() => new(400, $"The information you provided is invalid. Please try again.");

    public static Errors ValidationFailed() => new(400,
        "We couldn't process your request because some required information is missing or invalid. Please check the form for details.");

    // --- 401 - Unauthorized ---
    public static Errors Unauthorized() =>
        new(401, "Your current session has expired. Please log in again to continue.");

    public static Errors InvalidCredentials() => new(401,
        "The email or password you entered is incorrect. Please try again.");

    // --- 403 - Forbidden ---
    public static Errors Forbidden() => new(403,
        "You do not have the necessary permission to access this. Contact your administrator for assistance.");

    public static Errors InsufficientPermissions() => new(403,
        "Your account role does not permit this action. Please check your privileges.");

    // --- 404 - Not Found ---
    public static Errors NotFound(string msg) => new(404,
        msg);

    public static Errors NotFound() => new(404, "The requested item or page could not be found.");

    // --- 409 - Conflict ---
    public static Errors Conflict(string msg) =>
        new(409, msg);

    public static Errors AlreadyExists() => new(409,
        "This entry already exists. Please choose a different name or unique identifier.");

    public static Errors DoesNotExist() => new(409,
        "The item you are trying to modify does not exist. Please refresh your screen and try again.");
}