using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Persistence.Db;
using ProductApi.SharedKernel.Errors;

namespace ProductApi.Application.Products;

public record UpdateProductCommand(int Id, UpdateProductRequest Request) : IRequest<(bool Found, bool Ok, string? ErrorField, string? ErrorMessage)>;

public class UpdateProductCommandHandler(AppDbContext db) : IRequestHandler<UpdateProductCommand, (bool Found, bool Ok, string? ErrorField, string? ErrorMessage)>
{
    public async Task<(bool Found, bool Ok, string? ErrorField, string? ErrorMessage)> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (p == null) return (false, false, null, null);

        var dto = request.Request;
        // Uniqueness of SKU is validated via FluentValidation in pipeline.

        p.Name = dto.Name;
        p.Sku = dto.Sku;
        p.Price = dto.Price;
        await db.SaveChangesAsync(cancellationToken);
        return (true, true, null, null);
    }
}
