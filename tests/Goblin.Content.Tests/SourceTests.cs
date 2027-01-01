using Goblin.Content;
using Goblin.Contracts;
using Xunit;
using static Goblin.Content.Tests.ContentFixture;

namespace Goblin.Content.Tests;

public sealed class SourceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "goblin-content-" + Guid.NewGuid().ToString("N"));
    public SourceTests() { Directory.CreateDirectory(Path.Combine(_root, "levels")); }
    public void Dispose() { try { Directory.Delete(_root, true); } catch (IOException) { } }

    private ContentLoader FileLoader() => new(new CompositeContentSourceReader(file: new RelativeFileContentSource(Path.Combine(_root))));
    private static ContentRequest File(string path) => new(new ContentSource.RelativeFileCase(path), new VersionId("goblin.content.v1"), Option<Digest>.None);
    private Task<ContentResult> LoadFile(string path, RequestLimits? limits = null) => FileLoader().LoadAsync(File(path), limits ?? Limits, TestContext.Current.CancellationToken).AsTask();

    [Fact]
    public async Task Relative_file_loads_like_embedded()
    {
        var bytes = Bytes(Valid()); await System.IO.File.WriteAllBytesAsync(Path.Combine(_root, "levels", "one.json"), bytes, TestContext.Current.CancellationToken);
        var file = Assert.IsType<ContentResult.LoadedCase>(await LoadFile("levels/one.json"));
        var embedded = Assert.IsType<ContentResult.LoadedCase>(await LoadBytes(bytes));
        Assert.Equal(Bytes(embedded.Snapshot), Bytes(file.Snapshot));
    }

    [Fact]
    public async Task Missing_unknown_and_unsupported_sources_are_unavailable_and_name_the_source()
    {
        Assert.Equal(new ContentSource.RelativeFileCase("levels/none.json"), Assert.IsType<ContentResult.UnavailableCase>(await LoadFile("levels/none.json")).Source);
        Assert.IsType<ContentResult.UnavailableCase>(await LoadFile("levels")); // a directory is not content
        var embedded = Loader(Bytes(Valid())); var missing = new ContentRequest(new ContentSource.EmbeddedCase(new ContentId("nope")), new VersionId("goblin.content.v1"), Option<Digest>.None);
        Assert.IsType<ContentResult.UnavailableCase>(await embedded.LoadAsync(missing, Limits, TestContext.Current.CancellationToken));
        var https = new ContentRequest(new ContentSource.HttpsCase("https://example.invalid/level.json"), new VersionId("goblin.content.v1"), Option<Digest>.None);
        Assert.Equal(https.Source, Assert.IsType<ContentResult.UnavailableCase>(await embedded.LoadAsync(https, Limits, TestContext.Current.CancellationToken)).Source);
    }

    [Theory]
    [InlineData("../outside.json")]
    [InlineData("levels/../../outside.json")]
    [InlineData("/etc/passwd")]
    [InlineData("levels//one.json")]
    [InlineData("./levels/one.json")]
    [InlineData("levels\\one.json")]
    [InlineData("C:/x.json")]
    [InlineData("levels/one.json/")]
    [InlineData("")]
    public async Task Paths_that_are_not_plain_relative_paths_are_invalid_requests_never_file_access(string path)
    {
        Assert.Equal(["InvalidValue@/source/path"], Issues(await LoadFile(path)));
    }

    [Fact]
    public async Task A_link_inside_the_root_cannot_reach_outside_it()
    {
        if (OperatingSystem.IsWindows()) return; // symlink creation needs privileges there
        var outside = Path.Combine(Path.GetTempPath(), "goblin-outside-" + Guid.NewGuid().ToString("N") + ".json");
        await System.IO.File.WriteAllBytesAsync(outside, Bytes(Valid()), TestContext.Current.CancellationToken);
        try
        {
            System.IO.File.CreateSymbolicLink(Path.Combine(_root, "levels", "link.json"), outside);
            Directory.CreateSymbolicLink(Path.Combine(_root, "dirlink"), Path.GetDirectoryName(outside)!);
            Assert.Equal(["InvalidValue@/source/path"], Issues(await LoadFile("levels/link.json")));
            Assert.Equal(["InvalidValue@/source/path"], Issues(await LoadFile("dirlink/" + Path.GetFileName(outside))));
        }
        finally { System.IO.File.Delete(outside); }
    }

    [Fact]
    public async Task Oversize_file_is_refused_without_reading_it_all()
    {
        var path = Path.Combine(_root, "levels", "big.json");
        await using (var stream = System.IO.File.Create(path)) { stream.SetLength(50_000_000); }
        var limits = Limits with { MaximumFrameBytes = 1_000 };
        Assert.Equal(["HostLimitExceeded@/"], Issues(await LoadFile("levels/big.json", limits)));
    }

    [Fact]
    public async Task Empty_file_is_a_format_error_not_unavailable()
    {
        await System.IO.File.WriteAllBytesAsync(Path.Combine(_root, "levels", "empty.json"), [], TestContext.Current.CancellationToken);
        Assert.Equal(["InvalidValue@/"], Issues(await LoadFile("levels/empty.json")));
    }
}
