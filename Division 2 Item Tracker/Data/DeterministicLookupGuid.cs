using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Division_2_Item_Tracker.Data;

/// <summary>
/// Derives reproducible GUIDs for migrated lookup rows from a SHA-256 hash of
/// <c>kind + ":" + key</c> (lowercase-invariant key), with version-7 and RFC 4122 variant bits set.
/// Registered as the SQLite function <c>d2it_lookup_guid</c> so a data migration can populate
/// lookup tables without relying on a hash function being built into SQLite.
/// </summary>
public static class DeterministicLookupGuid
{
    public const string SqlFunctionName = "d2it_lookup_guid";

    public static Guid For(string kind, string key)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{kind}:{key.ToLowerInvariant()}"));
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

    public static void Register(SqliteConnection connection) =>
        connection.CreateFunction<string, string, string>(
            SqlFunctionName,
            (kind, key) => For(kind, key).ToString("D"),
            isDeterministic: true);
}
