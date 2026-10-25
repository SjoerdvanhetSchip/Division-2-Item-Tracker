using System.Net;
using System.Text.RegularExpressions;
using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Services.ProtoTrack;

/// <summary>
/// Reads one ProtoTrack wiki page into catalog entries. Each item appears twice: as an
/// <c>a.set-card.reference-card</c> with its name and slot, and as a
/// <c>template[data-reference-details]</c> block with attribute, talent, and acquisition sections.
/// The card supplies identity, the template supplies detail.
/// </summary>
public static partial class ProtoTrackItemParser
{
    /// <summary>
    /// Parses the items of a wiki page. Items whose card or detail block cannot be recognised are
    /// skipped, so one changed record does not discard the rest of the page.
    /// </summary>
    /// <param name="html">Full HTML of the page.</param>
    /// <param name="pageUrl">Address the page was read from; used to build per-item source links.</param>
    public static IReadOnlyList<CatalogEntry> Parse(string html, Uri pageUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(html);
        ArgumentNullException.ThrowIfNull(pageUrl);

        var details = ReadDetailBlocks(html);
        var entries = new List<CatalogEntry>();

        foreach (Match card in CardRegex().Matches(html))
        {
            var sourceId = card.Groups["id"].Value;
            if (!details.TryGetValue(sourceId, out var detail))
            {
                continue;
            }

            var name = Clean(FirstGroup(NameRegex(), card.Value));
            var slotLine = Clean(FirstGroup(SlotRegex(), card.Value));
            var rarity = ReadRarity(slotLine);
            var category = ReadCategory(sourceId, detail);
            if (name.Length == 0 || rarity is null)
            {
                continue;
            }

            var slotText = slotLine.Split('·', 2).Last().Trim();
            var (slot, gearSlot, weaponType) = ClassifySlot(category, slotText);
            var variant = Clean(FirstGroup(VariantRegex(), detail));
            var context = Clean(FirstGroup(ContextRegex(), card.Value));
            var talent = ReadTalent(detail);

            entries.Add(new CatalogEntry(
                SourceId: sourceId,
                Name: name,
                Rarity: rarity.Value,
                Category: category,
                Slot: slot,
                GearSlot: gearSlot,
                WeaponType: weaponType,
                BrandOrVariant: category == ItemCategory.Weapon
                    ? FirstNonEmpty(variant, context)
                    : context,
                TalentName: talent.Name,
                TalentDescription: talent.Description,
                Attributes: ReadAttributes(detail),
                Acquisition: CleanLines(FirstGroup(AcquisitionRegex(), detail)),
                SourceUrl: $"{pageUrl.GetLeftPart(UriPartial.Path)}?item={sourceId}"));
        }

        return entries;
    }

    private static Dictionary<string, string> ReadDetailBlocks(string html)
    {
        var blocks = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (Match match in DetailBlockRegex().Matches(html))
        {
            blocks[match.Groups["id"].Value] = match.Groups["body"].Value;
        }

        return blocks;
    }

    private static ItemRarity? ReadRarity(string slotLine)
    {
        if (slotLine.StartsWith("Exotic", StringComparison.OrdinalIgnoreCase))
        {
            return ItemRarity.Exotic;
        }

        if (slotLine.StartsWith("Named", StringComparison.OrdinalIgnoreCase))
        {
            return ItemRarity.Named;
        }

        return null;
    }

    private static ItemCategory ReadCategory(string sourceId, string detail)
    {
        if (sourceId.Contains("-weapon-", StringComparison.OrdinalIgnoreCase))
        {
            return ItemCategory.Weapon;
        }

        if (sourceId.Contains("-gear-", StringComparison.OrdinalIgnoreCase))
        {
            return ItemCategory.Gear;
        }

        if (detail.Contains("Weapon type", StringComparison.Ordinal))
        {
            return ItemCategory.Weapon;
        }

        if (detail.Contains("Gear slot", StringComparison.Ordinal) || detail.Contains("Core attribute", StringComparison.Ordinal))
        {
            return ItemCategory.Gear;
        }

        return ItemCategory.Other;
    }

    /// <summary>
    /// Classifies the slot text within the entry's category. The canonical label replaces a
    /// recognized text; an unknown text, or one from the other category, stays verbatim without a
    /// type. Other entries never carry a type.
    /// </summary>
    private static (string Slot, GearSlot? GearSlot, WeaponType? WeaponType) ClassifySlot(
        ItemCategory category,
        string slotText)
    {
        if (category == ItemCategory.Gear && GearSlotVocabulary.TryParse(slotText, out var gearSlot))
        {
            return (GearSlotVocabulary.Label(gearSlot), gearSlot, null);
        }

        if (category == ItemCategory.Weapon && WeaponTypeVocabulary.TryParse(slotText, out var weaponType))
        {
            return (WeaponTypeVocabulary.Label(weaponType), null, weaponType);
        }

        return (slotText, null, null);
    }

