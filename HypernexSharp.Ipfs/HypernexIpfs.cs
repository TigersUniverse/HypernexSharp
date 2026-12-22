using Ipfs;
using Ipfs.CoreApi;
using Ipfs.Engine;

namespace HypernexSharp.Ipfs;

public class HypernexIpfs : IDisposable
{
    private readonly IpfsEngine engine = new();
    
    private static T Clamp<T>(T val, T min, T max) where T : IComparable<T>
    {
        if (val.CompareTo(min) < 0) return min;
        return val.CompareTo(max) > 0 ? max : val;
    }

    /// <summary>
    /// Checks if a provided cId is an IPFS Content Id or a Uri
    /// </summary>
    /// <param name="potentialCId">THe potential Content Id or Uri input</param>
    /// <returns>Whether the provided input is a cId or not</returns>
    public static bool IsIpfs(string potentialCId) =>
        potentialCId.Contains("https://") || potentialCId.Contains("http://");

    /// <summary>
    /// Gets a list of all files pinned on the Node.
    /// </summary>
    /// <returns>cIds of every file pinned</returns>
    public async Task<string[]> GetPinnedFiles()
    {
        IEnumerable<Cid> pins = await engine.Pin.ListAsync();
        return pins.Select(x => x.ToString()).ToArray();
    }

    /// <summary>
    /// Publishes a file to the network. If it is pinned, it will retain in local cache, otherwise, it will be GC'd.
    /// </summary>
    /// <param name="filePath">The path to the file being published</param>
    /// <param name="pinFile">Whether or not to pin the file</param>
    /// <param name="progress">Progress bar for uploading content to network</param>
    /// <param name="token">Cancellable action</param>
    /// <returns>The cId of the upload</returns>
    /// <exception cref="NullReferenceException">Invalid file path</exception>
    public async Task<string> PublishFile(string filePath, bool pinFile = false, Action<float>? progress = null, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new NullReferenceException();
        long totalBytes = new FileInfo(filePath).Length;
        AddFileOptions options = new AddFileOptions
        {
            Pin = pinFile,
            Progress = new Progress<TransferProgress>(p =>
            {
                if(progress == null) return;
                float percentage = totalBytes == 0 ? 1f : Clamp((float)p.Bytes / totalBytes, 0f, 1f);
                progress.Invoke(percentage);
            })
        };
        IFileSystemNode node = await engine.FileSystem.AddFileAsync(filePath, options, token);
        return node.Id;
    }

    /// <summary>
    /// Downloads a file from the network
    /// </summary>
    /// <param name="cId">The Content Id to get</param>
    /// <param name="outPath">Where to save the file to</param>
    /// <param name="token">Cancellable action</param>
    /// <exception cref="NullReferenceException">Invalid cId or output path</exception>
    public async Task<bool> TryWriteFileToPath(string cId, string outPath, CancellationToken token = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(cId) || string.IsNullOrEmpty(outPath))
                throw new NullReferenceException();
            using Stream stream = await engine.FileSystem.ReadFileAsync(cId, token);
            if (stream == null) return false;
            using FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.ReadWrite,
                FileShare.ReadWrite | FileShare.Delete);
            await stream.CopyToAsync(fs);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public void Dispose() => engine.Dispose();
}