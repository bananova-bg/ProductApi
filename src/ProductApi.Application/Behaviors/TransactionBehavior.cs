using MediatR;

namespace ProductApi.Application.Behaviors;

// Placeholder transaction behavior.
// Future: Wrap command handlers in a database transaction via IUnitOfWork/DbContext.
public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // No-op for now
        return await next();
    }
}
