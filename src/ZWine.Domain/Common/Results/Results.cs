
namespace ZWine.Domain.Common.Results;
public class Result
{
    public bool IsSuccess { get; }
    public Errors? Error { get; }
    public SuccessResult? SuccessResult { get; }
    public bool IsFailure => !IsSuccess;

    protected Result(bool success, Errors? error, SuccessResult? successResult)
    {
        IsSuccess = success;
        Error = error;
        SuccessResult = successResult;
    }

    public static Result Success() => new(true, null, null);
    public static Result Failure(Errors error) => new(false, error, null);
    public static Result Success(SuccessResult success) => new(true, null, success);
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool success, T? value, Errors? error, SuccessResult? successResult) : base(success, error, successResult)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, null, null);
    public static new Result<T> Failure(Errors error) => new(false, default, error, null);
    public static Result<T> Success(T value, SuccessResult success) => new(true, value, null, success);
}