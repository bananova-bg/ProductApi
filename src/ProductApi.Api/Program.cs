using ProductApi.Api.Middleware;
using ProductApi.Application;
using ProductApi.Infrastructure;
using ProductApi.Persistence;
using ProductApi.Persistence.Db;
using ProductApi.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
// OpenTelemetry is optional; enable when package is referenced.

namespace ProductApi.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Application services (MediatR + pipeline behaviors)
        builder.Services.AddApplication();

        // Persistence and Infrastructure
        builder.Services.AddPersistence(builder.Configuration);

        // Infrastructure services (time provider, cache/message placeholders, etc.)
        builder.Services.AddInfrastructure();

        // CORS for local frontend use
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Migrate DB on startup + optional seed data
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.EnsureCreatedAsync();
            var shouldSeed = string.Equals(app.Configuration["SEED_DATA"], "true", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(app.Configuration["SeedData"], "true", StringComparison.OrdinalIgnoreCase);
            if (shouldSeed && !await db.Products.AnyAsync())
            {
                db.Products.AddRange(
                    new Product { Name = "Notebook", Sku = "NB-100", Price = 12.99m, IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Product { Name = "Pen", Sku = "PN-200", Price = 1.49m, IsActive = true, CreatedAt = DateTime.UtcNow },
                    new Product { Name = "Backpack", Sku = "BP-300", Price = 39.90m, IsActive = true, CreatedAt = DateTime.UtcNow }
                );
                await db.SaveChangesAsync();
            }
        }

        // In containers or certain local setups, HTTPS redirection can be disabled via env var DISABLE_HTTPS_REDIRECT=true
        var disableHttpsRedirect = string.Equals(app.Configuration["DISABLE_HTTPS_REDIRECT"], "true", StringComparison.OrdinalIgnoreCase);
        if (!disableHttpsRedirect)
        {
            app.UseHttpsRedirection();
        }

        app.UseCors();

        // Correlation ID should be as early as possible
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<ErrorHandlingMiddleware>();

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}