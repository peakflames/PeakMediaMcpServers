namespace PeakMediaRemoteMcpServer.Cache;

/// <summary>
/// The default audio store: one WAV file per cache key in the <see cref="AudioDirectory"/>
/// (<c>Storage:AudioDirectory</c>, or <c>audio/</c> beside the database). Writes go to a temporary file
/// first and are moved into place, so a reader never sees half a clip.
/// </summary>
public sealed class FileSystemAudioStore(AudioDirectory audio) : IAudioStore
{
    public string Description => $"file system at {audio.Path}";

    public async Task<Result> PutAsync(string cacheKey, byte[] wav, CancellationToken cancellationToken)
    {
        var path = audio.FileFor(cacheKey);
        var temporary = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await File.WriteAllBytesAsync(temporary, wav, cancellationToken);
            File.Move(temporary, path, overwrite: true);
            return Result.Ok();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            TryDelete(temporary);
            return Result.Fail(new Error("the clip could not be written to the audio directory").CausedBy(ex));
        }
    }

    public Task<Result<bool>> ExistsAsync(string cacheKey, CancellationToken cancellationToken)
    {
        return Task.FromResult(Result.Ok(File.Exists(audio.FileFor(cacheKey))));
    }

    public Task<Result<Stream?>> OpenReadAsync(string cacheKey, CancellationToken cancellationToken)
    {
        try
        {
            Stream stream = new FileStream(audio.FileFor(cacheKey), FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, 81920, useAsync: true);
            return Task.FromResult(Result.Ok<Stream?>(stream));
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return Task.FromResult(Result.Ok<Stream?>(null));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Task.FromResult(Result.Fail<Stream?>(new Error("the clip could not be read from the audio directory").CausedBy(ex)));
        }
    }

    public Task<Result> DeleteAsync(string cacheKey, CancellationToken cancellationToken)
    {
        try
        {
            File.Delete(audio.FileFor(cacheKey));
            return Task.FromResult(Result.Ok());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Task.FromResult(Result.Fail(new Error("the clip's audio file could not be deleted").CausedBy(ex)));
        }
    }

    public Task<Result> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            Directory.CreateDirectory(audio.Path);
            return Task.FromResult(Result.Ok());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Task.FromResult(Result.Fail(new Error("the audio directory is not reachable").CausedBy(ex)));
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Best effort: a leftover .tmp file is never read.
        }
    }
}
