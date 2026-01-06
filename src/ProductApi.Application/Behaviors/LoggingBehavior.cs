using MediatR;
using Microsoft.Extensions.Logging;

namespace ProductApi.Application.Behaviors;

// Placeholder pipeline behavior for request logging.
// In the future this could:
// - Log request/response with correlation IDs and minimal PII.
// - Add scopes (TraceId, UserId) and structured properties for observability.
// - Integrate with OpenTelemetry tracing.
public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        logger.LogInformation("Handling {RequestName}", typeof(TRequest).Name);
        var response = await next();
        logger.LogInformation("Handled {RequestName}", typeof(TRequest).Name);
        return response;
    }
}
