using Matjari.Infrastructure.Security;
using Xunit;
namespace Matjari.Tests.Security;
public sealed class PasswordHashServiceTests
{
    [Fact]
    public void HashesAreSaltedAndOnlyVerifyTheOriginalPassword()
    {
        var hasher = new PasswordHashService();
        var first = hasher.Hash("correct horse battery staple 2026");
        var second = hasher.Hash("correct horse battery staple 2026");
        Assert.NotEqual(first, second);
        Assert.True(hasher.Verify(first, "correct horse battery staple 2026"));
        Assert.False(hasher.Verify(first, "incorrect password"));
        Assert.False(hasher.Verify("not-a-valid-hash", "correct horse battery staple 2026"));
    }
}
