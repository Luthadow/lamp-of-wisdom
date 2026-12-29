using System.Text.Json;
using System.Text.Json.Serialization;

namespace LampOfWisdom.DatabaseBackup;

public sealed record BackupManifest(
    int FormatVersion,
    string BackupId,
    DateTimeOffset CreatedAtUtc,
    int PostgreSqlMajorVersion,
    int PgDumpMajorVersion,
    int RetentionDays,
    long EncryptedBackupBytes,
    string EncryptedBackupSha256,
    DatabaseInventory Inventory)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public byte[] Serialize() => JsonSerializer.SerializeToUtf8Bytes(this, JsonOptions);

    public static BackupManifest Deserialize(ReadOnlySpan<byte> payload) =>
        JsonSerializer.Deserialize<BackupManifest>(payload, JsonOptions)
        ?? throw new InvalidDataException("Backup manifest is empty.");

    public long ResolveDatabaseSizeEstimate(long? legacyEstimateBytes = null)
    {
        if (FormatVersion == 1)
        {
            if (legacyEstimateBytes is not > 0)
            {
                throw new InvalidDataException(
                    "Format-1 manifests do not record database size; supply an independently established legacy size estimate.");
            }

            return legacyEstimateBytes.Value;
        }

        if (FormatVersion == 2 && Inventory.EstimatedDatabaseBytes is > 0)
        {
            return Inventory.EstimatedDatabaseBytes.Value;
        }

        throw new InvalidDataException(
            $"Backup manifest format {FormatVersion} is unsupported or has no valid database size estimate.");
    }
}

public sealed record DatabaseInventory(
    IReadOnlyList<string> Schemas,
    IReadOnlyList<string> Tables,
    IReadOnlyList<string> Sequences,
    IReadOnlyList<string> Indexes,
    IReadOnlyList<string> Constraints,
    IReadOnlyDictionary<string, long> TableRowCounts)
{
    public long? EstimatedDatabaseBytes { get; init; }
}

public static class BackupIdentifiers
{
    public static string Create(DateTimeOffset createdAtUtc) =>
        $"{createdAtUtc:yyyyMMdd'T'HHmmssfff'Z'}_{Guid.NewGuid():N}";

    public static bool IsValid(string value) =>
        value.Length is > 0 and <= 64 &&
        value.All(character =>
            char.IsAsciiLetterOrDigit(character) || character is '-' or '_');
}
