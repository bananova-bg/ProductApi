using System;
using System.Net;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using ProductApi.Api.Middleware;
using Xunit;

namespace ProductApi.UnitTests;

public class ErrorHandlingMiddlewareTests
{
    [Fact]
    public async Task ValidationException_Produces_ProblemDetails_400()
    {
        var http = new DefaultHttpContext();
        http.Response.Body = new MemoryStream();
        var mw = new ErrorHandlingMiddleware(_ =>
        {
            var failures = new[] { new FluentValidation.Results.ValidationFailure("Request.Sku", "Invalid") };
            throw new ValidationException(failures);
        }, new NullLogger<ErrorHandlingMiddleware>());

        await mw.Invoke(http);

        http.Response.StatusCode.Should().Be((int)HttpStatusCode.BadRequest);
        http.Response.ContentType.Should().Be("application/problem+json");

        http.Response.Body.Position = 0;
        using var reader = new StreamReader(http.Response.Body);
        var body = await reader.ReadToEndAsync();
        body.Should().NotBeNullOrWhiteSpace();
        using var doc = JsonDocument.Parse(body);
        doc.RootElement.TryGetProperty("errors", out var errors).Should().BeTrue();
        errors.TryGetProperty("Request.Sku", out _).Should().BeTrue();
        // Ensure traceId is present (value not asserted)
        doc.RootElement.TryGetProperty("traceId", out var traceIdProp).Should().BeTrue();
        traceIdProp.GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task UnknownException_Produces_ProblemDetails_500()
    {
        var http = new DefaultHttpContext();
        http.Response.Body = new MemoryStream();
        var mw = new ErrorHandlingMiddleware(_ => throw new InvalidOperationException("boom"), new NullLogger<ErrorHandlingMiddleware>());
        await mw.Invoke(http);
        http.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
        http.Response.ContentType.Should().Be("application/problem+json");
        http.Response.Body.Position = 0;
        using var reader = new StreamReader(http.Response.Body);
        var body = await reader.ReadToEndAsync();
        body.Should().NotBeNullOrWhiteSpace();
        using var doc = JsonDocument.Parse(body);
        doc.RootElement.TryGetProperty("traceId", out var traceIdProp).Should().BeTrue();
        traceIdProp.GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task PassThrough_NoException_Does_Not_Alter_Response()
    {
        var http = new DefaultHttpContext();
        http.Response.Body = new MemoryStream();

        var mw = new ErrorHandlingMiddleware(async ctx =>
        {
            ctx.Response.StatusCode = (int)HttpStatusCode.OK;
            await ctx.Response.WriteAsync("ok");
        }, new NullLogger<ErrorHandlingMiddleware>());

        await mw.Invoke(http);

        http.Response.StatusCode.Should().Be((int)HttpStatusCode.OK);
        http.Response.ContentType.Should().BeNull();
        http.Response.Body.Position = 0;
        using var reader = new StreamReader(http.Response.Body);
        var body = await reader.ReadToEndAsync();
        body.Should().Be("ok");
    }
}
