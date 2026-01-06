using System.Linq;
using FluentAssertions;
using FluentValidation;
using ProductApi.Application.Products;
using ProductApi.Application.Products.Validators;
using ProductApi.Contracts.Products.Requests;
using Xunit;

namespace ProductApi.UnitTests;

public class ValidatorsTests
{
    [Fact]
    public void CreateProduct_Valid()
    {
        var v = new CreateProductCommandValidator();
        var result = v.Validate(new CreateProductCommand(new CreateProductRequest
        {
            Name = "Ok",
            Sku = "SKU-1",
            Price = 10m
        }));
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void CreateProduct_Name_Required(string name)
    {
        var v = new CreateProductCommandValidator();
        var cmd = new CreateProductCommand(new CreateProductRequest { Name = name, Sku = "A", Price = 0 });
        var res = v.Validate(cmd);
        res.Errors.Should().Contain(e => e.PropertyName == "Request.Name");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UpdateProduct_Id_MustBeGreaterThanZero(int id)
    {
        var v = new UpdateProductCommandValidator();
        var cmd = new UpdateProductCommand(id, new UpdateProductRequest { Name = "N", Sku = "S", Price = 1 });
        var res = v.Validate(cmd);
        res.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Fact]
    public void GetById_MustBeGreaterThanZero()
    {
        var v = new GetProductByIdQueryValidator();
        var r1 = new GetProductByIdQueryValidator().Validate(new GetProductByIdQuery(0));
        r1.Errors.Should().Contain(e => e.PropertyName == "Id");
        var r2 = new GetProductByIdQueryValidator().Validate(new GetProductByIdQuery(-1));
        r2.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void DeactivateProduct_Id_MustBeGreaterThanZero(int id)
    {
        var v = new DeactivateProductCommandValidator();
        var res = v.Validate(new DeactivateProductCommand(id));
        res.Errors.Should().Contain(e => e.PropertyName == "Id");
    }

    [Fact]
    public void CreateProduct_Boundaries()
    {
        var v = new CreateProductCommandValidator();
        var longName = new string('a', 201);
        var longSku = new string('b', 65);
        var rName = v.Validate(new CreateProductCommand(new CreateProductRequest { Name = longName, Sku = "S", Price = 1 }));
        rName.Errors.Should().Contain(e => e.PropertyName == "Request.Name");
        var rSku = v.Validate(new CreateProductCommand(new CreateProductRequest { Name = "N", Sku = longSku, Price = 1 }));
        rSku.Errors.Should().Contain(e => e.PropertyName == "Request.Sku");
        var rPriceLow = v.Validate(new CreateProductCommand(new CreateProductRequest { Name = "N", Sku = "S", Price = -1 }));
        rPriceLow.Errors.Should().Contain(e => e.PropertyName == "Request.Price");
        var rPriceHigh = v.Validate(new CreateProductCommand(new CreateProductRequest { Name = "N", Sku = "S", Price = 1_000_000_001 }));
        rPriceHigh.Errors.Should().Contain(e => e.PropertyName == "Request.Price");
    }

    [Fact]
    public void UpdateProduct_Valid()
    {
        var v = new UpdateProductCommandValidator();
        var res = v.Validate(new UpdateProductCommand(1, new UpdateProductRequest { Name = "N", Sku = "S", Price = 1 }));
        res.IsValid.Should().BeTrue();
    }

    [Fact]
    public void GetProductById_Valid()
    {
        var v = new GetProductByIdQueryValidator();
        var res = v.Validate(new GetProductByIdQuery(1));
        res.IsValid.Should().BeTrue();
    }

    [Fact]
    public void DeactivateProduct_Valid()
    {
        var v = new DeactivateProductCommandValidator();
        var res = v.Validate(new DeactivateProductCommand(1));
        res.IsValid.Should().BeTrue();
    }
}
