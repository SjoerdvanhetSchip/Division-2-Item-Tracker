using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services.ProtoTrack;

namespace Division_2_Item_Tracker.Tests;

/// <summary>
/// Fixtures are trimmed copies of the real ProtoTrack atlas JSON: identity and classification sit
/// on the item, the first talent is the item's own, and a named item nests the standard talent it
/// upgrades from.
/// </summary>
public sealed class ProtoTrackItemParserTests
{
    private static readonly Uri ExoticPageUrl = new("https://prototrack.gg/exotic-gear.php");
    private static readonly Uri NamedWeaponPageUrl = new("https://prototrack.gg/named-weapons.php");
    private static readonly Uri NamedGearPageUrl = new("https://prototrack.gg/named-gear.php");

    [Fact]
    public void Parse_ExoticWeapon_ReadsIdentityTalentAttributesAndSource()
    {
        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(ExoticWeaponJson, ExoticPageUrl, "exotics");

        CatalogEntry entry = Assert.Single(entries);
        Assert.Equal("st-elmo-s-engine", entry.SourceId);
        Assert.Equal("St. Elmo's Engine", entry.Name);
        Assert.Equal(ItemRarity.Exotic, entry.Rarity);
        Assert.Equal(ItemCategory.Weapon, entry.Category);
        Assert.Equal("Assault Rifle", entry.Slot);
        Assert.Equal(WeaponType.AssaultRifle, entry.WeaponType);
        Assert.Null(entry.GearSlot);
        Assert.Equal(string.Empty, entry.BrandOrVariant);
        Assert.Equal("Actum Est", entry.TalentName);
        Assert.Contains("shock ammo", entry.TalentDescription);
        Assert.Equal(
            "Assault Rifle Damage · Health Damage · Random Attribute · 15% Critical Hit Damage · 30 Rounds",
            entry.Attributes);
        Assert.Equal(
            "Exotic Caches · Season reward track · Crafting · blueprint route",
            entry.Acquisition);
        Assert.Equal(
            "https://prototrack.gg/exotic-gear.php#item=st-elmo-s-engine",
            entry.SourceUrl);
    }

    [Fact]
    public void Parse_NamedWeapon_PrefersThePerfectTalentOverTheStandardOne()
    {
        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(NamedWeaponJson, NamedWeaponPageUrl, "named-weapons");

        CatalogEntry entry = Assert.Single(entries);
        Assert.Equal("achilles", entry.SourceId);
        Assert.Equal("Achilles", entry.Name);
        Assert.Equal(ItemRarity.Named, entry.Rarity);
        Assert.Equal(ItemCategory.Weapon, entry.Category);
        Assert.Equal("Rifle", entry.Slot);
        Assert.Equal(WeaponType.Rifle, entry.WeaponType);
        Assert.Null(entry.GearSlot);
        Assert.Equal("USC .45 ACP", entry.BrandOrVariant);
        Assert.Equal("Perfect Soft Spot", entry.TalentName);
        Assert.Contains("+32% Weapon Damage", entry.TalentDescription);
        Assert.DoesNotContain("+27%", entry.TalentDescription);
        Assert.Equal("Rifle Damage · Critical Hit Damage · Random Attribute", entry.Attributes);
        Assert.Equal(
            "General Named loot pool · Named Weapons Cache · configured pool",
            entry.Acquisition);
    }

    [Fact]
    public void Parse_NamedGearWithoutTalent_LeavesTalentEmpty()
    {
        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(NamedGearJson, NamedGearPageUrl, "named-gear");

        CatalogEntry entry = Assert.Single(entries);
        Assert.Equal("ammo-dump", entry.SourceId);
        Assert.Equal("Ammo Dump", entry.Name);
        Assert.Equal(ItemRarity.Named, entry.Rarity);
        Assert.Equal(ItemCategory.Gear, entry.Category);
        Assert.Equal("Holster", entry.Slot);
        Assert.Equal(GearSlot.Holster, entry.GearSlot);
        Assert.Null(entry.WeaponType);
        Assert.Equal("Badger Tuff", entry.BrandOrVariant);
        Assert.Equal(string.Empty, entry.TalentName);
        Assert.Equal(string.Empty, entry.TalentDescription);
        Assert.Equal("Armor · Ammo Capacity · Random Attribute", entry.Attributes);
        Assert.Equal(
            "Direct item acquisition · under review · Crafting · learned blueprint required",
            entry.Acquisition);
    }

