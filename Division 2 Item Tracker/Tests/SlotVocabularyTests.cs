using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Tests;

public sealed class SlotVocabularyTests
{
    [Fact]
    public void GearSlotTryParse_KnownLabel_ReturnsTheSlot()
    {
        bool parsed = GearSlotVocabulary.TryParse("Chest", out GearSlot slot);

        Assert.True(parsed);
        Assert.Equal(GearSlot.Chest, slot);
    }

    [Fact]
    public void GearSlotTryParse_MixedCaseLabel_ReturnsTheSlot()
    {
        bool parsed = GearSlotVocabulary.TryParse("kNeEpAdS", out GearSlot slot);

        Assert.True(parsed);
        Assert.Equal(GearSlot.Kneepads, slot);
    }

    [Fact]
    public void GearSlotTryParse_UnknownText_ReturnsFalse()
    {
        bool parsed = GearSlotVocabulary.TryParse("Crossbow", out _);

        Assert.False(parsed);
    }

    [Fact]
    public void GearSlotLabel_KnownSlot_ReturnsTheCanonicalLabel()
    {
        Assert.Equal("Backpack", GearSlotVocabulary.Label(GearSlot.Backpack));
    }

    [Fact]
    public void GearSlotVocabulary_All_KeepsCanonicalOrder()
    {
        Assert.Equal(
            [GearSlot.Mask, GearSlot.Backpack, GearSlot.Chest, GearSlot.Gloves, GearSlot.Holster, GearSlot.Kneepads],
            GearSlotVocabulary.All.Select(entry => entry.Value));
    }

    [Fact]
    public void WeaponTypeTryParse_KnownLabel_ReturnsTheType()
    {
        bool parsed = WeaponTypeVocabulary.TryParse("Assault Rifle", out WeaponType type);

        Assert.True(parsed);
        Assert.Equal(WeaponType.AssaultRifle, type);
    }

    [Fact]
    public void WeaponTypeTryParse_MixedCaseLabel_ReturnsTheType()
    {
        bool parsed = WeaponTypeVocabulary.TryParse("mArKsMaN rIfLe", out WeaponType type);

        Assert.True(parsed);
        Assert.Equal(WeaponType.MarksmanRifle, type);
    }

    [Fact]
    public void WeaponTypeTryParse_UnknownText_ReturnsFalse()
    {
        bool parsed = WeaponTypeVocabulary.TryParse("Crossbow", out _);

        Assert.False(parsed);
    }

    [Fact]
    public void WeaponTypeLabel_ShortEnumNames_ReturnTheSourceLabels()
    {
        Assert.Equal("SMG", WeaponTypeVocabulary.Label(WeaponType.SubmachineGun));
        Assert.Equal("LMG", WeaponTypeVocabulary.Label(WeaponType.LightMachineGun));
        Assert.Equal("Marksman Rifle", WeaponTypeVocabulary.Label(WeaponType.MarksmanRifle));
    }

    [Fact]
    public void WeaponTypeVocabulary_All_KeepsCanonicalOrder()
    {
        Assert.Equal(
            [
                WeaponType.LightMachineGun,
                WeaponType.AssaultRifle,
                WeaponType.SubmachineGun,
                WeaponType.Shotgun,
                WeaponType.MarksmanRifle,
                WeaponType.Rifle,
                WeaponType.Pistol
            ],
            WeaponTypeVocabulary.All.Select(entry => entry.Value));
    }

    [Fact]
    public void GearSlotVocabulary_Rank_FollowsCanonicalOrder()
    {
        Assert.Equal(0, GearSlotVocabulary.Rank(GearSlot.Mask));
        Assert.Equal(5, GearSlotVocabulary.Rank(GearSlot.Kneepads));
    }

    [Fact]
    public void WeaponTypeVocabulary_Rank_FollowsCanonicalOrder()
    {
        Assert.Equal(0, WeaponTypeVocabulary.Rank(WeaponType.LightMachineGun));
        Assert.Equal(6, WeaponTypeVocabulary.Rank(WeaponType.Pistol));
    }
}
