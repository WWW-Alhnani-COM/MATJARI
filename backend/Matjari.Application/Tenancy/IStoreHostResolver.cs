namespace Matjari.Application.Tenancy;
/// <summary>Resolves a request host only when it belongs to a verified and TLS-active store domain.</summary>
public interface IStoreHostResolver
{
    Task<Guid?> ResolveStoreIdAsync(string? host, CancellationToken cancellationToken = default);
}
