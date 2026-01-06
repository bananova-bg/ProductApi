using ProductApi.Application.Abstractions;

namespace ProductApi.Infrastructure.Clock;

// System-based time provider. In tests, this can be replaced with a fake.
public class SystemDateTimeProvider : IDateTime
{
    public DateTime UtcNow => DateTime.UtcNow;
}
