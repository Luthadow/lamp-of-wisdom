using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Npgsql;

namespace LampOfWisdom.DatabaseBackup;

public static partial class ExternalTools
{
    public static async Task<int> GetPgDumpMajorVersionAsync(CancellationToken cancellationToken)
        => await GetToolMajorVersionAsync("pg_dump", cancellationToken);

    public static async Task<int> GetPgRestoreMajorVersionAsync(CancellationToken cancellationToken)
        => await GetToolMajorVersionAsync("pg_restore", cancellationToken);

    private static async Task<int> GetToolMajorVersionAsync(
        string toolName,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo(toolName)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("--version");

        using var process = Process.Start(startInfo)
            ??             throw new InvalidOperationException($"Could not start {toolName}.");
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();
        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch
        {
            await StopAndWaitAsync(process);
            throw;
        }

        var output = await outputTask;
        _ = await errorTask;
        if (process.ExitCode != 0)
        {
            throw new ExternalToolException(toolName, process.ExitCode);
        }

        var match = MajorVersionRegex().Match(output);
        return match.Success
            ? int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture)
            : throw new InvalidDataException($"Could not determine the {toolName} major version.");
    }

    public static async Task EncryptDumpAsync(
        NpgsqlConnectionStringBuilder connection,
        string snapshot,
        string ageRecipient,
        string encryptedPath,
        CancellationToken cancellationToken)
    {
        var dumpInfo = new ProcessStartInfo("pg_dump")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        AddConnectionArguments(dumpInfo, connection);
        foreach (var argument in new[]
                 {
                     "--format=custom",
                     "--compress=6",
                     "--no-owner",
                     "--no-acl",
                     "--no-password",
                     "--snapshot",
                     snapshot
                 })
        {
            dumpInfo.ArgumentList.Add(argument);
        }

        var ageInfo = new ProcessStartInfo("age")
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        ageInfo.ArgumentList.Add("--recipient");
        ageInfo.ArgumentList.Add(ageRecipient);
        ageInfo.ArgumentList.Add("--output");
        ageInfo.ArgumentList.Add(encryptedPath);

        await PipeProcessOutputAsync(dumpInfo, ageInfo, cancellationToken);
    }

    public static async Task EncryptBytesAsync(
        ReadOnlyMemory<byte> data,
        string ageRecipient,
        string encryptedPath,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo("age")
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("--recipient");
        startInfo.ArgumentList.Add(ageRecipient);
        startInfo.ArgumentList.Add("--output");
        startInfo.ArgumentList.Add(encryptedPath);

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start age.");
        var errorTask = process.StandardError.ReadToEndAsync();
        try
        {
            await process.StandardInput.BaseStream.WriteAsync(data, cancellationToken);
            process.StandardInput.Close();
            await process.WaitForExitAsync(cancellationToken);
            _ = await errorTask;
            if (process.ExitCode != 0)
            {
                throw new ExternalToolException("age", process.ExitCode);
            }
        }
        catch
        {
            await StopAndWaitAsync(process);
            throw;
        }
    }

    public static async Task<byte[]> DecryptManifestAsync(
        string encryptedPath,
        string identityFile,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo("age")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("--decrypt");
        startInfo.ArgumentList.Add("--identity");
        startInfo.ArgumentList.Add(identityFile);
        startInfo.ArgumentList.Add(encryptedPath);

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Could not start age.");
        await using var output = new MemoryStream();
        var errorTask = process.StandardError.ReadToEndAsync();
        try
        {
            await process.StandardOutput.BaseStream.CopyToAsync(output, cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
        }
        catch
        {
            await StopAndWaitAsync(process);
            throw;
        }

        _ = await errorTask;
        if (process.ExitCode != 0)
        {
            throw new ExternalToolException("age", process.ExitCode);
        }

        return output.ToArray();
    }

    public static async Task RestoreArchiveAsync(
        string encryptedArchivePath,
        string identityFile,
        NpgsqlConnectionStringBuilder target,
        CancellationToken cancellationToken)
    {
        var ageInfo = new ProcessStartInfo("age")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        ageInfo.ArgumentList.Add("--decrypt");
        ageInfo.ArgumentList.Add("--identity");
        ageInfo.ArgumentList.Add(identityFile);
        ageInfo.ArgumentList.Add(encryptedArchivePath);

        var restoreInfo = new ProcessStartInfo("pg_restore")
        {
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        AddConnectionArguments(restoreInfo, target);
        foreach (var argument in new[]
                 {
                     "--exit-on-error",
                     "--single-transaction",
                     "--no-owner",
                     "--no-acl",
                     "-"
                 })
        {
            restoreInfo.ArgumentList.Add(argument);
        }

        await PipeProcessOutputAsync(ageInfo, restoreInfo, cancellationToken);
    }

    public static async Task<string> HashFileAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static async Task<(long Length, string Sha256)> HashStreamAsync(
        Stream stream,
        CancellationToken cancellationToken)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[128 * 1024];
        long length = 0;
        int read;
        while ((read = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            hash.AppendData(buffer, 0, read);
            length += read;
        }

        return (length, Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }

    private static async Task PipeProcessOutputAsync(
        ProcessStartInfo producerInfo,
        ProcessStartInfo consumerInfo,
        CancellationToken cancellationToken)
    {
        using var producer = Process.Start(producerInfo)
            ?? throw new InvalidOperationException($"Could not start {producerInfo.FileName}.");
        Process? consumer = null;
        try
        {
            consumer = Process.Start(consumerInfo)
                ?? throw new InvalidOperationException($"Could not start {consumerInfo.FileName}.");
            var producerErrorTask = producer.StandardError.ReadToEndAsync();
            var consumerErrorTask = consumer.StandardError.ReadToEndAsync();
            await producer.StandardOutput.BaseStream.CopyToAsync(
                consumer.StandardInput.BaseStream,
                cancellationToken);
            consumer.StandardInput.Close();
            await Task.WhenAll(
                producer.WaitForExitAsync(cancellationToken),
                consumer.WaitForExitAsync(cancellationToken));
            _ = await producerErrorTask;
            _ = await consumerErrorTask;
            if (producer.ExitCode != 0)
            {
                throw new ExternalToolException(producerInfo.FileName, producer.ExitCode);
            }

            if (consumer.ExitCode != 0)
            {
                throw new ExternalToolException(consumerInfo.FileName, consumer.ExitCode);
            }
        }
        catch
        {
            await StopAndWaitAsync(producer);
            if (consumer is not null)
            {
                await StopAndWaitAsync(consumer);
            }

            throw;
        }
        finally
        {
            consumer?.Dispose();
        }
    }

    private static void AddConnectionArguments(
        ProcessStartInfo startInfo,
        NpgsqlConnectionStringBuilder connection)
    {
        if (string.IsNullOrWhiteSpace(connection.Host) ||
            string.IsNullOrWhiteSpace(connection.Username) ||
            string.IsNullOrWhiteSpace(connection.Database))
        {
            throw new InvalidOperationException("The PostgreSQL connection must include host, username, and database.");
        }

        startInfo.ArgumentList.Add("--host");
        startInfo.ArgumentList.Add(connection.Host);
        startInfo.ArgumentList.Add("--port");
        startInfo.ArgumentList.Add(connection.Port.ToString(System.Globalization.CultureInfo.InvariantCulture));
        startInfo.ArgumentList.Add("--username");
        startInfo.ArgumentList.Add(connection.Username);
        startInfo.ArgumentList.Add("--dbname");
        startInfo.ArgumentList.Add(connection.Database);
        startInfo.Environment["PGPASSWORD"] = connection.Password;
        startInfo.Environment["PGSSLMODE"] = connection.SslMode switch
        {
            SslMode.Disable => "disable",
            SslMode.Allow => "allow",
            SslMode.Prefer => "prefer",
            SslMode.Require => "require",
            SslMode.VerifyCA => "verify-ca",
            SslMode.VerifyFull => "verify-full",
            _ => "require"
        };
        startInfo.Environment["PGCONNECT_TIMEOUT"] =
            connection.Timeout.ToString(System.Globalization.CultureInfo.InvariantCulture);
        startInfo.Environment["PGAPPNAME"] = "lamp-wisdom-database-backup";
    }

    private static void KillIfRunning(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
        }
    }

    private static async Task StopAndWaitAsync(Process process)
    {
        KillIfRunning(process);
        try
        {
            await process.WaitForExitAsync(CancellationToken.None);
        }
        catch (InvalidOperationException)
        {
        }
    }

    [GeneratedRegex(@"\b(\d+)\.\d+", RegexOptions.CultureInvariant)]
    private static partial Regex MajorVersionRegex();
}

public sealed class ExternalToolException(string toolName, int exitCode)
    : Exception($"{toolName} exited with code {exitCode}.")
{
    public string ToolName { get; } = toolName;
    public int ExitCode { get; } = exitCode;
}
