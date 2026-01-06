using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ProductApi.Application.Behaviors;

// Placeholder performance behavior to measure handler latency.
// Future: emit metrics (histograms), add thresholds from config, tag with request name.
public class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var sw = Stopwatch.StartNew();
        var response = await next();
        sw.Stop();
        logger.LogDebug("{Request} handled in {Elapsed} ms", typeof(TRequest).Name, sw.ElapsedMilliseconds);
        return response;
    }
}
