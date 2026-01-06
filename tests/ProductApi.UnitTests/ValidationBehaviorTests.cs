using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using MediatR;
using ProductApi.Application.Behaviors;
using ProductApi.Application.Products;
using ProductApi.Application.Products.Validators;
using ProductApi.Contracts.Products.Requests;
using Xunit;

namespace ProductApi.UnitTests;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task Throws_ValidationException_On_Invalid_Request()
    {
        var validators = new IValidator<CreateProductCommand>[] { new CreateProductCommandValidator() };
        var behavior = new ValidationBehavior<CreateProductCommand, int>(validators);
        var invalid = new CreateProductCommand(new CreateProductRequest());

        var act = async () => await behavior.Handle(invalid, () => Task.FromResult(42), CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task Passes_Valid_Request_To_Next()
    {
        var validators = new IValidator<CreateProductCommand>[] { new CreateProductCommandValidator() };
        var behavior = new ValidationBehavior<CreateProductCommand, string>(validators);
        var valid = new CreateProductCommand(new CreateProductRequest { Name = "A", Sku = "B", Price = 1 });

        var called = false;
        Task<string> Next() { called = true; return Task.FromResult("OK"); }

        var res = await behavior.Handle(valid, Next, CancellationToken.None);
        called.Should().BeTrue();
        res.Should().Be("OK");
    }
}
