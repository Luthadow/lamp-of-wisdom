using System.Text;

namespace LampOfWisdom.Backend.Options;

public sealed class EmailPayloadProtectionOptions
{
    public const string EncryptionKeyVariable = "EMAIL_ENCRYPTION_KEY";
    public const int MinimumEncryptionKeyBytes = 32;

    public string EncryptionKey { get; init; } = string.Empty;

    public bool HasValidEncryptionKey =>
        Encoding.UTF8.GetByteCount(EncryptionKey) >= MinimumEncryptionKeyBytes;

    public static EmailPayloadProtectionOptions FromConfiguration(IConfiguration configuration) => new()
    {
        EncryptionKey = configuration[EncryptionKeyVariable] ?? string.Empty
    };
}
