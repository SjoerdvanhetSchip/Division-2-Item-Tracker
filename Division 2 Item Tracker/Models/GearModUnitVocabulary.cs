using System.Globalization;

namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The step, display precision, and suffix of a gear-mod unit. The slider and the value label use
/// the same definition so a percent mod and an armor mod cannot format differently.
/// </summary>
public static class GearModUnitVocabulary
{
    /// <summary>Returns the slider step for a unit.</summary>
    public static double Step(GearModUnit value) => value == GearModUnit.Armor ? 1 : 0.1;

    /// <summary>Returns the number of decimals a unit displays and stores.</summary>
    public static int Decimals(GearModUnit value) => value == GearModUnit.Armor ? 0 : 1;

    /// <summary>
    /// Returns the roll with its unit for display, for example <c>6.0%</c> or <c>17,452 armor</c>
    /// in English. Stored values stay invariant; only this display string follows the active culture.
    /// </summary>
    public static string Format(double value, GearModUnit unit) => unit == GearModUnit.Armor
        ? $"{value.ToString("N0", CultureInfo.CurrentCulture)} armor"
        : $"{value.ToString("F1", CultureInfo.CurrentCulture)}%";

    /// <summary>Rounds a roll to the precision the unit stores.</summary>
    public static double Round(double value, GearModUnit unit) =>
        Math.Round(value, Decimals(unit), MidpointRounding.AwayFromZero);

    /// <summary>Returns the unit suffix, for example <c>%</c> or <c>armor</c>.</summary>
    public static string Suffix(GearModUnit value) => value == GearModUnit.Armor ? "armor" : "%";

    /// <summary>
    /// Reads a typed roll with the invariant culture and rounds it to the precision the unit stores.
    /// Text that is not a finite number returns <c>false</c>.
    /// </summary>
    public static bool TryParse(string? text, GearModUnit unit, out double value)
    {
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed)
            || !double.IsFinite(parsed))
        {
            value = 0;
            return false;
        }

        value = Round(parsed, unit);
        return true;
    }
}
