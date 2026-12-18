namespace PeakMediaRemoteMcpServer.Cache;

/// <summary>
/// Where the cached WAV bytes live, by cache key: the audio directory on the gateway's disk
/// (<see cref="FileSystemAudioStore"/>, the default) or an S3 bucket (<see cref="S3AudioStore"/>). The
/// <c>audio_cache</c> table stays the index; this seam holds only the bytes. Keys are well-formed cache
/// keys (hex + <c>.wav</c>).
/// </summary>
public interface IAudioStore
{
    /// <summary>Where the clips are kept, safe to log: a directory, or a bucket and prefix — never a credential.</summary>
    string Description { get; }

    /// <summary>Stores the clip's bytes under <paramref name="cacheKey"/>, replacing any earlier copy.</summary>
    Task<Result> PutAsync(string cacheKey, byte[] wav, CancellationToken cancellationToken);

    /// <summary>True when the clip's bytes are present.</summary>
    Task<Result<bool>> ExistsAsync(string cacheKey, CancellationToken cancellationToken);

    /// <summary>Opens the clip's bytes for reading; null when they are missing. The caller disposes the stream.</summary>
    Task<Result<Stream?>> OpenReadAsync(string cacheKey, CancellationToken cancellationToken);

    /// <summary>Removes the clip's bytes; succeeds when they are already gone.</summary>
    Task<Result> DeleteAsync(string cacheKey, CancellationToken cancellationToken);

    /// <summary>
    /// The readiness probe: succeeds when the store can be reached (the directory exists or can be made; the
    /// bucket answers a listing). A failure's message never names a path, bucket, host or credential.
    /// </summary>
    Task<Result> CheckAsync(CancellationToken cancellationToken);
}
