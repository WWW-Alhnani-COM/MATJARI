namespace Matjari.Domain.Catalog;

/// <summary>
/// Persisted proof that the merchant reviewed a snapshot of the current storefront configuration.
/// Any subsequent setup change changes the fingerprint and invalidates this preview for publication.
/// </summary>
public sealed class StorePreviewSession
{
    private StorePreviewSession() { }

    private StorePreviewSession(
        Guid id, Guid storeId, string configurationFingerprint,
        DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        Id = id;
        StoreId = storeId;
        ConfigurationFingerprint = configurationFingerprint;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
    }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string ConfigurationFingerprint { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }

    public static StorePreviewSession Create(
        Guid id, Guid storeId, string configurationFingerprint,
        DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("Preview identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        if (configurationFingerprint is null ||
            configurationFingerprint.Length != 64 ||
            configurationFingerprint.Any(character => !Uri.IsHexDigit(character)))
            throw new ArgumentException("Preview fingerprint must be a 64-character hexadecimal SHA-256 value.", nameof(configurationFingerprint));
        if (expiresAt <= createdAt)
            throw new ArgumentOutOfRangeException(nameof(expiresAt), "Preview expiry must be after its creation time.");
        return new StorePreviewSession(id, storeId, configurationFingerprint.ToLowerInvariant(), createdAt, expiresAt);
    }

    public bool Matches(string fingerprint, DateTimeOffset now) =>
        ExpiresAt > now && string.Equals(ConfigurationFingerprint, fingerprint, StringComparison.Ordinal);
}
