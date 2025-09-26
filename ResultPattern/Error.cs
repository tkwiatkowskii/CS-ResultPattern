namespace ResultPattern;

public enum ResultError
{
    NotFound,
    Forbidden,
    Unauthorized,
    BadRequest,
    InternalServerError
}

public sealed record Error(ResultError? ResultError, string? Message = null)
{
    public static readonly Error None = new(null, string.Empty);
}