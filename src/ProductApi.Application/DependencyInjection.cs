using MediatR;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using ProductApi.Application.Behaviors;
using ProductApi.Application.Products;

namespace ProductApi.Application;

// Centralized DI for Application layer (MediatR and pipeline behaviors)
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR: scan Application assembly
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ListProductsQuery).Assembly));

        // FluentValidation: register all validators in this assembly
        services.AddValidatorsFromAssemblyContaining<ListProductsQuery>();

        // Pipeline behaviors
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

        return services;
    }
}
