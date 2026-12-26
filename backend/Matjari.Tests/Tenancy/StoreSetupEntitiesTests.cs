using Matjari.Domain.Identity;
using Xunit;

namespace Matjari.Tests.Tenancy;

public sealed class StoreSetupEntitiesTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-12-26T00:00:00Z");

    [Fact]
    public void ContactMethodNormalizesTypeAndPreservesCustomerChannel()
    {
        var method = StoreContactMethod.Create(
            Guid.NewGuid(), Guid.NewGuid(), " WhatsApp ", "خدمة العملاء",
            "+967 777 123 456", 0, true, Now);

        Assert.Equal("whatsapp", method.MethodType);
        Assert.Equal("+967 777 123 456", method.Value);
        Assert.True(method.IsPrimary);
        Assert.True(method.IsActive);
    }

    [Fact]
    public void ContactMethodRejectsInvalidEmail()
    {
        Assert.Throws<ArgumentException>(() => StoreContactMethod.Create(
            Guid.NewGuid(), Guid.NewGuid(), "email", "Support", "not-an-email", 0, false, Now));
    }

    [Fact]
    public void ContactMethodRequiresHttpsOrHttpForSocialProfiles()
    {
        Assert.Throws<ArgumentException>(() => StoreContactMethod.Create(
            Guid.NewGuid(), Guid.NewGuid(), "instagram", "Instagram", "@matjari", 0, false, Now));
    }

    [Fact]
    public void DeactivatedPrimaryContactIsNoLongerPrimary()
    {
        var method = StoreContactMethod.Create(
            Guid.NewGuid(), Guid.NewGuid(), "phone", "Phone", "+967777123456", 0, true, Now);

        method.Deactivate(Now.AddMinutes(1));

        Assert.False(method.IsActive);
        Assert.False(method.IsPrimary);
    }

    [Fact]
    public void DeliveryRegionNormalizesKeyAndValidatesEstimate()
    {
        var region = StoreDeliveryRegion.Create(
            Guid.NewGuid(), Guid.NewGuid(), "TAIZ-CITY", "تعز", 500m, "yer", 1, 3, Now);

        Assert.Equal("taiz-city", region.RegionKey);
        Assert.Equal("YER", region.Currency);
        Assert.Equal(500m, region.Fee);
        Assert.Equal((short)1, region.MinDays);
        Assert.Equal((short)3, region.MaxDays);
    }

    [Fact]
    public void DeliveryRegionRejectsMaximumDaysBelowMinimum()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StoreDeliveryRegion.Create(
            Guid.NewGuid(), Guid.NewGuid(), "taiz-city", "تعز", 500m, "YER", 4, 2, Now));
    }
}
