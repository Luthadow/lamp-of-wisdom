using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface IEmailPayloadProtection
{
    string Protect<T>(T payload);
    T Unprotect<T>(string protectedValue);
}

public sealed class EmailPayloadProtection(EmailPayloadProtectionOptions options) : IEmailPayloadProtection
{
    private const int NonceLength = 12;
    private const int TagLength = 16;
    private static readonly byte[] Purpose = Encoding.UTF8.GetBytes("lamp-of-wisdom/email-outbox/v1");

    public string Protect<T>(T payload)
    {
        var plainBytes = JsonSerializer.SerializeToUtf8Bytes(payload);
        var nonce = RandomNumberGenerator.GetBytes(NonceLength);
        var cipherBytes = new byte[plainBytes.Length];
        var tag = new byte[TagLength];
        var key = DeriveKey();

        try
        {
            using var aes = new AesGcm(key, TagLength);
            aes.Encrypt(nonce, plainBytes, cipherBytes, tag, Purpose);
            return Convert.ToBase64String([.. nonce, .. tag, .. cipherBytes]);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(plainBytes);
        }
    }

    public T Unprotect<T>(string protectedValue)
    {
        var protectedBytes = Convert.FromBase64String(protectedValue);
        if (protectedBytes.Length < NonceLength + TagLength)
        {
            throw new CryptographicException("Protected email payload is malformed.");
        }

        var nonce = protectedBytes.AsSpan(0, NonceLength);
        var tag = protectedBytes.AsSpan(NonceLength, TagLength);
        var cipherBytes = protectedBytes.AsSpan(NonceLength + TagLength);
        var plainBytes = new byte[cipherBytes.Length];
        var key = DeriveKey();

        try
        {
            using var aes = new AesGcm(key, TagLength);
            aes.Decrypt(nonce, cipherBytes, tag, plainBytes, Purpose);
            return JsonSerializer.Deserialize<T>(plainBytes)
                ?? throw new JsonException("Protected email payload deserialized to null.");
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
            CryptographicOperations.ZeroMemory(plainBytes);
        }
    }

    private byte[] DeriveKey()
    {
        if (!options.HasValidEncryptionKey)
        {
            throw new InvalidOperationException(
                $"{EmailPayloadProtectionOptions.EncryptionKeyVariable} must contain at least " +
                $"{EmailPayloadProtectionOptions.MinimumEncryptionKeyBytes} UTF-8 bytes.");
        }

        return HMACSHA256.HashData(Encoding.UTF8.GetBytes(options.EncryptionKey), Purpose);
    }
}
