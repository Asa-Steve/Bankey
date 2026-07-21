public record Result(bool Success, string? ErrMsg)
{
    public static Result Ok() => new(true, null);
    public static Result Fail(string? message) => new(false, message);
};
