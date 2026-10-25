using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services.ProtoTrack;

namespace Division_2_Item_Tracker.Tests;

/// <summary>
/// Fixtures are trimmed copies of the real ProtoTrack markup: the card carries identity, the
/// template carries detail, and named items repeat the standard talent they upgrade from.
/// </summary>
public sealed class ProtoTrackItemParserTests
{
    private static readonly Uri PageUrl = new("https://prototrack.gg/exotic-gear.php");

    [Fact]
    public void Parse_ExoticWeapon_ReadsIdentityTalentAndSource()
    {
        var entries = ProtoTrackItemParser.Parse(ExoticWeaponHtml, PageUrl);

        var entry = Assert.Single(entries);
        Assert.Equal("exotic-weapon-a30862a6566aafdb", entry.SourceId);
        Assert.Equal("St. Elmo's Engine", entry.Name);
        Assert.Equal(ItemRarity.Exotic, entry.Rarity);
        Assert.Equal(ItemCategory.Weapon, entry.Category);
        Assert.Equal("Assault Rifle", entry.Slot);
        Assert.Equal(WeaponType.AssaultRifle, entry.WeaponType);
        Assert.Null(entry.GearSlot);
        Assert.Equal("LVOA-C", entry.BrandOrVariant);
        Assert.Equal("Actum Est", entry.TalentName);
        Assert.Contains("shock ammo", entry.TalentDescription);
        Assert.Contains("AR Damage", entry.Attributes);
        Assert.Contains("15% Critical Hit Damage", entry.Attributes);
        Assert.Equal("Exotic Caches · Brooklyn named boss Bravo (8%)", entry.Acquisition);
        Assert.Equal(
            "https://prototrack.gg/exotic-gear.php?item=exotic-weapon-a30862a6566aafdb",
            entry.SourceUrl);
    }

    [Fact]
    public void Parse_NamedWeapon_PrefersThePerfectTalentOverTheStandardOne()
    {
        var entries = ProtoTrackItemParser.Parse(NamedWeaponHtml, PageUrl);

        var entry = Assert.Single(entries);
        Assert.Equal("Achilles", entry.Name);
        Assert.Equal(ItemRarity.Named, entry.Rarity);
        Assert.Equal(ItemCategory.Weapon, entry.Category);
        Assert.Equal("Rifle", entry.Slot);
        Assert.Equal(WeaponType.Rifle, entry.WeaponType);
        Assert.Null(entry.GearSlot);
        Assert.Equal("USC .45 ACP", entry.BrandOrVariant);
        Assert.Equal("Perfect Soft Spot", entry.TalentName);
        Assert.Contains("+32% Weapon Damage", entry.TalentDescription);
        Assert.Equal("LZ", entry.Acquisition);
    }

    [Fact]
    public void Parse_NamedGearWithoutTalent_LeavesTalentEmpty()
    {
        var entries = ProtoTrackItemParser.Parse(NamedGearHtml, PageUrl);

        var entry = Assert.Single(entries);
        Assert.Equal("Ammo Dump", entry.Name);
        Assert.Equal(ItemRarity.Named, entry.Rarity);
        Assert.Equal(ItemCategory.Gear, entry.Category);
        Assert.Equal("Holster", entry.Slot);
        Assert.Equal(GearSlot.Holster, entry.GearSlot);
        Assert.Null(entry.WeaponType);
        Assert.Equal("Badger Tuff", entry.BrandOrVariant);
        Assert.Equal(string.Empty, entry.TalentName);
        Assert.Contains("+10% Ammo Capacity", entry.Attributes);
        Assert.Contains("Firewall Field Research", entry.Acquisition);
    }

    [Fact]
    public void Parse_NamedGearWithTalent_PrefersThePerfectTalent()
    {
        var entries = ProtoTrackItemParser.Parse(NamedGearWithTalentHtml, PageUrl);

        var entry = Assert.Single(entries);
        Assert.Equal("Anarchist's Cookbook", entry.Name);
        Assert.Equal(GearSlot.Backpack, entry.GearSlot);
        Assert.Null(entry.WeaponType);
        Assert.Equal("Perfectly Wicked", entry.TalentName);
        Assert.Contains("27s", entry.TalentDescription);
    }

    [Fact]
    public void Parse_PageWithSeveralItems_ReturnsEveryItem()
    {
        var html = ExoticWeaponHtml + NamedGearHtml;

        var entries = ProtoTrackItemParser.Parse(html, PageUrl);

        Assert.Equal(2, entries.Count);
    }

