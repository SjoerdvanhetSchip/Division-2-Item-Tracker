using System.Text.Json;
using System.Text.RegularExpressions;
using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>
/// Reads the JSON atlas a ProtoTrack wiki page renders from into catalog entries. The page carries
/// identity and classification, while the atlas carries the talents, attributes, mods, and sources.
/// </summary>
public static partial class ProtoTrackItemParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Parses the items of one atlas. Items without an id or a name are skipped, so one changed
    /// record does not discard the rest of the atlas.
    /// </summary>
    /// <param name="atlasJson">Full JSON of the atlas.</param>
    /// <param name="pageUrl">Address the page was read from; used to build per-item source links.</param>
    /// <param name="atlasName">The page's <c>data-atlas</c> value; identifies the rarity family.</param>
    /// <exception cref="InvalidDataException">The atlas is not readable JSON.</exception>
    public static IReadOnlyList<CatalogEntry> Parse(string atlasJson, Uri pageUrl, string? atlasName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(atlasJson);
        ArgumentNullException.ThrowIfNull(pageUrl);

        AtlasDocument? document;
        try
        {
            document = JsonSerializer.Deserialize<AtlasDocument>(atlasJson, JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                $"Could not read the ProtoTrack catalog for {pageUrl}: {exception.Message}",
                exception);
        }

        if (document is null)
        {
            throw new InvalidDataException(
                $"Could not read the ProtoTrack catalog for {pageUrl}: the atlas is empty.");
        }

        ItemRarity rarity = ReadRarity(atlasName, pageUrl);
        List<CatalogEntry> entries = new List<CatalogEntry>();

        foreach (AtlasItem item in document.Items ?? [])
        {
            string sourceId = Clean(item.Id);
            string name = Clean(item.Name);
            if (sourceId.Length == 0 || name.Length == 0)
            {
                continue;
            }

            ItemCategory category = ReadCategory(item.Kind);
            string slotText = Clean(item.Category);
            (string? slot, GearSlot? gearSlot, WeaponType? weaponType) = ClassifySlot(category, slotText);
            (string Name, string Description) talent = ReadTalent(item.Talents);

            entries.Add(new CatalogEntry(
                SourceId: sourceId,
                Name: name,
                Rarity: rarity,
                Category: category,
                Slot: slot,
                GearSlot: gearSlot,
                WeaponType: weaponType,
                BrandOrVariant: ReadBrandOrVariant(item, category),
                TalentName: talent.Name,
                TalentDescription: talent.Description,
                Attributes: ReadAttributes(item.Attributes, item.Mods),
                Acquisition: ReadAcquisition(item.Sources),
                SourceUrl: $"{pageUrl.GetLeftPart(UriPartial.Path)}#item={sourceId}"));
        }

        return entries;
    }

    private static ItemRarity ReadRarity(string? atlasName, Uri pageUrl)
    {
        string name = atlasName ?? string.Empty;
        return name.Contains("exotic", StringComparison.OrdinalIgnoreCase)
               || pageUrl.AbsolutePath.Contains("exotic", StringComparison.OrdinalIgnoreCase)
            ? ItemRarity.Exotic
            : ItemRarity.Named;
    }

    private static ItemCategory ReadCategory(string? kind) => kind?.Trim().ToLowerInvariant() switch
    {
        "weapon" => ItemCategory.Weapon,
        "gear" => ItemCategory.Gear,
        _ => ItemCategory.Other
    };

    /// <summary>
    /// Classifies the atlas category text within the entry's category. The canonical label replaces
    /// a recognized text; an unknown text, or one from the other category, stays verbatim without a
    /// type. Other entries never carry a type.
    /// </summary>
    private static (string Slot, GearSlot? GearSlot, WeaponType? WeaponType) ClassifySlot(
        ItemCategory category,
        string slotText)
    {
        if (category == ItemCategory.Gear && GearSlotVocabulary.TryParse(slotText, out GearSlot gearSlot))
        {
            return (GearSlotVocabulary.Label(gearSlot), gearSlot, null);
        }

        if (category == ItemCategory.Weapon && WeaponTypeVocabulary.TryParse(slotText, out WeaponType weaponType))
        {
            return (WeaponTypeVocabulary.Label(weaponType), null, weaponType);
        }

        return (slotText, null, null);
    }

    private static string ReadBrandOrVariant(AtlasItem item, ItemCategory category) =>
        category == ItemCategory.Gear ? Clean(item.Brand) : Clean(item.Model);

    /// <summary>
    /// Picks the item's own talent. A named item nests the standard talent it upgrades from inside
    /// the first entry; that nested talent must not win.
    /// </summary>
    private static (string Name, string Description) ReadTalent(List<AtlasTalent>? talents)
    {
        AtlasTalent? talent = (talents ?? []).FirstOrDefault();
        return talent is null
            ? (string.Empty, string.Empty)
            : (Clean(talent.Name), Clean(talent.Text));
    }

    /// <summary>
    /// Builds the attribute summary: core, fixed, and named bonuses contribute their names, each
    /// random group contributes one marker, and fixed mod bonuses contribute their display value
    /// followed by the bonus name. Duplicates are dropped because the atlas repeats groups.
    /// </summary>
    private static string ReadAttributes(List<AtlasAttribute>? attributes, List<AtlasMod>? mods)
    {
        List<string> values = new List<string>();

        foreach (AtlasAttribute attribute in attributes ?? [])
        {
            if (attribute.RandomType)
            {
                values.Add("Random Attribute");
                continue;
            }

            values.AddRange((attribute.Bonuses ?? [])
                .Select(bonus => Clean(bonus.Name))
                .Where(name => name.Length > 0));
        }

        foreach (AtlasMod mod in mods ?? [])
        {
            foreach (AtlasBonus bonus in mod.Attached?.Bonuses ?? [])
            {
                string name = Clean(bonus.Name);
                if (name.Length == 0)
                {
                    continue;
                }

                string display = Clean(bonus.Display).TrimStart('+');
                values.Add(display.Length > 0 ? $"{display} {name}" : name);
            }
        }

        return string.Join(" · ", values
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase));
    }

    private static string ReadAcquisition(List<AtlasSource>? sources) =>
        string.Join(" · ", (sources ?? [])
            .Select(source => Clean(source.Title))
            .Where(title => title.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase));

    private static string Clean(string? text) =>
        string.IsNullOrWhiteSpace(text) ? string.Empty : WhitespaceRegex().Replace(text, " ").Trim();

    [GeneratedRegex("\\s+")]
    private static partial Regex WhitespaceRegex();

    private sealed record AtlasDocument(List<AtlasItem>? Items);

    private sealed record AtlasItem(
        string? Id,
        string? Name,
        string? Kind,
        string? Category,
        string? Brand,
        string? Model,
        List<AtlasTalent>? Talents,
        List<AtlasAttribute>? Attributes,
        List<AtlasMod>? Mods,
        List<AtlasSource>? Sources);

    private sealed record AtlasTalent(string? Name, string? Text);

    private sealed record AtlasAttribute(bool RandomType, List<AtlasBonus>? Bonuses);

    private sealed record AtlasBonus(string? Name, string? Display);

    private sealed record AtlasMod(AtlasAttached? Attached);

    private sealed record AtlasAttached(List<AtlasBonus>? Bonuses);

    private sealed record AtlasSource(string? Title);
}
