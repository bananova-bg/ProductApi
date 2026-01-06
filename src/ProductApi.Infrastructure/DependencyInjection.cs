using Microsoft.Extensions.DependencyInjection;
using ProductApi.Application.Abstractions;
using ProductApi.Infrastructure.Clock;

namespace ProductApi.Infrastructure;

// One-stop DI registration for Infrastructure pieces.
// Future: register caching, messaging, email, file storage, etc.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IDateTime, SystemDateTimeProvider>();
        return services;
    }
}
