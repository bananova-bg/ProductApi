namespace ProductApi.Application.Abstractions;

// Unit of Work abstraction to coordinate transactions across repositories.
// Future: Wrap EF Core DbContext transaction and expose SaveChangesAsync.
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
