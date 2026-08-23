namespace Saloon.Application.Common;

/// <summary>Base type for every exception the API converts into a clean ProblemDetails response.</summary>
public abstract class AppException(string message) : Exception(message)
{
    public abstract int StatusCode { get; }
    public abstract string Title { get; }
}

public sealed class NotFoundException(string entity, object key)
    : AppException($"{entity} with identifier '{key}' was not found.")
{
    public override int StatusCode => 404;
    public override string Title => "Resource not found";
}

public sealed class ConflictException(string message) : AppException(message)
{
    public override int StatusCode => 409;
    public override string Title => "Conflict";
}

public sealed class BusinessRuleException(string message) : AppException(message)
{
    public override int StatusCode => 422;
    public override string Title => "Business rule violated";
}

public sealed class ForbiddenException(string message = "You are not allowed to perform this action.")
    : AppException(message)
{
    public override int StatusCode => 403;
    public override string Title => "Forbidden";
}

public sealed class AuthenticationFailedException(string message) : AppException(message)
{
    public override int StatusCode => 401;
    public override string Title => "Authentication failed";
}

public sealed class InputValidationException : AppException
{
    public InputValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.") => Errors = errors;

    public IDictionary<string, string[]> Errors { get; }
    public override int StatusCode => 400;
    public override string Title => "Validation failed";
}
