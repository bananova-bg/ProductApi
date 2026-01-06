using System;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductApi.Application;
using ProductApi.Application.Products;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Persistence.Db;
using Xunit;

namespace ProductApi.UnitTests;

public class MediatorPipelineTests
{
    [Fact]
    public async Task MediatorPipeline_Runs_Validators()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase("e2e"));
        var sp = services.BuildServiceProvider();
        var mediator = sp.GetRequiredService<IMediator>();

        var act = async () => await mediator.Send(new CreateProductCommand(new CreateProductRequest()));
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task MediatorPipeline_Passes_Valid_Command_And_Creates_Product()
    {
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase($"e2e-{Guid.NewGuid()}"));
        var sp = services.BuildServiceProvider();
        var mediator = sp.GetRequiredService<IMediator>();

        var result = await mediator.Send(new CreateProductCommand(new CreateProductRequest
        {
            Name = "P1",
            Sku = "S1",
            Price = 10m
        }));

        result.Ok.Should().BeTrue();
        result.Result.Should().NotBeNull();
        result.Result!.Sku.Should().Be("S1");
    }
}
