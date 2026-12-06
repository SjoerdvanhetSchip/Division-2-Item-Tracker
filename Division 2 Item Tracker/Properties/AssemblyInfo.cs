using Microsoft.Extensions.Localization;

// The project folder name contains spaces, so the assembly name ("Division 2 Item Tracker") does
// not match the root namespace used by the embedded resources. IStringLocalizer<T> reads this
// attribute to find the resources.
[assembly: RootNamespace("Division_2_Item_Tracker")]
