namespace LampOfWisdom.DatabaseBackup;

public static class BackupSelfTests
{
    public static async Task RunAsync()
    {
        Assert(BackupIdentifiers.IsValid("20261227T080000000Z_a1b2c3"), "valid backup ID");
        Assert(!BackupIdentifiers.IsValid("../staging"), "path traversal backup ID rejected");
        Assert(!BackupIdentifiers.IsValid("backup/key"), "slash backup ID rejected");
        Assert(!BackupIdentifiers.IsValid(new string('a', 65)), "overlong backup ID rejected");

        var inventory = new DatabaseInventory(
            ["public"],
            ["public.users"],
            ["public.users_id_seq"],
            ["public.users_pkey"],
            ["public.users.users_pkey"],
            new Dictionary<string, long> { ["public.users"] = 2 });
        var manifest = new BackupManifest(
            1,
            "20261227T080000000Z_a1b2c3",
            DateTimeOffset.Parse("2026-12-27T08:00:00Z"),
            18,
            18,
            30,
            120,
            new string('a', 64),
            inventory);
        var roundTrip = BackupManifest.Deserialize(manifest.Serialize());
        Assert(roundTrip.BackupId == manifest.BackupId, "manifest identity round-trips");
        Assert(roundTrip.Inventory.Tables.SequenceEqual(inventory.Tables), "table inventory round-trips");
        Assert(roundTrip.Inventory.Sequences.SequenceEqual(inventory.Sequences), "sequence inventory round-trips");
        Assert(roundTrip.Inventory.TableRowCounts["public.users"] == 2, "table row counts round-trip");
        Assert(
            roundTrip.ResolveDatabaseSizeEstimate(2048) == 2048,
            "format-1 manifest supports explicitly supplied legacy size estimate");
        AssertThrows<InvalidDataException>(
            () => roundTrip.ResolveDatabaseSizeEstimate(),
            "format-1 manifest requires legacy size estimate");

        var currentManifest = manifest with
        {
            FormatVersion = 2,
            Inventory = inventory with { EstimatedDatabaseBytes = 1024 }
        };
        Assert(
            BackupManifest.Deserialize(currentManifest.Serialize()).ResolveDatabaseSizeEstimate() == 1024,
            "format-2 manifest uses recorded database size estimate");
        AssertThrows<InvalidDataException>(
            () => (currentManifest with { FormatVersion = 3 }).ResolveDatabaseSizeEstimate(),
            "unknown manifest format rejected");

        await BackupSecuritySelfTests.RunAsync();
        Console.WriteLine("Database backup self-tests passed: 12 checks.");
    }

    private static void Assert(bool condition, string name)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Backup self-test failed: {name}.");
        }
    }

    private static void AssertThrows<TException>(Action action, string name)
        where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }

        throw new InvalidOperationException($"Backup self-test failed: {name}.");
    }
}
