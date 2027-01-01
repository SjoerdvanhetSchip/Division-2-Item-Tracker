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
    public void ItemEditorLocalizer_ResolvesConditionalFieldsAndValidationTexts()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddLocalization(options => options.ResourcesPath = "Resources")
            .BuildServiceProvider();

        IStringLocalizer<ItemEditor> localizer = provider.GetRequiredService<IStringLocalizer<ItemEditor>>();

        Assert.Equal("Gear slot", localizer["GearSlot"].Value);
        Assert.Equal("Weapon type", localizer["WeaponType"].Value);
        Assert.Equal("Raw slot", localizer["Slot"].Value);
        Assert.Equal("Filled from the selected classification; you can edit it.", localizer["SlotHint"].Value);
        Assert.Equal("Enter an item name.", localizer["NameRequired"].Value);
        Assert.Equal("Choose a gear slot.", localizer["GearSlotRequired"].Value);
        Assert.Equal("Choose a weapon type.", localizer["WeaponTypeRequired"].Value);
        Assert.Equal("Enter a raw slot.", localizer["RawSlotRequired"].Value);
        Assert.Equal("A weapon cannot have a gear slot.", localizer["WeaponCannotHaveGearSlot"].Value);
        Assert.Equal("Gear cannot have a weapon type.", localizer["GearCannotHaveWeaponType"].Value);
        Assert.Equal(
            "An item of another category cannot have a gear slot or weapon type.",
            localizer["OtherCannotHaveClassification"].Value);
        Assert.Equal("Brand / variant", localizer["Brand"].Value);
        Assert.Equal("Has perfect variant", localizer["HasPerfectVariant"].Value);
        Assert.Equal("Acquisition", localizer["Acquisition"].Value);
        Assert.Equal("Acquisition sources (2)", localizer["AcquisitionSources", 2].Value);
        Assert.Equal("Could not load catalog selections: error", localizer["CouldNotLoadLookups", "error"].Value);
        Assert.True(localizer["SourceUrl"].ResourceNotFound);
        Assert.True(localizer["BrandVariant"].ResourceNotFound);
        Assert.True(localizer["AcquisitionHint"].ResourceNotFound);
        Assert.True(localizer["AcquisitionMultiSelectHint"].ResourceNotFound);
        Assert.True(localizer["NewSource"].ResourceNotFound);
        Assert.True(localizer["NewSourceName"].ResourceNotFound);
        Assert.True(localizer["NewSourcePlaceholder"].ResourceNotFound);
        Assert.True(localizer["NewSourceRequired"].ResourceNotFound);
        Assert.True(localizer["DuplicateSource"].ResourceNotFound);
    }

    [Fact]
    public void AcquisitionPickerLocalizer_ResolvesThePickerTexts()
    {
        using ServiceProvider provider = new ServiceCollection()
            .AddLogging()
            .AddLocalization(options => options.ResourcesPath = "Resources")
            .BuildServiceProvider();

        IStringLocalizer<AcquisitionPicker> localizer = provider.GetRequiredService<IStringLocalizer<AcquisitionPicker>>();

        Assert.Equal("Acquisition sources", localizer["Title"].Value);
        Assert.Equal("Close", localizer["Close"].Value);
        Assert.Equal("Sources", localizer["Sources"].Value);
        Assert.Equal("Select multiple sources with Ctrl (Cmd on Mac).", localizer["MultiSelectHint"].Value);
        Assert.Equal("Staged new sources", localizer["StagedSources"].Value);
        Assert.Equal("New source name", localizer["NewSourceName"].Value);
        Assert.Equal("Source title", localizer["NewSourcePlaceholder"].Value);
        Assert.Equal("New source", localizer["NewSource"].Value);
        Assert.Equal("Enter a source name.", localizer["NewSourceRequired"].Value);
        Assert.Equal("Acquisition source 'Raid' already exists.", localizer["DuplicateSource", "Raid"].Value);
        Assert.Equal("Remove", localizer["Remove"].Value);
        Assert.Equal("Remove staged acquisition source 'Raid'", localizer["RemoveStaged", "Raid"].Value);
        Assert.Equal("OK", localizer["Ok"].Value);
        Assert.Equal("Cancel", localizer["Cancel"].Value);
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
