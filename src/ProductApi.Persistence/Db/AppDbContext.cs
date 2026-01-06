using Microsoft.EntityFrameworkCore;
using ProductApi.Persistence.Entities;

namespace ProductApi.Persistence.Db;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
