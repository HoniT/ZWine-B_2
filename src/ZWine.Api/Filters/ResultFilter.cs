using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ZWine.Domain.Common.Results;

namespace ZWine.Api.Filters;

public sealed class ResultFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        // Safely extract the Result base class (catches both Result and Result<T>)
        if (context.Result is ObjectResult { Value: Result baseResult })
        {
            // --- 1. HANDLE FAILURES ---
            if (baseResult.IsFailure)
            {
                var error = baseResult.Error!;
                context.Result = new ObjectResult(new ValidationProblemDetails
                {
                    Detail = error.Message,
                    Status = error.Status,
                })
                {
                    StatusCode = error.Status
                };
                return;
            }

            // --- 2. HANDLE SUCCESSES ---
            
            // Try to extract the data if it's a Result<T>
            object? data = null;
            var resultType = baseResult.GetType();
            if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                data = resultType.GetProperty("Value")?.GetValue(baseResult);
            }

            // If a custom SuccessResult (like 201 Created) was provided
            if (baseResult.SuccessResult is not null)
            {
                var successInfo = baseResult.SuccessResult;

                // Respect explicit 204 No Content
                if (successInfo.Status == 204)
                {
                    context.Result = new NoContentResult();
                    return;
                }

                // For 200, 201, 202, etc., return the Data alongside the Message
                var responsePayload = new 
                { 
                    Message = successInfo.Message, 
                    Data = data 
                };

                context.Result = new ObjectResult(responsePayload)
                {
                    StatusCode = successInfo.Status
                };
            }
            else
            {
                // No custom SuccessResult provided. Use standard defaults.
                if (resultType.IsGenericType)
                {
                    context.Result = new OkObjectResult(data); // Returns 200 OK with data
                }
                else
                {
                    context.Result = new NoContentResult(); // Non-generic Result returns 204 No Content
                }
            }
        }
    }
}