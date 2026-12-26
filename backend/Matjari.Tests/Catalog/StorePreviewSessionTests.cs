using Matjari.Domain.Catalog;
using Xunit;

namespace Matjari.Tests.Catalog;

public sealed class StorePreviewSessionTests
{
    private static readonly DateTimeOffset CreatedAt = DateTimeOffset.Parse("2026-12-26T00:00:00Z");
    private const string Fingerprint = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";

    [Fact]
    public void CreateNormalizesFingerprintAndAcceptsValidExpiry()
    {
        var session = StorePreviewSession.Create(
            Guid.NewGuid(), Guid.NewGuid(), Fingerprint.ToUpperInvariant(),
            CreatedAt, CreatedAt.AddHours(24));

        Assert.Equal(Fingerprint, session.ConfigurationFingerprint);
        Assert.True(session.Matches(Fingerprint, CreatedAt.AddHours(1)));
    }

    [Fact]
    public void CreateRejectsMalformedFingerprint()
    {
        Assert.Throws<ArgumentException>(() => StorePreviewSession.Create(
            Guid.NewGuid(), Guid.NewGuid(), "not-a-sha256",
            CreatedAt, CreatedAt.AddHours(24)));
    }

    [Fact]
    public void ChangedStoreConfigurationFingerprintInvalidatesPreview()
    {
        var session = StorePreviewSession.Create(
            Guid.NewGuid(), Guid.NewGuid(), Fingerprint,
            CreatedAt, CreatedAt.AddHours(24));

        Assert.False(session.Matches(new string('b', 64), CreatedAt.AddHours(1)));
    }

    [Fact]
    public void PreviewExpiresAtItsExpiryTime()
    {
        var session = StorePreviewSession.Create(
            Guid.NewGuid(), Guid.NewGuid(), Fingerprint,
            CreatedAt, CreatedAt.AddHours(24));

        Assert.False(session.Matches(Fingerprint, CreatedAt.AddHours(24)));
    }
}