    [Fact]
    public void Parse_NamedGearWithTalent_PrefersThePerfectTalent()
    {
        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(NamedGearWithTalentJson, NamedGearPageUrl, "named-gear");

        CatalogEntry entry = Assert.Single(entries);
        Assert.Equal("Anarchist's Cookbook", entry.Name);
        Assert.Equal("Golan Gear Ltd", entry.BrandOrVariant);
        Assert.Equal(GearSlot.Backpack, entry.GearSlot);
        Assert.Null(entry.WeaponType);
        Assert.Equal("Perfectly Wicked", entry.TalentName);
        Assert.Contains("27s", entry.TalentDescription);
    }

    [Fact]
    public void Parse_SeveralTalents_StoresTheFirstOne()
    {
        const string json = """
                            {
                              "items": [
                                {
                                  "id": "two-talents",
                                  "name": "Two Talents",
                                  "kind": "gear",
                                  "category": "Backpack",
                                  "talents": [
                                    { "name": "First", "text": "One." },
                                    { "name": "Second", "text": "Two." }
                                  ]
                                }
                              ]
                            }
                            """;

        CatalogEntry entry = Assert.Single(ProtoTrackItemParser.Parse(json, NamedGearPageUrl, "named-gear"));

        Assert.Equal("First", entry.TalentName);
        Assert.Equal("One.", entry.TalentDescription);
    }

    [Fact]
    public void Parse_RandomAttributeGroup_StoresOneMarker()
    {
        const string json = """
                            {
                              "items": [
                                {
                                  "id": "random-item",
                                  "name": "Random Item",
                                  "kind": "gear",
                                  "category": "Mask",
                                  "attributes": [
                                    {
                                      "kind": "Attribute",
                                      "randomType": true,
                                      "bonuses": [
                                        { "name": "Critical Hit Chance" },
                                        { "name": "Critical Hit Damage" }
                                      ]
                                    }
                                  ]
                                }
                              ]
                            }
                            """;

        CatalogEntry entry = Assert.Single(ProtoTrackItemParser.Parse(json, NamedGearPageUrl, "named-gear"));

        Assert.Equal("Random Attribute", entry.Attributes);
    }

    [Fact]
    public void Parse_FixedModBonus_StoresDisplayWithoutPlusAndBonusName()
    {
        const string json = """
                            {
                              "items": [
                                {
                                  "id": "modded",
                                  "name": "Modded",
                                  "kind": "weapon",
                                  "category": "Rifle",
                                  "mods": [
                                    {
                                      "name": "Optics",
                                      "attached": {
                                        "name": "Scope",
                                        "bonuses": [
                                          { "name": "Critical Hit Damage", "display": "+15%" }
                                        ]
                                      }
                                    }
                                  ]
                                }
                              ]
                            }
                            """;

        CatalogEntry entry = Assert.Single(ProtoTrackItemParser.Parse(json, NamedWeaponPageUrl, "named-weapons"));

        Assert.Equal("15% Critical Hit Damage", entry.Attributes);
    }

    [Fact]
    public void Parse_ItemWithoutIdOrName_IsSkipped()
    {
        const string json = """
                            {
                              "items": [
                                { "name": "No Id", "kind": "weapon", "category": "Rifle" },
                                { "id": "no-name", "kind": "weapon", "category": "Rifle" },
                                { "id": "valid", "name": "Valid Item", "kind": "weapon", "category": "Rifle" }
                              ]
                            }
                            """;

        CatalogEntry entry = Assert.Single(ProtoTrackItemParser.Parse(json, NamedWeaponPageUrl, "named-weapons"));

        Assert.Equal("valid", entry.SourceId);
    }

    [Fact]
    public void Parse_UnknownKind_ReturnsOtherAndKeepsTheRestOfTheAtlas()
    {
        const string json = """
                            {
                              "items": [
                                { "id": "mystery", "name": "Mystery Item", "kind": "mystery", "category": "Crossbow" },
                                { "id": "known", "name": "Known Rifle", "kind": "weapon", "category": "Rifle" }
                              ]
                            }
                            """;

        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(json, NamedWeaponPageUrl, "named-weapons");

        Assert.Equal(2, entries.Count);
        CatalogEntry entry = Assert.Single(entries, candidate => candidate.SourceId == "mystery");
        Assert.Equal(ItemCategory.Other, entry.Category);
        Assert.Equal("Crossbow", entry.Slot);
        Assert.Null(entry.GearSlot);
        Assert.Null(entry.WeaponType);
    }

