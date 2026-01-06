namespace ProductApi.Application.Abstractions;

// Abstraction for caching. Future: implement with Redis or MemoryCache.
public interface ICacheService
{
    // Placeholder methods for future use
    // Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    // Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default);
}
