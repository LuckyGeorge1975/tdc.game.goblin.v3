using System.Text.Json;
using System.Text.Json.Nodes;
using Goblin.Contracts;

namespace Goblin.Content;

/// <summary>
/// Loads a normalized StartSnapshot from a registered source. Order of the pipeline:
/// request schema → byte limit → strict structural decode → host limits → declared versions → references →
/// digest (only when nothing else is wrong). Only an unreadable source is Unavailable. No rules, no engine admission.
/// The loader holds no mutable state; every call works on its own buffers and returns a fresh result.
/// </summary>
public sealed class ContentLoader(IContentSourceReader reader, ContentVersions? versions = null) : IContentLoader
{
    private readonly ContentVersions _versions = versions ?? ContentVersions.Baseline;

    public async ValueTask<ContentResult> LoadAsync(ContentRequest request, RequestLimits limits, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request); ArgumentNullException.ThrowIfNull(limits);
        cancellationToken.ThrowIfCancellationRequested();
        if (request.ExpectedSchema != _versions.Content) return Invalid(ValidationCode.UnsupportedSchemaVersion, ["expectedSchema"]);

        var read = await reader.ReadAsync(request.Source, limits.MaximumFrameBytes, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        switch (read)
        {
            case ContentRead.UnavailableCase: return new ContentResult.UnavailableCase(request.Source);
            case ContentRead.RejectedPathCase: return Invalid(ValidationCode.InvalidValue, ["source", "path"]);
            case ContentRead.TooLargeCase: return Invalid(ValidationCode.HostLimitExceeded, []);
            case not ContentRead.BytesCase: throw new InvalidOperationException("Unknown content read outcome.");
        }
        var bytes = ((ContentRead.BytesCase)read).Data;
        if ((ulong)bytes.LongLength > limits.MaximumFrameBytes) return Invalid(ValidationCode.HostLimitExceeded, []);

        StartSnapshot snapshot; byte[] canonical; JsonNode? tree;
        try
        {
            snapshot = ContractJson.DeserializeHost<StartSnapshot>(bytes);
            // Limits and reference paths refer to the normalized (C1-ORDER) form, the same form the digest binds.
            canonical = ContractJson.SerializeHost(snapshot);
            tree = JsonNode.Parse(canonical);
        }
        catch (ContractValidationException ex) { return new ContentResult.InvalidCase(new Seq<ValidationIssue>([ex.Issue])); }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException or FormatException or NotSupportedException)
        { return Invalid(ValidationCode.InvalidValue, []); }
        cancellationToken.ThrowIfCancellationRequested();

        var issues = new IssueList();
        WireLimits.Check(tree, limits, issues);
        if (issues.Count == 0)
        {
            Versions(snapshot.Versions, issues);
            ReferenceChecks.Run(snapshot, issues);
        }
        cancellationToken.ThrowIfCancellationRequested();
        if (issues.Count == 0)
        {
            var computed = ContentDigest.FromCanonical(canonical);
            if (snapshot.Digest != computed) issues.Add(ValidationCode.DigestMismatch, ["digest"]);
            else if (request.ExpectedDigest is Option<Digest>.SomeCase expected && expected.Value != computed)
                issues.Add(ValidationCode.DigestMismatch, ["expectedDigest"]);
        }
        return issues.Count == 0 ? new ContentResult.LoadedCase(snapshot) : new ContentResult.InvalidCase(Cap(issues.Items, limits.MaximumValidationIssues));
    }

    private void Versions(VersionSet actual, IssueList issues)
    {
        if (actual.Contract != _versions.Contract) issues.Add(ValidationCode.UnsupportedSchemaVersion, ["versions", "contract"]);
        if (actual.Content != _versions.Content) issues.Add(ValidationCode.UnsupportedSchemaVersion, ["versions", "content"]);
        if (actual.Replay != _versions.Replay) issues.Add(ValidationCode.UnsupportedSchemaVersion, ["versions", "replay"]);
        if (actual.Rules != _versions.Rules) issues.Add(ValidationCode.UnsupportedRulesVersion, ["versions", "rules"]);
        if (actual.Engine != _versions.Engine) issues.Add(ValidationCode.UnsupportedEngineVersion, ["versions", "engine"]);
    }

    /// <summary>
    /// At most <paramref name="maximum"/> issues (at least one). When more exist, the last slot is a HostLimitExceeded marker
    /// at the root so the truncation is never silent.
    /// </summary>
    private static Seq<ValidationIssue> Cap(IReadOnlyList<ValidationIssue> issues, uint maximum)
    {
        var limit = (int)Math.Min(Math.Max(maximum, 1u), int.MaxValue);
        if (issues.Count <= limit) return new Seq<ValidationIssue>(issues);
        var kept = issues.Take(limit - 1).Append(IssueList.Make(ValidationCode.HostLimitExceeded, []));
        return new Seq<ValidationIssue>(kept);
    }

    private static ContentResult Invalid(ValidationCode code, object[] path) => new ContentResult.InvalidCase(new Seq<ValidationIssue>([IssueList.Make(code, path)]));
}
