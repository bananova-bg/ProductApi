namespace ProductApi.Application.Abstractions;

// Abstraction for time provider. Useful for testing and for future features like auditing.
public interface IDateTime
{
    DateTime UtcNow { get; }
}