    [Fact]
    public void Parse_CardWithoutDetailBlock_IsSkipped()
    {
        const string html = """
                            <a class="set-card reference-card" id="exotic-weapon-orphan" href="?item=exotic-weapon-orphan">
                            <h2>Orphan</h2><span class="reference-slot">Exotic · Rifle</span>
                            </a>
                            """;

        var entries = ProtoTrackItemParser.Parse(html, PageUrl);

        Assert.Empty(entries);
    }

    [Fact]
    public void Parse_EmptyPage_ReturnsNoItems()
    {
        var entries = ProtoTrackItemParser.Parse("<html><body>Nothing here</body></html>", PageUrl);

        Assert.Empty(entries);
    }

    [Fact]
    public void Parse_WeaponSlotInDifferentCase_StoresCanonicalLabelAndType()
    {
        var html = BuildItemHtml(
            "named-weapon-smg",
            "Test SMG",
            "Named · smg",
            """<section data-reference-panel="attributes"><div class="reference-core"><span>Weapon type</span><strong>SMG</strong></div></section>""");

        var entry = Assert.Single(ProtoTrackItemParser.Parse(html, PageUrl));

        Assert.Equal("SMG", entry.Slot);
        Assert.Equal(WeaponType.SubmachineGun, entry.WeaponType);
    }

    [Fact]
    public void Parse_UnknownWeaponType_KeepsRawTextAndLeavesTypeEmpty()
    {
        var unknown = BuildItemHtml(
            "named-weapon-crossbow",
            "Test Crossbow",
            "Named · Crossbow",
            """<section data-reference-panel="attributes"><div class="reference-core"><span>Weapon type</span><strong>Crossbow</strong></div></section>""");

        var entries = ProtoTrackItemParser.Parse(unknown + ExoticWeaponHtml, PageUrl);

        Assert.Equal(2, entries.Count);
        var entry = Assert.Single(entries, candidate => candidate.SourceId == "named-weapon-crossbow");
        Assert.Equal("Crossbow", entry.Slot);
        Assert.Null(entry.WeaponType);
    }

    [Fact]
    public void Parse_GearWithWeaponTypeText_KeepsTextAndLeavesGearSlotEmpty()
    {
        var html = BuildItemHtml(
            "named-gear-assault-rifle",
            "Misclassified Gear",
            "Named · Assault Rifle",
            """<section data-reference-panel="attributes"><div class="reference-core"><span>Gear slot</span><strong>Assault Rifle</strong></div></section>""");

        var entry = Assert.Single(ProtoTrackItemParser.Parse(html, PageUrl));

        Assert.Equal(ItemCategory.Gear, entry.Category);
        Assert.Equal("Assault Rifle", entry.Slot);
        Assert.Null(entry.GearSlot);
        Assert.Null(entry.WeaponType);
    }

    [Fact]
    public void Parse_CardWithUnknownCategory_ReturnsOtherEntry()
    {
        var html = BuildItemHtml(
            "mystery-item-1",
            "Mystery Item",
            "Exotic · Crossbow",
            """<section data-reference-panel="attributes"><p>Unknown</p></section>""");

        var entry = Assert.Single(ProtoTrackItemParser.Parse(html, PageUrl));

        Assert.Equal(ItemCategory.Other, entry.Category);
        Assert.Equal("Crossbow", entry.Slot);
        Assert.Null(entry.GearSlot);
        Assert.Null(entry.WeaponType);
    }

    private static string BuildItemHtml(string sourceId, string name, string slotLine, string detail) =>
        $"""
         <a class="set-card reference-card" id="{sourceId}" href="?item={sourceId}">
         <h2>{name}</h2><span class="reference-slot">{slotLine}</span>
         </a>
         <template data-reference-details="{sourceId}"><div>{detail}</div></template>
         """;

