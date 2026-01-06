using ProductApi.Contracts.Products.Responses;
using ProductApi.Persistence.Entities;

namespace ProductApi.Application.Products;

public static class ProductMappings
{
    public static ProductResponse ToResponse(this Product p)
        => new(p.Id, p.Name, p.Sku, p.Price, p.IsActive, p.CreatedAt);
}
