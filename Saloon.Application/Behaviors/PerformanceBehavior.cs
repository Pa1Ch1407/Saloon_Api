using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Saloon.Application.Behaviors;

/// <summary>Warns whenever a handler exceeds the latency budget, so slow queries surface in Serilog.</summary>
public class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private const int WarnThresholdMs = 500;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        var response = await next();
        sw.Stop();

        if (sw.ElapsedMilliseconds > WarnThresholdMs)
        {
            logger.LogWarning("Long running request {RequestName} took {Elapsed} ms",
                typeof(TRequest).Name, sw.ElapsedMilliseconds);
        }

        return response;
    }
}
