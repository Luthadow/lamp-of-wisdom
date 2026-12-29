using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace LampOfWisdom.DatabaseBackup;

public sealed class R2BackupStore : IBackupStore
{
    private readonly IAmazonS3 _reader;
    private readonly IAmazonS3? _writer;
    private readonly string _bucket;

    public R2BackupStore(BackupConfiguration configuration)
    {
        _bucket = configuration.R2Bucket;
        _reader = CreateClient(
            configuration.R2Endpoint,
            configuration.R2ReadAccessKeyId,
            configuration.R2ReadSecretAccessKey);
        if (configuration.R2WriteAccessKeyId is not null &&
            configuration.R2WriteSecretAccessKey is not null)
        {
            _writer = CreateClient(
                configuration.R2Endpoint,
                configuration.R2WriteAccessKeyId,
                configuration.R2WriteSecretAccessKey);
        }
    }

    public async Task UploadAsync(string key, string filePath, CancellationToken cancellationToken)
    {
        var writer = _writer ?? throw new InvalidOperationException("R2 write credentials are not configured.");
        await writer.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            FilePath = filePath,
            ContentType = "application/octet-stream"
        }, cancellationToken);
    }

    public async Task<(long Length, string Sha256)> VerifyAsync(
        string key,
        CancellationToken cancellationToken)
    {
        using var response = await _reader.GetObjectAsync(
            new GetObjectRequest { BucketName = _bucket, Key = key },
            cancellationToken);
        return await ExternalTools.HashStreamAsync(response.ResponseStream, cancellationToken);
    }

    public async Task DownloadAsync(
        string key,
        string destinationPath,
        CancellationToken cancellationToken)
    {
        using var response = await _reader.GetObjectAsync(
            new GetObjectRequest { BucketName = _bucket, Key = key },
            cancellationToken);
        await using var destination = new FileStream(
            destinationPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            128 * 1024,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        await response.ResponseStream.CopyToAsync(destination, cancellationToken);
        await destination.FlushAsync(cancellationToken);
    }

    public async Task PromoteAsync(
        string pendingKey,
        string verifiedKey,
        string localFilePath,
        long expectedLength,
        string expectedSha256,
        CancellationToken cancellationToken)
    {
        await UploadAsync(verifiedKey, localFilePath, cancellationToken);
        var uploaded = await VerifyAsync(verifiedKey, cancellationToken);
        BackupObjectVerifier.AssertMatches(
            expectedLength,
            expectedSha256,
            uploaded.Length,
            uploaded.Sha256);
    }

    public void Dispose()
    {
        _reader.Dispose();
        _writer?.Dispose();
    }

    private static IAmazonS3 CreateClient(string endpoint, string accessKeyId, string secretAccessKey)
    {
        var config = new AmazonS3Config
        {
            ServiceURL = endpoint,
            AuthenticationRegion = "auto",
            ForcePathStyle = true,
            MaxErrorRetry = 3
        };
        return new AmazonS3Client(new BasicAWSCredentials(accessKeyId, secretAccessKey), config);
    }
}
