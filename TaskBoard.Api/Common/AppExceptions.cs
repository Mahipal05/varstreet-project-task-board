namespace TaskBoard.Api.Common;

public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode, IDictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }

    public int StatusCode { get; }

    public IDictionary<string, string[]>? Errors { get; }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, StatusCodes.Status404NotFound)
    {
    }
}

public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, StatusCodes.Status409Conflict)
    {
    }
}

public sealed class ApiValidationException : AppException
{
    public ApiValidationException(string message, IDictionary<string, string[]> errors)
        : base(message, StatusCodes.Status400BadRequest, errors)
    {
    }
}
