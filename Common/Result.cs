namespace Akawo.Common;

using Akawo.Models;
public record Result<T>(bool Success, T? Value, string? ErrMsg)
{
    public static Result<T> Ok(T value) => new(true, value, null);
    public static Result<T> Fail(string? message) => new(false, default, message);
};


public record Result(bool Success, string? ErrMsg)
{
    public static Result Ok() => new(true, null);
    public static Result Fail(string? message) => new(false, message);
};
