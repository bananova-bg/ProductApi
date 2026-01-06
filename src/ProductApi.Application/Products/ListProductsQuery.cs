using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductApi.Contracts.Products.Responses;
using ProductApi.Persistence.Db;

namespace ProductApi.Application.Products;

public record ListProductsQuery(
    bool OnlyActive,
    int Page = 1,
    int PageSize = 100,
    string? SortBy = null,
    string SortDir = "desc") : IRequest<IEnumerable<ProductResponse>>;

public class ListProductsQueryHandler(AppDbContext db) : IRequestHandler<ListProductsQuery, IEnumerable<ProductResponse>>
{
    public async Task<IEnumerable<ProductResponse>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Products.AsNoTracking();
        if (request.OnlyActive) query = query.Where(p => p.IsActive);

        // Sorting
        var sortBy = (request.SortBy ?? "createdAt").ToLowerInvariant();
        var desc = string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        query = (sortBy) switch
        {
            "name" => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "sku" => desc ? query.OrderByDescending(p => p.Sku) : query.OrderBy(p => p.Sku),
            "price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "createdat" or "created_at" or "created" => desc ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
            _ => desc ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
        };

        // Paging (guard values)
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 100 : Math.Min(request.PageSize, 500);

        query = query.Skip((page - 1) * pageSize).Take(pageSize);

        return await query
            .Select(p => new ProductResponse(p.Id, p.Name, p.Sku, p.Price, p.IsActive, p.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
