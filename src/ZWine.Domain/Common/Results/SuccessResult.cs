namespace ZWine.Domain.Common.Results;

public sealed record SuccessResult(int Status, string Message)
{
    // --- 200 - OK ---
    public static SuccessResult Ok(string msg) => new(200, msg);
    public static SuccessResult Ok() => new(200, "The request has succeeded.");

    // --- 201 - Created ---
    public static SuccessResult Created(string msg) => new(201, msg);
    public static SuccessResult Created() => new(201, "The resource has been successfully created.");

    // --- 202 - Accepted ---
    public static SuccessResult Accepted(string msg) => new(202, msg);
    public static SuccessResult Accepted() => new(202, "The request has been accepted for processing.");

    // --- 204 - No Content ---
    public static SuccessResult NoContent() => new(204, "The request was successful but there is no content to return.");

    // --- 206 - Partial Content ---
    public static SuccessResult PartialContent(string msg) => new(206, msg);
    public static SuccessResult PartialContent() => new(206, "Partial content has been returned as requested.");
}