    [Fact]
    public void Parse_UnknownWeaponCategory_KeepsRawTextAndLeavesTypeEmpty()
    {
        const string json = """
                            {
                              "items": [
                                { "id": "crossbow", "name": "Test Crossbow", "kind": "weapon", "category": "Crossbow" },
                                { "id": "known", "name": "Known Rifle", "kind": "weapon", "category": "Rifle" }
                              ]
                            }
                            """;

        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(json, NamedWeaponPageUrl, "named-weapons");

        Assert.Equal(2, entries.Count);
        CatalogEntry entry = Assert.Single(entries, candidate => candidate.SourceId == "crossbow");
        Assert.Equal("Crossbow", entry.Slot);
        Assert.Null(entry.WeaponType);
    }

    [Fact]
    public void Parse_WeaponCategoryInDifferentCase_StoresCanonicalLabelAndType()
    {
        const string json = """
                            {
                              "items": [
                                { "id": "test-smg", "name": "Test SMG", "kind": "weapon", "category": "smg" }
                              ]
                            }
                            """;

        CatalogEntry entry = Assert.Single(ProtoTrackItemParser.Parse(json, NamedWeaponPageUrl, "named-weapons"));

        Assert.Equal("SMG", entry.Slot);
        Assert.Equal(WeaponType.SubmachineGun, entry.WeaponType);
    }

    [Fact]
    public void Parse_GearWithWeaponTypeText_KeepsTextAndLeavesGearSlotEmpty()
    {
        const string json = """
                            {
                              "items": [
                                { "id": "misclassified", "name": "Misclassified Gear", "kind": "gear", "category": "Assault Rifle" }
                              ]
                            }
                            """;

        CatalogEntry entry = Assert.Single(ProtoTrackItemParser.Parse(json, NamedGearPageUrl, "named-gear"));

        Assert.Equal(ItemCategory.Gear, entry.Category);
        Assert.Equal("Assault Rifle", entry.Slot);
        Assert.Null(entry.GearSlot);
        Assert.Null(entry.WeaponType);
    }

    [Fact]
    public void Parse_MissingAtlasName_UsesThePagePathForRarity()
    {
        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse(ExoticWeaponJson, ExoticPageUrl, atlasName: null);

        Assert.Equal(ItemRarity.Exotic, Assert.Single(entries).Rarity);
    }

    [Fact]
    public void Parse_EmptyAtlas_ReturnsNoItems()
    {
        IReadOnlyList<CatalogEntry> entries = ProtoTrackItemParser.Parse("""{ "items": [] }""", ExoticPageUrl, "exotics");

        Assert.Empty(entries);
    }

    [Fact]
    public void Parse_MalformedJson_ThrowsWithThePageUrl()
    {
        const string json = """{ "items": [""";

        InvalidDataException exception = Assert.Throws<InvalidDataException>(
            () => ProtoTrackItemParser.Parse(json, ExoticPageUrl, "exotics"));

        Assert.Contains(ExoticPageUrl.ToString(), exception.Message);
    }

    private const string ExoticWeaponJson = """
        {
          "items": [
            {
              "id": "st-elmo-s-engine",
              "name": "St. Elmo's Engine",
              "kind": "weapon",
              "category": "Assault Rifle",
              "talents": [
                {
                  "name": "Actum Est",
                  "text": "Shooting an enemy with this weapon will give 1 stack.\n\nAt 100 stacks the next magazine will be 100% filled with shock ammo."
                }
              ],
              "attributes": [
                {
                  "kind": "Core attribute",
                  "randomType": false,
                  "bonuses": [ { "name": "Assault Rifle Damage", "display": "+1.5-15%" } ]
                },
                {
                  "kind": "Core attribute",
                  "randomType": false,
                  "bonuses": [ { "name": "Health Damage", "display": "+1.5-21%" } ]
                },
                {
                  "kind": "Attribute",
                  "randomType": true,
                  "bonuses": [
                    { "name": "Damage to Armor", "display": "+2-6%" },
                    { "name": "Critical Hit Chance", "display": "+1-9.5%" }
                  ]
                }
              ],
              "mods": [
                {
                  "name": "Optics",
                  "status": "fixed",
                  "attached": {
                    "name": "Conductor Rail",
                    "bonuses": [ { "name": "Critical Hit Damage", "display": "+15%" } ]
                  }
                },
                {
                  "name": "Magazine",
                  "status": "fixed",
                  "attached": {
                    "name": "Insulated Magazine",
                    "bonuses": [ { "name": "Rounds", "display": "+30" } ]
                  }
                }
              ],
              "sources": [
                { "title": "Exotic Caches" },
                { "title": "Season reward track" },
                { "title": "Crafting \u00b7 blueprint route" }
              ]
            }
          ]
        }
        """;