    /// <summary>
    /// Collects the attribute summary: core attribute, fixed attributes, exotic mods, and the
    /// standard value of a named attribute. Duplicates are dropped because the wiki repeats values
    /// in its search metadata.
    /// </summary>
    private static string ReadAttributes(string detail)
    {
        var section = FirstGroup(AttributesSectionRegex(), detail);
        if (section.Length == 0)
        {
            return string.Empty;
        }

        var values = new List<string>();
        values.AddRange(ListItemRegex().Matches(section).Select(match => Clean(match.Groups["value"].Value)));
        values.AddRange(CoreAttributeRegex().Matches(section).Select(match => Clean(match.Groups["value"].Value)));
        values.AddRange(StandardValueRegex().Matches(section).Select(match => Clean(match.Groups["value"].Value)));

        return string.Join(" · ", values
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Picks the item's own talent. Named items also show the standard talent they upgrade from,
    /// which is labelled <c>Standard talent</c> and must not win.
    /// </summary>
    private static (string Name, string Description) ReadTalent(string detail)
    {
        var section = FirstGroup(TalentSectionRegex(), detail);
        if (section.Length == 0)
        {
            return (string.Empty, string.Empty);
        }

        var boxes = TalentBoxRegex().Matches(section)
            .Select(match => new
            {
                Label = Clean(match.Groups["label"].Value),
                Name = Clean(match.Groups["name"].Value),
                Description = Clean(match.Groups["description"].Value)
            })
            .Where(box => box.Name.Length > 0)
            .ToList();

        var talent = boxes.FirstOrDefault(box => box.Label.Equals("Talent", StringComparison.OrdinalIgnoreCase))
                     ?? boxes.FirstOrDefault();

        return talent is null ? (string.Empty, string.Empty) : (talent.Name, talent.Description);
    }

    private static string FirstGroup(Regex regex, string input)
    {
        var match = regex.Match(input);
        return match.Success ? match.Groups["value"].Value : string.Empty;
    }

    private static string FirstNonEmpty(params string[] values) =>
        values.FirstOrDefault(value => value.Length > 0) ?? string.Empty;

    private static string Clean(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var text = BreakRegex().Replace(html, " ");
        text = TagRegex().Replace(text, " ");
        text = WebUtility.HtmlDecode(text);
        return WhitespaceRegex().Replace(text, " ").Trim();
    }

    /// <summary>Cleans multi-line text and keeps the source's line breaks as <c> · </c> separators.</summary>
    private static string CleanLines(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var text = BreakRegex().Replace(html, "\n");
        text = TagRegex().Replace(text, " ");
        text = WebUtility.HtmlDecode(text);

        return string.Join(" · ", text
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => WhitespaceRegex().Replace(line, " ").Trim())
            .Where(line => line.Length > 0));
    }

    [GeneratedRegex("<a[^>]*class=\"set-card reference-card\"[^>]*id=\"(?<id>[^\"]+)\"[^>]*>[\\s\\S]*?</a>")]
    private static partial Regex CardRegex();

    [GeneratedRegex("<template data-reference-details=\"(?<id>[^\"]+)\">(?<body>[\\s\\S]*?)</template>")]
    private static partial Regex DetailBlockRegex();

    [GeneratedRegex("<h2>(?<value>[\\s\\S]*?)</h2>")]
    private static partial Regex NameRegex();

    [GeneratedRegex("class=\"reference-slot\">(?<value>[\\s\\S]*?)</span>")]
    private static partial Regex SlotRegex();

    [GeneratedRegex("<div class=\"reference-context\">[\\s\\S]*?<span>(?<value>[\\s\\S]*?)</span>")]
    private static partial Regex ContextRegex();

    [GeneratedRegex("detail-label\">Base variant</span><span>(?<value>[\\s\\S]*?)</span>")]
    private static partial Regex VariantRegex();

    [GeneratedRegex("<section data-reference-panel=\"attributes\"[^>]*>(?<value>[\\s\\S]*?)</section>")]
    private static partial Regex AttributesSectionRegex();

    [GeneratedRegex("<section data-reference-panel=\"talent\"[^>]*>(?<value>[\\s\\S]*?)</section>")]
    private static partial Regex TalentSectionRegex();

    [GeneratedRegex("<section data-reference-panel=\"acquisition\"[^>]*>[\\s\\S]*?<div class=\"detail-copy\">(?<value>[\\s\\S]*?)</div>")]
    private static partial Regex AcquisitionRegex();

    [GeneratedRegex("<li[^>]*>(?<value>[\\s\\S]*?)</li>")]
    private static partial Regex ListItemRegex();

    [GeneratedRegex("<div class=\"reference-core\"><span>Core attribute</span><strong[^>]*>(?<value>[\\s\\S]*?)</strong>")]
    private static partial Regex CoreAttributeRegex();

    [GeneratedRegex("<small>Standard</small><strong>(?<value>[\\s\\S]*?)</strong>")]
    private static partial Regex StandardValueRegex();

    [GeneratedRegex("<span class=\"detail-label\">(?<label>[^<]+)</span>[\\s\\S]*?<h3>(?<name>[\\s\\S]*?)</h3>[\\s\\S]*?<div class=\"detail-copy\">(?<description>[\\s\\S]*?)</div>")]
    private static partial Regex TalentBoxRegex();

    [GeneratedRegex("<br\\s*/?>")]
    private static partial Regex BreakRegex();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagRegex();

    [GeneratedRegex("\\s+")]
    private static partial Regex WhitespaceRegex();
}
