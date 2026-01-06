using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using ProductApi.Application.Products;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Persistence.Db;
using ProductApi.Persistence.Entities;
using FluentValidation;
using Xunit;

namespace ProductApi.UnitTests;

// A small set of integration-style tests using SQLite in-memory to get relational behavior realism.
public class SqliteIntegrationTests
{
    private static AppDbContext CreateSqliteInMemoryContext()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conn)
            .Options;
        var ctx = new AppDbContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public async Task CreateProduct_Sqlite_InMemory_Works_EndToEnd()
    {
        await using var db = CreateSqliteInMemoryContext();
        var handler = new CreateProductCommandHandler(db);

        var result = await handler.Handle(new CreateProductCommand(new CreateProductRequest
        {
            Name = "Product-1",
            Sku = "SKU-100",
            Price = 9.99m
        }), CancellationToken.None);

        result.Ok.Should().BeTrue();
        result.Result.Should().NotBeNull();
        (await db.Products.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task CreateProduct_Sqlite_InMemory_Rejects_Duplicate_Sku_Via_Handler_Check()
    {
        await using var db = CreateSqliteInMemoryContext();
        db.Products.Add(new Product { Name = "P1", Sku = "DUP", Price = 1m, IsActive = true, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var validator = new ProductApi.Application.Products.Validators.CreateProductCommandValidator(db);
        var act = async () => await validator.ValidateAndThrowAsync(new CreateProductCommand(new CreateProductRequest
        {
            Name = "P2",
            Sku = "DUP",
            Price = 2m
        }), CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.PropertyName.EndsWith(nameof(CreateProductRequest.Sku))));
    }

    [Fact]
    public async Task UpdateProduct_Sqlite_InMemory_Rejects_Duplicate_Sku_On_Other_Row()
    {
        await using var db = CreateSqliteInMemoryContext();
        var p1 = new Product { Name = "P1", Sku = "A", Price = 1m, IsActive = true, CreatedAt = DateTime.UtcNow };
        var p2 = new Product { Name = "P2", Sku = "B", Price = 2m, IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Products.AddRange(p1, p2);
        await db.SaveChangesAsync();

        var validator = new ProductApi.Application.Products.Validators.UpdateProductCommandValidator(db);
        var act = async () => await validator.ValidateAndThrowAsync(new UpdateProductCommand(p2.Id, new UpdateProductRequest
        {
            Name = "P2",
            Sku = "A",
            Price = 2m
        }), CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.PropertyName.EndsWith(nameof(UpdateProductRequest.Sku))));
    }
}
