using Npgsql;

namespace LampOfWisdom.Backend.Extensions;

public static class DatabaseConnectionString
{
    public static string FromEnvironment(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException("A PostgreSQL connection target must be configured.");
        }

        if (value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return FromPostgresUri(value);
        }

        try
        {
            var builder = new NpgsqlConnectionStringBuilder(value);
            if (string.IsNullOrWhiteSpace(builder.Host) ||
                string.IsNullOrWhiteSpace(builder.Database) ||
                string.IsNullOrWhiteSpace(builder.Username))
            {
                throw new InvalidOperationException(
                    "A PostgreSQL connection string must include a host, database, and username.");
            }

            return builder.ConnectionString;
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException(
                "The configured PostgreSQL connection string is invalid.",
                exception);
        }
    }

    private static string FromPostgresUri(string value)
    {
        ValidatePercentEncoding(value);
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != "postgres" && uri.Scheme != "postgresql") ||
            string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new InvalidOperationException("The configured PostgreSQL URI is invalid.");
        }

        var userInfo = uri.GetComponents(UriComponents.UserInfo, UriFormat.UriEscaped);
        var credentialSeparator = userInfo.IndexOf(':');
        if (credentialSeparator <= 0 || credentialSeparator == userInfo.Length - 1)
        {
            throw new InvalidOperationException(
                "The configured PostgreSQL URI must include a username and password.");
        }

        var path = uri.GetComponents(UriComponents.Path, UriFormat.UriEscaped);
        if (string.IsNullOrWhiteSpace(path) || path.Contains('/'))
        {
            throw new InvalidOperationException(
                "The configured PostgreSQL URI must include exactly one database path component.");
        }

        var username = DecodeUriComponent(userInfo[..credentialSeparator]);
        var password = DecodeUriComponent(userInfo[(credentialSeparator + 1)..]);
        var database = DecodeUriComponent(path);
        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(database))
        {
            throw new InvalidOperationException(
                "The configured PostgreSQL URI must include a username, password, and database.");
        }

        var port = uri.IsDefaultPort || uri.Port == -1 ? 5432 : uri.Port;
        if (port is < 1 or > 65535)
        {
            throw new InvalidOperationException("The configured PostgreSQL URI contains an invalid port.");
        }

        var sslMode = SslMode.Require;
        var query = uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped);
        if (!string.IsNullOrEmpty(query))
        {
            var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var parameter in query.Split('&'))
            {
                var separator = parameter.IndexOf('=');
                if (separator <= 0 || separator == parameter.Length - 1)
                {
                    throw new InvalidOperationException(
                        "The configured PostgreSQL URI contains a malformed query parameter.");
                }

                var key = DecodeUriComponent(parameter[..separator]);
                var parameterValue = DecodeUriComponent(parameter[(separator + 1)..]);
                if (!seenKeys.Add(key))
                {
                    throw new InvalidOperationException(
                        "The configured PostgreSQL URI contains a duplicate query parameter.");
                }

                if (!key.Equals("sslmode", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "The configured PostgreSQL URI contains an unsupported query parameter.");
                }

                sslMode = parameterValue.ToLowerInvariant() switch
                {
                    "disable" => SslMode.Disable,
                    "allow" => SslMode.Allow,
                    "prefer" => SslMode.Prefer,
                    "require" => SslMode.Require,
                    "verify-ca" => SslMode.VerifyCA,
                    "verify-full" => SslMode.VerifyFull,
                    _ => throw new InvalidOperationException(
                        "The configured PostgreSQL URI contains an unsupported SSL mode.")
                };
            }
        }

        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = port,
            Database = database,
            Username = username,
            Password = password,
            SslMode = sslMode
        }.ConnectionString;
    }

    private static string DecodeUriComponent(string value)
    {
        ValidatePercentEncoding(value);
        return Uri.UnescapeDataString(value);
    }

    private static void ValidatePercentEncoding(string value)
    {
        for (var index = 0; index < value.Length; index++)
        {
            if (value[index] != '%')
            {
                continue;
            }

            if (index + 2 >= value.Length ||
                !Uri.IsHexDigit(value[index + 1]) ||
                !Uri.IsHexDigit(value[index + 2]))
            {
                throw new InvalidOperationException(
                    "The configured PostgreSQL URI contains invalid percent-encoding.");
            }

            index += 2;
        }
    }
}
