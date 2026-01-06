using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductApi.Application.Products;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Contracts.Products.Responses;
using ProductApi.Persistence.Db;
using ProductApi.Persistence.Entities;
using Xunit;

namespace ProductApi.UnitTests;

public class ProductsEdgeCasesTests
{
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task UpdateProduct_SameSku_DifferentCase_IsAllowed()
    {
        await using var db = CreateContext(nameof(UpdateProduct_SameSku_DifferentCase_IsAllowed));
        var p = new Product { Name = "P1", Sku = "abc", Price = 5m, IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Products.Add(p);
        await db.SaveChangesAsync();

        var handler = new UpdateProductCommandHandler(db);
        var cmd = new UpdateProductCommand(p.Id, new UpdateProductRequest { Name = "P1", Sku = "ABC", Price = 5m });
        var res = await handler.Handle(cmd, CancellationToken.None);

        res.Found.Should().BeTrue();
        res.Ok.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateProduct_NotFound_Returns_FoundFalse()
    {
        await using var db = CreateContext(nameof(UpdateProduct_NotFound_Returns_FoundFalse));
        var handler = new UpdateProductCommandHandler(db);
        var cmd = new UpdateProductCommand(999, new UpdateProductRequest { Name = "N", Sku = "S", Price = 1 });
        var res = await handler.Handle(cmd, CancellationToken.None);
        res.Found.Should().BeFalse();
        res.Ok.Should().BeFalse();
    }

    [Fact]
    public async Task CreateProduct_Sets_CreatedAt_CloseToNow()
    {
        await using var db = CreateContext(nameof(CreateProduct_Sets_CreatedAt_CloseToNow));
        var handler = new CreateProductCommandHandler(db);
        var before = DateTime.UtcNow;
        var result = await handler.Handle(new CreateProductCommand(new CreateProductRequest { Name = "N", Sku = "S", Price = 1 }), CancellationToken.None);
        var after = DateTime.UtcNow;

        result.Ok.Should().BeTrue();
        result.Result.Should().NotBeNull();
        var created = result.Result!.CreatedAt;
        (created >= before && created <= after.AddSeconds(2)).Should().BeTrue();
    }

    [Fact]
    public async Task GetProductById_Found_Maps_Response_Correctly()
    {
        await using var db = CreateContext(nameof(GetProductById_Found_Maps_Response_Correctly));
        var p = new Product { Name = "N", Sku = "S", Price = 1m, IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Products.Add(p);
        await db.SaveChangesAsync();

        var handler = new GetProductByIdQueryHandler(db);
        ProductResponse? res = await handler.Handle(new GetProductByIdQuery(p.Id), CancellationToken.None);

        res.Should().NotBeNull();
        res!.Id.Should().Be(p.Id);
        res.Name.Should().Be(p.Name);
        res.Sku.Should().Be(p.Sku);
        res.Price.Should().Be(p.Price);
        res.IsActive.Should().Be(p.IsActive);
    }
}
