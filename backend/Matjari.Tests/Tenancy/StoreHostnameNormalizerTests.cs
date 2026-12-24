using Matjari.Application.Tenancy;
using Xunit;
namespace Matjari.Tests.Tenancy;
public sealed class StoreHostnameNormalizerTests
{
    [Theory]
    [InlineData("SHOP.Example.test", "shop.example.test")]
    [InlineData("shop.example.test.", "shop.example.test")]
    [InlineData("bücher.example", "xn--bcher-kva.example")]
    public void NormalizesDnsHostnames(string input, string expected)
    {
        Assert.True(StoreHostnameNormalizer.TryNormalize(input, out var normalized));
        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("https://shop.example.test")]
    [InlineData("shop.example.test:443")]
    [InlineData("127.0.0.1")]
    [InlineData("shop..example.test")]
    [InlineData("-shop.example.test")]
    [InlineData("shop-.example.test")]
    [InlineData("shop.example.test/other")]
    public void RejectsInvalidOrNonDnsHosts(string input)
    {
        Assert.False(StoreHostnameNormalizer.TryNormalize(input, out var normalized));
        Assert.Equal(string.Empty, normalized);
    }
}
