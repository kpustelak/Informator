namespace Informator.Application.Common.Errors;

public sealed class AppException : Exception
{
    public ErrorType Type { get; }
    private AppException(ErrorType type, string message) : base(message)
    {
        Type = type;
    }
    public static AppException Validation(string message) => new(ErrorType.Validation, message);
    public static AppException Unauthorized(string message) => new(ErrorType.Unauthorized, message);
    public static AppException Forbidden(string message) => new(ErrorType.Forbidden, message);
    public static AppException NotFound(string message) => new(ErrorType.NotFound, message);
    public static AppException Conflict(string message) => new(ErrorType.Conflict, message);
}
