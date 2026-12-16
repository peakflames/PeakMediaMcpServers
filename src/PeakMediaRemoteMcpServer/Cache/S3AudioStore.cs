using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace PeakMediaRemoteMcpServer.Cache;

/// <summary>
/// The audio store for a stateless gateway: one object per clip, <c>&lt;Storage:Audio:Prefix&gt;&lt;cacheKey&gt;</c>,
/// in the private bucket <c>Storage:Audio:Bucket</c>. The client carries no configured credentials: it
/// signs with the AWS identity the process runs under (the standard credential chain — instance or task
/// role, or the environment). <c>Storage:Audio:ServiceUrl</c> points it at an S3-compatible server instead.
/// Errors never carry the bucket URL or a credential.
/// </summary>
public sealed class S3AudioStore : IAudioStore, IDisposable
{
    private readonly IAmazonS3 _client;
    private readonly string _bucket;
    private readonly string _prefix;

    public S3AudioStore(AudioOptions options)
    {
        var config = new AmazonS3Config { ForcePathStyle = options.ForcePathStyle };
        if (!string.IsNullOrWhiteSpace(options.ServiceUrl))
        {
            config.ServiceURL = options.ServiceUrl;
            config.AuthenticationRegion = string.IsNullOrWhiteSpace(options.Region) ? "us-east-1" : options.Region;
        }
        else if (!string.IsNullOrWhiteSpace(options.Region))
        {
            config.RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region);
        }

        _client = new AmazonS3Client(config);
        _bucket = options.Bucket;
        _prefix = options.Prefix ?? string.Empty;
    }

    public string Description => string.IsNullOrEmpty(_prefix) ? $"S3 bucket {_bucket}" : $"S3 bucket {_bucket}, prefix {_prefix}";

    public async Task<Result> PutAsync(string cacheKey, byte[] wav, CancellationToken cancellationToken)
    {
        try
        {
            using var body = new MemoryStream(wav, writable: false);
            await _client.PutObjectAsync(
                new PutObjectRequest
                {
                    BucketName = _bucket,
                    Key = ObjectKey(cacheKey),
                    InputStream = body,
                    ContentType = "audio/wav",
                },
                cancellationToken);
            return Result.Ok();
        }
        catch (Exception ex) when (IsStoreFailure(ex))
        {
            return Result.Fail(new Error("the clip could not be stored in the S3 bucket").CausedBy(ex));
        }
    }

    public async Task<Result<bool>> ExistsAsync(string cacheKey, CancellationToken cancellationToken)
    {
        try
        {
            await _client.GetObjectMetadataAsync(_bucket, ObjectKey(cacheKey), cancellationToken);
            return Result.Ok(true);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return Result.Ok(false);
        }
        catch (Exception ex) when (IsStoreFailure(ex))
        {
            return Result.Fail<bool>(new Error("the S3 bucket could not be read").CausedBy(ex));
        }
    }

    public async Task<Result<Stream?>> OpenReadAsync(string cacheKey, CancellationToken cancellationToken)
    {
        try
        {
            // Disposing the response stream releases the response and its connection.
            var response = await _client.GetObjectAsync(_bucket, ObjectKey(cacheKey), cancellationToken);
            return Result.Ok<Stream?>(response.ResponseStream);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return Result.Ok<Stream?>(null);
        }
        catch (Exception ex) when (IsStoreFailure(ex))
        {
            return Result.Fail<Stream?>(new Error("the S3 bucket could not be read").CausedBy(ex));
        }
    }

    public async Task<Result> DeleteAsync(string cacheKey, CancellationToken cancellationToken)
    {
        try
        {
            // S3 answers a delete of a missing key with success, so a repeated delete is harmless.
            await _client.DeleteObjectAsync(_bucket, ObjectKey(cacheKey), cancellationToken);
            return Result.Ok();
        }
        catch (Exception ex) when (IsStoreFailure(ex))
        {
            return Result.Fail(new Error("the clip's object could not be deleted from the S3 bucket").CausedBy(ex));
        }
    }

    public async Task<Result> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            // One key under the prefix: proves the bucket exists and the gateway's identity may read it.
            await _client.ListObjectsV2Async(
                new ListObjectsV2Request { BucketName = _bucket, Prefix = _prefix, MaxKeys = 1 },
                cancellationToken);
            return Result.Ok();
        }
        catch (Exception ex) when (IsStoreFailure(ex))
        {
            return Result.Fail(new Error("the S3 bucket is not reachable").CausedBy(ex));
        }
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>A service answer (denied, no such bucket, …) or a network failure reaching the store.</summary>
    private static bool IsStoreFailure(Exception ex)
    {
        return ex is AmazonServiceException or AmazonClientException or HttpRequestException or IOException;
    }

    private string ObjectKey(string cacheKey)
    {
        return _prefix + cacheKey;
    }
}
