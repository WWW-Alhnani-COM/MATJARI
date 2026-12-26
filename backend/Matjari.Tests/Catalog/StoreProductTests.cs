using Matjari.Domain.Commerce;
using Xunit;

namespace Matjari.Tests.Catalog;

public sealed class StoreProductTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-12-26T00:00:00Z");

    [Fact]
    public void CreateNormalizesProductAndPreservesDynamicAttributes()
    {
        var product = StoreProduct.Create(
            Guid.NewGuid(), Guid.NewGuid(), "  TEST-PRODUCT ", "  Test Product  ",
            " Description ", 125.50m, 150m, "yer", " SKU-1 ",
            "{\"size\":\"large\",\"color\":\"black\"}", "active", Now);

        Assert.Equal("test-product", product.Slug);
        Assert.Equal("Test Product", product.Name);
        Assert.Equal("Description", product.Description);
        Assert.Equal("YER", product.Currency);
        Assert.Equal("SKU-1", product.Sku);
        Assert.Equal("active", product.Status);
        Assert.Contains("\"size\"", product.AttributesJson);
    }

    [Fact]
    public void CreateRejectsInvalidPriceComparison()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StoreProduct.Create(
            Guid.NewGuid(), Guid.NewGuid(), "test-product", "Test Product",
            null, 150m, 120m, "YER", null, "{}", "draft", Now));
    }

    [Fact]
    public void CreateRejectsNonObjectDynamicAttributes()
    {
        var exception = Assert.Throws<ArgumentException>(() => StoreProduct.Create(
            Guid.NewGuid(), Guid.NewGuid(), "test-product", "Test Product",
            null, 150m, null, "YER", null, "[1,2,3]", "draft", Now));

        Assert.Contains("JSON object", exception.Message);
    }

    [Fact]
    public void ArchivedProductCannotBeActivatedAgain()
    {
        var product = StoreProduct.Create(
            Guid.NewGuid(), Guid.NewGuid(), "test-product", "Test Product",
            null, 150m, null, "YER", null, "{}", "active", Now);

        product.Archive(Now.AddMinutes(1));

        Assert.Throws<InvalidOperationException>(() => product.Activate(Now.AddMinutes(2)));
        Assert.Equal("archived", product.Status);
    }
}
