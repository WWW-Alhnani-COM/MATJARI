using Matjari.Domain.Catalog;
using Xunit;

namespace Matjari.Tests.Catalog;

public sealed class StoreDesignVisualIdentityTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-12-26T00:00:00Z");

    private static StoreDesign CreateDesign() =>
        new(Guid.NewGuid(), Guid.NewGuid(), "fashion", "{\"overrides\":{}}", 1, Now);

    [Fact]
    public void SetVisualIdentityNormalizesColorsAndIncrementsVersion()
    {
        var design = CreateDesign();

        design.SetVisualIdentity("#d11a32", "#ffffff", "Cairo",
            "https://cdn.example.test/logo.png", null, Now.AddMinutes(1));

        Assert.Equal(2, design.Version);
        Assert.Contains("\"brandColor\":\"#D11A32\"", design.DesignConfigJson);
        Assert.Contains("\"accentColor\":\"#FFFFFF\"", design.DesignConfigJson);
        Assert.Contains("\"fontFamily\":\"Cairo\"", design.DesignConfigJson);
    }

    [Fact]
    public void SetVisualIdentityRejectsInvalidHexColor()
    {
        var design = CreateDesign();

        Assert.Throws<ArgumentException>(() => design.SetVisualIdentity(
            "red", "#FFFFFF", null, null, null, Now.AddMinutes(1)));
        Assert.Equal(1, design.Version);
    }

    [Fact]
    public void SetVisualIdentityRejectsUnsupportedFontFamily()
    {
        var design = CreateDesign();

        Assert.Throws<ArgumentException>(() => design.SetVisualIdentity(
            "#D11A32", "#FFFFFF", "Arial; color: red", null, null, Now.AddMinutes(1)));
    }

    [Fact]
    public void SetVisualIdentityRejectsNonHttpLogoUrl()
    {
        var design = CreateDesign();

        Assert.Throws<ArgumentException>(() => design.SetVisualIdentity(
            "#D11A32", "#FFFFFF", null, "javascript:alert(1)", null, Now.AddMinutes(1)));
    }
}
