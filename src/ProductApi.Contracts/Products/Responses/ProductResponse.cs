namespace ProductApi.Contracts.Products.Responses;

public record ProductResponse(int Id, string Name, string Sku, decimal Price, bool IsActive, DateTime CreatedAt);
