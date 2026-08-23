using MediatR;
using Microsoft.Extensions.Logging;
using Saloon.Application.Common;

namespace Saloon.Application.Behaviors;

/// <summary>Logs unexpected (non-AppException) failures with the request payload for diagnosis.</summary>
public class UnhandledExceptionBehavior<TRequest, TResponse>(ILogger<TRequest> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        try
        {
            return await next();
        }
        catch (AppException)
        {
            throw; // expected, handled by the global exception middleware
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for request {RequestName} {@Request}", typeof(TRequest).Name, request);
            throw;
        }
    }
}