    private const string ExoticWeaponHtml = """
        <a class="set-card reference-card" id="exotic-weapon-a30862a6566aafdb" href="?item=exotic-weapon-a30862a6566aafdb#reference-static-detail" data-reference-id="exotic-weapon-a30862a6566aafdb" data-slot="" data-type="ar" data-kind="weapon" aria-haspopup="dialog">
        <img src="/assets/division2/exotic-talents/st-elmo-s-engine-actum-est.svg" alt="">
        <div class="set-head"><span class="set-icon"><img src="/assets/division2/weapons/ar.png" alt=""></span><div class="set-name"><h2>St. Elmo&#039;s Engine</h2><span class="reference-slot">Exotic · Assault Rifle</span></div></div>
        <div class="reference-context"><img src="/assets/division2/crafting/exotic.png" alt=""><span>Exotic weapon</span></div>
        <div class="reference-feature"><span>Exotic talent</span><strong class="wiki-echo-feature-value"><img src="/assets/division2/exotic-talents/st-elmo-s-engine-actum-est.svg" alt=""><span>Actum Est</span></strong></div>
        <div class="set-card-footer"><span data-core="">Assault Rifle</span><span class="set-open">Inspect item →</span></div>
        </a>
        <template data-reference-details="exotic-weapon-a30862a6566aafdb"><div class="d2-linked-grid" data-linked-kind="exotic-gear">
        <section data-reference-panel="attributes" aria-label="Attributes">
        <div class="reference-core"><span>Weapon type</span><strong data-core="">Assault Rifle</strong></div>
        <p class="d2-reference-variant"><span class="detail-label">Base variant</span><span>LVOA-C</span></p>
        <div class="reference-box"><h3>Attributes</h3><ul><li class="reference-gold" data-core="AR Damage">AR Damage</li><li class="reference-gold" data-core="Health Damage">Health Damage</li><li class="reference-gold" data-core="Random Attribute">Random Attribute</li></ul></div>
        <div class="reference-box"><h3>Exotic Mods</h3><ul><li>15% Critical Hit Damage</li><li>30 Rounds</li><li>15% Critical Hit Chance</li></ul></div>
        </section>
        <section data-reference-panel="talent" aria-label="Talent">
        <div class="reference-box"><span class="detail-label">Talent</span><div class="wiki-echo-talent-heading"><img src="/assets/division2/exotic-talents/st-elmo-s-engine-actum-est.svg" alt=""><h3>Actum Est</h3></div><div class="detail-copy"><p>Shooting an enemy with this weapon will give 1 stack. At 100 stacks the next magazine will be 100% filled with shock ammo.</p></div></div>
        </section>
        <section data-reference-panel="acquisition" aria-label="Acquisition">
        <div class="reference-box"><h3>Listed source</h3><div class="detail-copy"><p>Exotic Caches<br>
        Brooklyn named boss Bravo (8%)</p></div></div>
        </section>
        </div></template>
        """;

    private const string NamedWeaponHtml = """
        <a class="set-card reference-card" id="named-weapon-9532425f9eb63362" href="?item=named-weapon-9532425f9eb63362#reference-static-detail" data-reference-id="named-weapon-9532425f9eb63362" data-slot="" data-type="rifle" data-kind="" aria-haspopup="dialog">
        <div class="set-head"><span class="set-icon"><img src="/assets/division2/weapons/rifle.png" alt=""></span><div class="set-name"><h2>Achilles</h2><span class="reference-slot">Named · Rifle</span></div></div>
        <div class="reference-context"><span>USC .45 ACP</span></div>
        <div class="reference-feature"><span>Named talent</span><strong class="wiki-echo-feature-value"><img src="/assets/division2/weapon_talents/perfectsoftspot.svg" alt=""><span>Perfect Soft Spot</span></strong></div>
        <div class="set-card-footer"><span data-core="">RF</span><span class="set-open">Inspect item →</span></div>
        </a>
        <template data-reference-details="named-weapon-9532425f9eb63362"><div class="d2-linked-grid" data-linked-kind="named-weapons">
        <section data-reference-panel="attributes" aria-label="Attributes">
        <div class="reference-core"><span>Weapon type</span><strong data-core="">Rifle</strong></div>
        <p class="d2-reference-variant"><span class="detail-label">Base variant</span><span>USC .45 ACP</span></p>
        </section>
        <section data-reference-panel="talent" aria-label="Talent">
        <div class="d2-talent-compare"><div class="reference-box"><span class="detail-label">Standard talent</span><div class="wiki-echo-talent-heading"><img src="/assets/division2/weapon_talents/softspot.svg" alt=""><h3>Soft Spot</h3></div><div class="detail-copy"><p>Destroying a Weakpoint grants +27% Weapon Damage for 10s.</p></div></div>
        <div class="reference-box"><span class="detail-label">Talent</span><div class="wiki-echo-talent-heading"><img src="/assets/division2/weapon_talents/perfectsoftspot.svg" alt=""><h3>Perfect Soft Spot</h3></div><div class="detail-copy"><p>Destroying a Weakpoint grants +32% Weapon Damage for 15s.</p></div></div>
        </div>
        </section>
        <section data-reference-panel="acquisition" aria-label="Acquisition">
        <div class="reference-box"><h3>Listed source</h3><div class="detail-copy"><p>LZ</p></div></div>
        </section>
        </div></template>
        """;

