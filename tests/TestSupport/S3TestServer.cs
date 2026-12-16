using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace PeakMediaTestSupport;

/// <summary>
/// The throwaway S3-compatible server for the PostgreSQL suite run (Adobe S3Mock, <see cref="Image"/>):
/// one container per test run, started on first use, with a bucket per test. It stands in for AWS S3,
/// a boundary the product does not own; <see cref="S3RecordingProxy"/> in front of it shows what the gateway signs with.
/// The in-process gateway reaches it through the standard AWS credential chain: the first use sets
/// <c>AWS_ACCESS_KEY_ID</c> / <c>AWS_SECRET_ACCESS_KEY</c> in this test process (dummy values; no
/// configuration ever carries them). Needs Docker.
/// </summary>
public sealed class S3TestServer
{
    public const string Image = "adobe/s3mock:5.2.3";

    public const string Region = "us-east-1";

    private const int HttpPort = 9090;

    /// <summary>The test AWS identity's access key, which the gateway finds through the standard credential chain.</summary>
    public const string AccessKeyId = "peakmedia-test-access";

    private const string SecretAccessKey = "peakmedia-test-secret";

    private static readonly Lazy<Task<S3TestServer>> Shared = new(StartAsync);

    private readonly IContainer _container;

    private S3TestServer(IContainer container)
    {
        _container = container;
        ServiceUrl = $"http://{container.Hostname}:{container.GetMappedPublicPort(HttpPort)}";
        Admin = new AmazonS3Client(
            new BasicAWSCredentials(AccessKeyId, SecretAccessKey),
            new AmazonS3Config { ServiceURL = ServiceUrl, ForcePathStyle = true, AuthenticationRegion = Region });
    }

    /// <summary>The server's endpoint, as <c>Storage:Audio:ServiceUrl</c> takes it.</summary>
    public string ServiceUrl { get; }

    /// <summary>A client of the test's own, for the requirement's "the bucket should hold" checks.</summary>
    public IAmazonS3 Admin { get; }

    /// <summary>The shared server, started on first use.</summary>
    public static Task<S3TestServer> GetAsync()
    {
        return Shared.Value;
    }

    /// <summary>Creates <paramref name="name"/> (a fresh unique bucket when null) unless it exists; returns its name.</summary>
    public async Task<string> CreateBucketAsync(string? name = null)
    {
        var bucket = name ?? $"t-{Guid.NewGuid():N}";
        try
        {
            await Admin.PutBucketAsync(new PutBucketRequest { BucketName = bucket });
        }
        catch (AmazonS3Exception ex) when (ex.ErrorCode is "BucketAlreadyOwnedByYou" or "BucketAlreadyExists")
        {
            // Created by an earlier test in this run.
        }

        return bucket;
    }

    /// <summary>In-process gateway settings that keep clips in <paramref name="bucket"/> under <paramref name="prefix"/> on this server.</summary>
    public Dictionary<string, string?> Settings(string bucket, string prefix = "")
    {
        return new Dictionary<string, string?>
        {
            ["Storage:Audio:Provider"] = "S3",
            ["Storage:Audio:Bucket"] = bucket,
            ["Storage:Audio:Prefix"] = prefix,
            ["Storage:Audio:Region"] = Region,
            ["Storage:Audio:ServiceUrl"] = ServiceUrl,
            ["Storage:Audio:ForcePathStyle"] = "true",
        };
    }

    /// <summary>The object's bytes, or null when the bucket does not hold it.</summary>
    public async Task<byte[]?> ReadObjectAsync(string bucket, string key)
    {
        try
        {
            using var response = await Admin.GetObjectAsync(bucket, key);
            using var bytes = new MemoryStream();
            await response.ResponseStream.CopyToAsync(bytes);
            return bytes.ToArray();
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task DeleteObjectAsync(string bucket, string key)
    {
        await Admin.DeleteObjectAsync(bucket, key);
    }

    /// <summary>
    /// Removes <paramref name="bucket"/> and every object in it, so a test's "the bucket does not exist" holds
    /// even when an earlier test in the run created a bucket of that name. A missing bucket is not an error.
    /// </summary>
    public async Task DeleteBucketAsync(string bucket)
    {
        try
        {
            ListObjectsV2Response page;
            do
            {
                page = await Admin.ListObjectsV2Async(new ListObjectsV2Request { BucketName = bucket });
                foreach (var item in page.S3Objects ?? [])
                {
                    await Admin.DeleteObjectAsync(bucket, item.Key);
                }
            }
            while (page.IsTruncated == true);

            await Admin.DeleteBucketAsync(bucket);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Already gone.
        }
    }

    private static async Task<S3TestServer> StartAsync()
    {
        // The gateway signs with the standard AWS credential chain; these dummy keys are what it finds.
        Environment.SetEnvironmentVariable("AWS_ACCESS_KEY_ID", AccessKeyId);
        Environment.SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", SecretAccessKey);
        var container = new ContainerBuilder(Image)
            .WithPortBinding(HttpPort, assignRandomHostPort: true)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request.ForPort(HttpPort).ForPath("/")))
            .Build();
        await container.StartAsync();
        return new S3TestServer(container);
    }
}
