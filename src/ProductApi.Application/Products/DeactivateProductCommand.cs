using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductApi.Persistence.Db;

namespace ProductApi.Application.Products;

public record DeactivateProductCommand(int Id) : IRequest<bool>; // returns Found

public class DeactivateProductCommandHandler(AppDbContext db) : IRequestHandler<DeactivateProductCommand, bool>
{
    public async Task<bool> Handle(DeactivateProductCommand request, CancellationToken cancellationToken)
    {
        var p = await db.Products.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (p == null) return false;
        if (!p.IsActive) return true;
        p.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
