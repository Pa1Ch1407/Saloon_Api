using MediatR;
using Microsoft.Extensions.Logging;
using Saloon.Application.Interfaces;

namespace Saloon.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    ICurrentUser currentUser) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var name = typeof(TRequest).Name;
        logger.LogInformation("Handling {RequestName} for user {UserId}", name, currentUser.UserId);
        try
        {
            var response = await next();
            logger.LogInformation("Handled {RequestName}", name);
            return response;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{RequestName} failed", name);
            throw;
        }
    }
}
