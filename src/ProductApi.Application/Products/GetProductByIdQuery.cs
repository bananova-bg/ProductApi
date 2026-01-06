using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductApi.Contracts.Products.Responses;
using ProductApi.Persistence.Db;

namespace ProductApi.Application.Products;

public record GetProductByIdQuery(int Id) : IRequest<ProductResponse?>;

public class GetProductByIdQueryHandler(AppDbContext db) : IRequestHandler<GetProductByIdQuery, ProductResponse?>
{
    public async Task<ProductResponse?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        return p == null ? null : new ProductResponse(p.Id, p.Name, p.Sku, p.Price, p.IsActive, p.CreatedAt);
    }
}
