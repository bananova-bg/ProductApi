using ProductApi.Persistence.Entities;

namespace ProductApi.Application.Abstractions;

// Placeholder repository abstraction to decouple Application from EF Core in the future.
// Future: Implement in Persistence layer with specifications, caching and unit of work.
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsSkuAsync(string sku, int? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