    private const string NamedGearHtml = """
        <a class="set-card reference-card" id="named-gear-ammodump" href="?item=named-gear-ammodump#reference-static-detail" data-reference-id="named-gear-ammodump" data-slot="holster" data-type="" data-kind="" aria-haspopup="dialog">
        <div class="set-head"><span class="set-icon"><img src="/assets/division2/gear/holster.png" alt=""></span><div class="set-name"><h2>Ammo Dump</h2><span class="reference-slot">Named · Holster</span></div></div>
        <div class="reference-context"><img src="/assets/division2/brandsets/badgertuff.png" alt=""><span>Badger Tuff</span></div>
        <div class="reference-feature"><span>Named attribute</span><strong class="wiki-echo-feature-value"><span>+10% Ammo Capacity</span></strong></div>
        <div class="set-card-footer"><span data-core="Armor">Armor</span><span class="set-open">Inspect item →</span></div>
        </a>
        <template data-reference-details="named-gear-ammodump"><div class="d2-linked-grid" data-linked-kind="named-gear">
        <section data-reference-panel="attributes" aria-label="Attributes">
        <div class="reference-core"><span>Core attribute</span><strong data-core="Armor">Armor</strong></div>
        <div class="reference-box"><h3>Ammo Capacity</h3><div class="reference-values"><div><small>Standard</small><strong>+10% Ammo Capacity</strong></div><div><small>Prototype</small><strong>+15% Ammo Capacity</strong></div></div></div>
        </section>
        <section data-reference-panel="acquisition" aria-label="Acquisition">
        <div class="reference-box"><h3>Listed source</h3><div class="detail-copy"><p>Complete Firewall Field Research to obtain the blueprint, then craft the item</p></div></div>
        </section>
        </div></template>
        """;

    private const string NamedGearWithTalentHtml = """
        <a class="set-card reference-card" id="named-gear-anarchistscookbook" href="?item=named-gear-anarchistscookbook#reference-static-detail" data-reference-id="named-gear-anarchistscookbook" data-slot="backpack" data-kind="" aria-haspopup="dialog">
        <div class="set-head"><span class="set-icon"><img src="/assets/division2/gear/backpack.png" alt=""></span><div class="set-name"><h2>Anarchist&#039;s Cookbook</h2><span class="reference-slot">Named · Backpack</span></div></div>
        <div class="reference-context"><img src="/assets/division2/brandsets/golan.png" alt=""><span>Golan Gear</span></div>
        <div class="reference-feature"><span>Named talent</span><strong class="wiki-echo-feature-value"><img src="/assets/division2/gear_talents/wicked.svg" alt=""><span>Perfectly Wicked</span></strong></div>
        <div class="set-card-footer"><span data-core="Armor">Armor</span><span class="set-open">Inspect item →</span></div>
        </a>
        <template data-reference-details="named-gear-anarchistscookbook"><div class="d2-linked-grid" data-linked-kind="named-gear">
        <section data-reference-panel="attributes" aria-label="Attributes">
        <div class="reference-core"><span>Core attribute</span><strong data-core="Armor">Armor</strong></div>
        </section>
        <section data-reference-panel="talent" aria-label="Talent">
        <div class="d2-talent-compare"><div class="reference-box"><span class="detail-label">Standard talent</span><div class="wiki-echo-talent-heading"><img src="/assets/division2/gear_talents/wicked.svg" alt=""><h3>Wicked</h3></div><div class="detail-copy"><p>Applying a status effect increases total weapon damage by 18% for 20s.</p></div></div>
        <div class="reference-box"><span class="detail-label">Talent</span><div class="wiki-echo-talent-heading"><img src="/assets/division2/gear_talents/wicked.svg" alt=""><h3>Perfectly Wicked</h3></div><div class="detail-copy"><p>Applying a status effect increases total weapon damage by 18% for 27s.</p></div></div>
        </div>
        </section>
        <section data-reference-panel="acquisition" aria-label="Acquisition">
        <div class="reference-box"><h3>Listed source</h3><div class="detail-copy"><p>LZ<br>
        Warlords Campaign Vivian Conley (story)</p></div></div>
        </section>
        </div></template>
        """;
}
