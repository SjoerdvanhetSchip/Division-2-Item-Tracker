namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The fixed gear-mod catalog. ProtoTrack has no gear-mod page, so the list lives in code and the
/// user's targets and copies are the only gear-mod data stored in SQLite.
/// </summary>
public static class GearModCatalog
{
    private static readonly GearModDefinition[] Definitions =
    [
        new("critical-hit-chance", "Critical Hit Chance", GearModGroup.Offensive, GearModUnit.Percent, 0.5, 6.0),
        new("critical-hit-damage", "Critical Hit Damage", GearModGroup.Offensive, GearModUnit.Percent, 1.5, 12.0),
        new("headshot-damage", "Headshot Damage", GearModGroup.Offensive, GearModUnit.Percent, 1.5, 10.0),
        new("armor-on-kill", "Armor On Kill", GearModGroup.Defensive, GearModUnit.Armor, 1500, 19000),
        new("bleed-resistance", "Bleed Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("blind-deaf-resistance", "Blind/Deaf Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("burn-resistance", "Burn Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("disorient-resistance", "Disorient Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("disrupt-resistance", "Disrupt Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("ensnare-resistance", "Ensnare Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("incoming-repairs", "Incoming Repairs", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 20.0),
        new("protection-from-elites", "Protection from Elites", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 13.0),
        new("pulse-resistance", "Pulse Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("shock-resistance", "Shock Resistance", GearModGroup.Defensive, GearModUnit.Percent, 1.0, 10.0),
        new("repair-skills", "Repair Skills", GearModGroup.Utility, GearModUnit.Percent, 2.0, 20.0),
        new("skill-duration", "Skill Duration", GearModGroup.Utility, GearModUnit.Percent, 1.0, 10.0),
        new("skill-haste", "Skill Haste", GearModGroup.Utility, GearModUnit.Percent, 1.0, 12.0)
    ];

    private static readonly Dictionary<string, GearModDefinition> ByKey =
        Definitions.ToDictionary(definition => definition.Key, StringComparer.Ordinal);

    /// <summary>Every definition in group order.</summary>
    public static IReadOnlyList<GearModDefinition> All => Definitions;

    /// <summary>Finds a definition by its stable key, or returns <c>null</c> for an unknown key.</summary>
    public static GearModDefinition? Find(string key) => ByKey.GetValueOrDefault(key);
}
