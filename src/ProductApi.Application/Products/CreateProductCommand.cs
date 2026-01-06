using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Contracts.Products.Responses;
using ProductApi.Persistence.Db;
using ProductApi.Persistence.Entities;
using ProductApi.SharedKernel.Errors;

namespace ProductApi.Application.Products;

public record CreateProductCommand(CreateProductRequest Request) : IRequest<(bool Ok, string? ErrorField, string? ErrorMessage, ProductResponse? Result)>;

public class CreateProductCommandHandler(AppDbContext db) : IRequestHandler<CreateProductCommand, (bool Ok, string? ErrorField, string? ErrorMessage, ProductResponse? Result)>
{
    public async Task<(bool Ok, string? ErrorField, string? ErrorMessage, ProductResponse? Result)> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Request;
        // Uniqueness of SKU is validated via FluentValidation in pipeline.

        var p = new Product
        {
            Name = dto.Name,
            Sku = dto.Sku,
            Price = dto.Price,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        db.Products.Add(p);
        await db.SaveChangesAsync(cancellationToken);

        return (true, null, null, new ProductResponse(p.Id, p.Name, p.Sku, p.Price, p.IsActive, p.CreatedAt));
    }
}