    private const string NamedWeaponJson = """
        {
          "items": [
            {
              "id": "achilles",
              "name": "Achilles",
              "kind": "weapon",
              "category": "Rifle",
              "model": "USC .45 ACP",
              "talents": [
                {
                  "name": "Perfect Soft Spot",
                  "text": "Destroying a Weakpoint grants +32% Weapon Damage for 15s.",
                  "standard": {
                    "name": "Soft Spot",
                    "text": "Destroying a Weakpoint grants +27% Weapon Damage for 10s."
                  }
                }
              ],
              "attributes": [
                {
                  "kind": "Core attribute",
                  "randomType": false,
                  "bonuses": [ { "name": "Rifle Damage", "display": "+1.5-15%" } ]
                },
                {
                  "kind": "Core attribute",
                  "randomType": false,
                  "bonuses": [ { "name": "Critical Hit Damage", "display": "+3-34%" } ]
                },
                {
                  "kind": "Attribute",
                  "randomType": true,
                  "bonuses": [ { "name": "Damage to Armor", "display": "+2-6%" } ]
                }
              ],
              "sources": [
                { "title": "General Named loot pool" },
                { "title": "Named Weapons Cache \u00b7 configured pool" }
              ]
            }
          ]
        }
        """;

    private const string NamedGearJson = """
        {
          "items": [
            {
              "id": "ammo-dump",
              "name": "Ammo Dump",
              "kind": "gear",
              "category": "Holster",
              "brand": "Badger Tuff",
              "talents": [],
              "attributes": [
                {
                  "kind": "Core attribute",
                  "randomType": false,
                  "bonuses": [ { "name": "Armor", "display": "+16,594-170,000" } ]
                },
                {
                  "kind": "Named attribute",
                  "randomType": false,
                  "fixedRoll": true,
                  "bonuses": [ { "name": "Ammo Capacity", "display": "+10%" } ]
                },
                {
                  "kind": "Attribute",
                  "randomType": true,
                  "bonuses": [
                    { "name": "Weapon Handling", "display": "+1.5-8%" },
                    { "name": "Critical Hit Chance", "display": "+1.2-6%" }
                  ]
                },
                {
                  "kind": "Attribute",
                  "randomType": true,
                  "bonuses": [
                    { "name": "Skill Haste", "display": "+6-12%" },
                    { "name": "Status Effects", "display": "+5-10%" }
                  ]
                }
              ],
              "sources": [
                { "title": "Direct item acquisition \u00b7 under review" },
                { "title": "Crafting \u00b7 learned blueprint required" }
              ]
            }
          ]
        }
        """;

    private const string NamedGearWithTalentJson = """
        {
          "items": [
            {
              "id": "anarchist-s-cookbook",
              "name": "Anarchist's Cookbook",
              "kind": "gear",
              "category": "Backpack",
              "brand": "Golan Gear Ltd",
              "talents": [
                {
                  "name": "Perfectly Wicked",
                  "text": "Applying a status effect increases total weapon damage by 18% for 27s.",
                  "standard": {
                    "name": "Wicked",
                    "text": "Applying a status effect increases total weapon damage by 18% for 20s."
                  }
                }
              ],
              "attributes": [
                {
                  "kind": "Core attribute",
                  "randomType": false,
                  "bonuses": [ { "name": "Armor", "display": "+16,594-170,000" } ]
                }
              ]
            }
          ]
        }
        """;
}
