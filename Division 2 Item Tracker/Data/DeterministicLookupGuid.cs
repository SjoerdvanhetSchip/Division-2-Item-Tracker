using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Division_2_Item_Tracker.Data;

/// <summary>
/// Derives reproducible GUIDs for migrated lookup rows from a SHA-256 hash of their kind and key,
/// with version-7 and RFC 4122 variant bits set. Registered as SQLite functions so a data migration
/// can populate lookup tables without relying on a hash function being built into SQLite:
/// <c>d2it_lookup_guid(kind, key)</c> for global keys and <c>d2it_brand_guid(category, key)</c> for
/// category-scoped brand keys.
/// </summary>
public static class DeterministicLookupGuid
{
    public const string SqlFunctionName = "d2it_lookup_guid";

    public const string BrandSqlFunctionName = "d2it_brand_guid";

    public static Guid For(string kind, string key) =>
        FromHash(SHA256.HashData(Encoding.UTF8.GetBytes($"{kind}:{key.ToLowerInvariant()}")));

    /// <summary>
    /// Derives the stable id of a category-scoped brand or variant row from
    /// <c>brand:{categoryName}:{key.ToLowerInvariant()}</c>, so Gear/Fox and Weapon/Fox differ.
    /// </summary>
    public static Guid ForBrand(string categoryName, string key) =>
        FromHash(SHA256.HashData(Encoding.UTF8.GetBytes($"brand:{categoryName}:{key.ToLowerInvariant()}")));

    public static void Register(SqliteConnection connection)
    {
        connection.CreateFunction<string, string, string>(
            SqlFunctionName,
            (kind, key) => For(kind, key).ToString("D"),
            isDeterministic: true);
        connection.CreateFunction<string, string, string>(
            BrandSqlFunctionName,
            (categoryName, key) => ForBrand(categoryName, key).ToString("D"),
            isDeterministic: true);
    }

    private static Guid FromHash(byte[] hash)
    {
        const string digits = "0123456789abcdef";
        Span<char> hex = stackalloc char[32];
        for (int index = 0; index < 16; index++)
        {
            hex[index * 2] = digits[hash[index] >> 4];
            hex[index * 2 + 1] = digits[hash[index] & 0x0F];
        }

        hex[12] = '7';
        hex[16] = digits[8 | (hash[8] & 0x03)];
        return Guid.Parse(hex);
    }
}
