using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Pages;
using Division_2_Item_Tracker.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace Division_2_Item_Tracker.Tests;

public sealed class LocalizationTests
{
    [Fact]
    public void SharedResourceLocalizer_ResolvesTheEnglishAppName()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddLocalization(options => options.ResourcesPath = "Resources")
            .BuildServiceProvider();

        IStringLocalizer<SharedResource> localizer = provider.GetRequiredService<IStringLocalizer<SharedResource>>();

        Assert.Equal("Division 2 Item Tracker", localizer["AppName"].Value);
    }

    [Fact]
    public void SettingsLocalizer_ResolvesHiddenSourcesTexts()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddLocalization(options => options.ResourcesPath = "Resources")
            .BuildServiceProvider();

        IStringLocalizer<Settings> localizer = provider.GetRequiredService<IStringLocalizer<Settings>>();

        Assert.Equal("Hidden acquisition sources", localizer["HiddenAcquisitionSources"].Value);
        Assert.StartsWith("An item is hidden when every one of its acquisition sources",
            localizer["HiddenSourcesHint"].Value);
        Assert.Equal("Manage acquisition sources", localizer["ManageAcquisitionSources"].Value);
    }

    [Fact]
    public void AcquisitionSourcesDialogLocalizer_ResolvesTheDialogTexts()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddLocalization(options => options.ResourcesPath = "Resources")
            .BuildServiceProvider();

        IStringLocalizer<AcquisitionSourcesDialog> localizer =
            provider.GetRequiredService<IStringLocalizer<AcquisitionSourcesDialog>>();

        Assert.Equal("Manage acquisition sources", localizer["Title"].Value);
        Assert.Equal("Always available", localizer["AlwaysAvailable"].Value);
        Assert.Equal("Possible hidden", localizer["PossibleHidden"].Value);
        Assert.Equal("Hidden", localizer["Hidden"].Value);
        Assert.StartsWith(localizer["ToAlwaysAvailable"].Value, localizer["ToAlwaysAvailableLabel"].Value);
        Assert.StartsWith(localizer["ToPossibleHidden"].Value, localizer["ToPossibleFromAvailableLabel"].Value);
        Assert.StartsWith(localizer["ToHidden"].Value, localizer["ToHiddenLabel"].Value);
        Assert.StartsWith(localizer["ToPossibleHidden"].Value, localizer["ToPossibleFromHiddenLabel"].Value);
    }

    [Fact]
    public void ItemsLocalizer_CatalogRefreshed_ReportsPendingRemovalsToReview()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddLocalization(options => options.ResourcesPath = "Resources")
            .BuildServiceProvider();

        IStringLocalizer<Items> localizer = provider.GetRequiredService<IStringLocalizer<Items>>();

        Assert.Equal(
            "Catalog refreshed: 2 added, 3 updated, 4 pending removals to review. 264 items in total.",
            localizer["CatalogRefreshed", 2, 3, 4, "264 items"].Value);
    }

    [Fact]
    public void ParseVocabulary_EnglishDisplayLabels_KeepTheSourceSpellings()
    {
        Assert.All(GearSlotVocabulary.All, entry =>
        {
            Assert.Equal(entry.Label, DisplayText.GearSlot(entry.Value));
            Assert.True(GearSlotVocabulary.TryParse(entry.Label, out GearSlot parsed));
            Assert.Equal(entry.Value, parsed);
        });

        Assert.All(WeaponTypeVocabulary.All, entry =>
        {
            Assert.Equal(entry.Label, DisplayText.WeaponType(entry.Value));
            Assert.True(WeaponTypeVocabulary.TryParse(entry.Label, out WeaponType parsed));
            Assert.Equal(entry.Value, parsed);
        });
    }

    [Fact]
    public void DisplayLabels_EnglishResources_KeepTheCurrentWording()
    {
        Assert.Equal("Exotic", DisplayText.Rarity(ItemRarity.Exotic));
        Assert.Equal("Weapons", DisplayText.Category(ItemCategory.Weapon));
        Assert.Equal("Mask", DisplayText.GearSlot(GearSlot.Mask));
        Assert.Equal("Assault Rifle", DisplayText.WeaponType(WeaponType.AssaultRifle));
        Assert.Equal("Offensive", DisplayText.GearModGroup(GearModGroup.Offensive));
        Assert.Equal("Critical Hit Chance", DisplayText.GearModName("critical-hit-chance", "fallback"));
        Assert.Equal("armor", DisplayText.UnitSuffix(GearModUnit.Armor));
        Assert.Equal("Gear mods", DisplayText.Card("GearMods", "fallback"));
        Assert.Equal("average power", DisplayText.Detail("AveragePower", "fallback"));
    }
}
