using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>Outcome of reading raw content bytes. Only an unreadable source is <see cref="UnavailableCase"/>.</summary>
public abstract record ContentRead
{
    private protected ContentRead() { }
    public sealed record BytesCase(byte[] Data) : ContentRead;
    /// <summary>The source holds more than the permitted number of bytes. Nothing beyond the limit is returned.</summary>
    public sealed record TooLargeCase() : ContentRead;
    public sealed record UnavailableCase() : ContentRead;
    /// <summary>The request itself names a source that is not permitted (for example a path escaping the content root).</summary>
    public sealed record RejectedPathCase() : ContentRead;
}

/// <summary>Supplies raw bytes for a <see cref="ContentSource"/>. Implementations must honor the byte limit and cancellation.</summary>
public interface IContentSourceReader
{
    ValueTask<ContentRead> ReadAsync(ContentSource source, uint maximumBytes, CancellationToken cancellationToken);
}

/// <summary>Reads bytes registered at composition time. Registered arrays are copied; later caller changes have no effect.</summary>
public sealed class EmbeddedContentSources : IContentSourceReader
{
    private readonly IReadOnlyDictionary<string, byte[]> _items;

    public EmbeddedContentSources(IEnumerable<KeyValuePair<string, byte[]>> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var copy = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var (id, bytes) in items) copy.Add(id, (byte[])bytes.Clone());
        _items = copy;
    }

    public ValueTask<ContentRead> ReadAsync(ContentSource source, uint maximumBytes, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (source is not ContentSource.EmbeddedCase embedded || !_items.TryGetValue(embedded.Id.Value, out var bytes))
            return ValueTask.FromResult<ContentRead>(new ContentRead.UnavailableCase());
        return ValueTask.FromResult<ContentRead>(bytes.LongLength > maximumBytes
            ? new ContentRead.TooLargeCase() : new ContentRead.BytesCase((byte[])bytes.Clone()));
    }
}

/// <summary>
/// Reads regular files below one configured root. Only plain relative paths are accepted: no rooted or drive paths,
/// no empty/dot segments, no backslashes, no control characters and no link or reparse point along the way.
/// </summary>
public sealed class RelativeFileContentSource : IContentSourceReader
{
    private readonly string _root;

    public RelativeFileContentSource(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrEmpty(rootDirectory);
        _root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(rootDirectory));
    }

    public async ValueTask<ContentRead> ReadAsync(ContentSource source, uint maximumBytes, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (source is not ContentSource.RelativeFileCase file) return new ContentRead.UnavailableCase();
        var segments = file.Path.Split('/');
        if (file.Path.Length == 0 || segments.Any(s => s.Length == 0 || s is "." or ".." || s.Any(c => c is '\\' or ':' or '\0' || char.IsControl(c))))
            return new ContentRead.RejectedPathCase();
        try
        {
            var current = _root;
            foreach (var segment in segments)
            {
                current = Path.Combine(current, segment);
                var info = new FileInfo(current);
                if (info.Exists is false && Directory.Exists(current) is false) return new ContentRead.UnavailableCase();
                if (info.Attributes.HasFlag(FileAttributes.ReparsePoint) || info.LinkTarget is not null) return new ContentRead.RejectedPathCase();
            }
            if (!File.Exists(current)) return new ContentRead.UnavailableCase();
            await using var stream = new FileStream(current, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
            // Read at most limit+1 bytes: enough to detect oversize without buffering an unbounded file.
            var buffer = new byte[Math.Min((long)maximumBytes + 1, stream.Length + 1)];
            var total = 0;
            while (total < buffer.Length)
            {
                var read = await stream.ReadAsync(buffer.AsMemory(total), cancellationToken).ConfigureAwait(false);
                if (read == 0) break;
                total += read;
            }
            return total > maximumBytes ? new ContentRead.TooLargeCase() : new ContentRead.BytesCase(buffer[..total]);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            return new ContentRead.UnavailableCase();
        }
    }
}

/// <summary>Routes each source kind to its reader. A kind without a reader (for example later HTTPS) is unavailable.</summary>
public sealed class CompositeContentSourceReader(IContentSourceReader? embedded = null, IContentSourceReader? file = null, IContentSourceReader? https = null) : IContentSourceReader
{
    public ValueTask<ContentRead> ReadAsync(ContentSource source, uint maximumBytes, CancellationToken cancellationToken)
    {
        var reader = source switch
        {
            ContentSource.EmbeddedCase => embedded,
            ContentSource.RelativeFileCase => file,
            ContentSource.HttpsCase => https,
            _ => null
        };
        return reader is null ? ValueTask.FromResult<ContentRead>(new ContentRead.UnavailableCase()) : reader.ReadAsync(source, maximumBytes, cancellationToken);
    }
}
