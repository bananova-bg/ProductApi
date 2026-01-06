using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ProductApi.Application.Products;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Persistence.Db;
using ProductApi.Persistence.Entities;
using FluentValidation;
using ProductApi.Application.Products.Validators;
using Xunit;

namespace ProductApi.UnitTests;

public class ProductsHandlersTests
{
    private static AppDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateProduct_Should_Create_When_Sku_Unique()
    {
        await using var db = CreateContext(nameof(CreateProduct_Should_Create_When_Sku_Unique));
        var handler = new CreateProductCommandHandler(db);
        var cmd = new CreateProductCommand(new CreateProductRequest
        {
            Name = "Test",
            Sku = "SKU-1",
            Price = 10m
        });

        var result = await handler.Handle(cmd, CancellationToken.None);
        result.Ok.Should().BeTrue();
        result.Result!.Sku.Should().Be("SKU-1");
        (await db.Products.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task CreateProduct_Should_Fail_When_Sku_Duplicate()
    {
        await using var db = CreateContext(nameof(CreateProduct_Should_Fail_When_Sku_Duplicate));
        db.Products.Add(new Product { Name = "P1", Sku = "DUP", Price = 5m, IsActive = true, CreatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var handler = new CreateProductCommandHandler(db);
        var cmd = new CreateProductCommand(new CreateProductRequest { Name = "P2", Sku = "DUP", Price = 20m });
        var validator = new CreateProductCommandValidator(db);
        var act = async () => await validator.ValidateAndThrowAsync(cmd, CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.PropertyName.EndsWith(nameof(CreateProductRequest.Sku))));
    }

    [Fact]
    public async Task UpdateProduct_Should_Update_When_Sku_Unique()
    {
        await using var db = CreateContext(nameof(UpdateProduct_Should_Update_When_Sku_Unique));
        var p = new Product { Name = "P1", Sku = "A", Price = 5m, IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Products.Add(p);
        await db.SaveChangesAsync();

        var handler = new UpdateProductCommandHandler(db);
        var cmd = new UpdateProductCommand(p.Id, new UpdateProductRequest { Name = "P1-edit", Sku = "A", Price = 7m });
        var res = await handler.Handle(cmd, CancellationToken.None);

        res.Found.Should().BeTrue();
        res.Ok.Should().BeTrue();
        (await db.Products.FirstAsync()).Price.Should().Be(7m);
    }

    [Fact]
    public async Task UpdateProduct_Should_Reject_Duplicate_Sku()
    {
        await using var db = CreateContext(nameof(UpdateProduct_Should_Reject_Duplicate_Sku));
        var p1 = new Product { Name = "P1", Sku = "A", Price = 5m, IsActive = true, CreatedAt = DateTime.UtcNow };
        var p2 = new Product { Name = "P2", Sku = "B", Price = 6m, IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Products.AddRange(p1, p2);
        await db.SaveChangesAsync();

        var handler = new UpdateProductCommandHandler(db);
        var cmd = new UpdateProductCommand(p2.Id, new UpdateProductRequest { Name = "P2", Sku = "A", Price = 6m });
        var validator = new UpdateProductCommandValidator(db);
        var act = async () => await validator.ValidateAndThrowAsync(cmd, CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>()
            .Where(ex => ex.Errors.Any(e => e.PropertyName.EndsWith(nameof(UpdateProductRequest.Sku))));
    }

    [Fact]
    public async Task DeactivateProduct_Should_Set_Inactive()
    {
        await using var db = CreateContext(nameof(DeactivateProduct_Should_Set_Inactive));
        var p = new Product { Name = "P1", Sku = "A", Price = 5m, IsActive = true, CreatedAt = DateTime.UtcNow };
        db.Products.Add(p);
        await db.SaveChangesAsync();

        var handler = new DeactivateProductCommandHandler(db);
        var ok = await handler.Handle(new DeactivateProductCommand(p.Id), CancellationToken.None);

        ok.Should().BeTrue();
        (await db.Products.FirstAsync()).IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task ListProductsQuery_Should_Filter_OnlyActive()
    {
        await using var db = CreateContext(nameof(ListProductsQuery_Should_Filter_OnlyActive));
        db.Products.AddRange(
            new Product { Name = "A", Sku = "A", Price = 1m, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Name = "B", Sku = "B", Price = 2m, IsActive = false, CreatedAt = DateTime.UtcNow }
        );
        await db.SaveChangesAsync();

        var handler = new ListProductsQueryHandler(db);
        var all = await handler.Handle(new ListProductsQuery(false), CancellationToken.None);
        var onlyActive = await handler.Handle(new ListProductsQuery(true), CancellationToken.None);

        all.Should().HaveCount(2);
        onlyActive.Should().HaveCount(1);
        onlyActive.First().IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task GetProductByIdQuery_Should_Return_Null_When_NotFound()
    {
        await using var db = CreateContext(nameof(GetProductByIdQuery_Should_Return_Null_When_NotFound));
        var handler = new GetProductByIdQueryHandler(db);
        var res = await handler.Handle(new GetProductByIdQuery(123), CancellationToken.None);
        res.Should().BeNull();
    }
}
