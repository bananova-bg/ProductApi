namespace ProductApi.Application.Abstractions;

// Abstraction for the current user context.
// Future: expose UserId, roles/claims and tenancy for authorization and auditing.
public interface ICurrentUser
{
    string? UserId { get; }
}
