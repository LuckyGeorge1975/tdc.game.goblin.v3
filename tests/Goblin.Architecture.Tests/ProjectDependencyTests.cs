using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Goblin.Architecture.Tests;

public sealed class ProjectDependencyTests
{
    [Fact]
    public async Task ProductProjectsRespectDocumentedReferences()
    {
        var root = RepositoryRoot();
        var policy = ReadPolicy(root);
        var projects = Directory.GetFiles(Path.Combine(root, "src"), "*.csproj", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(root, path).Split(Path.DirectorySeparatorChar)
                .Any(part => part is "bin" or "obj"))
            .Order(StringComparer.Ordinal).ToArray();
        Assert.NotEmpty(projects);
        var knownPaths = projects.ToHashSet(OperatingSystem.IsWindows()
            ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var errors = new List<string>();

        foreach (var project in projects)
        {
            var name = Path.GetFileNameWithoutExtension(project);
            errors.AddRange(ValidateReferences(name, [], policy));
            foreach (var configuration in new[] { "Debug", "Release" })
            {
                // MSBuild evaluation includes references from imports and conditions, not just literal XML.
                var evaluation = await EvaluateProject(root, project, configuration);
                var assemblyName = evaluation.GetProperty("Properties").GetProperty("AssemblyName").GetString();
                if (assemblyName != name)
                    errors.Add($"{name}: AssemblyName differs from documented project identity: {assemblyName}");
                var references = evaluation.GetProperty("Items").GetProperty("ProjectReference")
                    .EnumerateArray().Select(item => Path.GetFullPath(item.GetProperty("FullPath").GetString()!))
                    .ToArray();
                foreach (var reference in references.Where(reference => !knownPaths.Contains(reference)))
                    errors.Add($"{name}: reference outside discovered src projects: {Path.GetRelativePath(root, reference)}");
                errors.AddRange(ValidateReferences(name, references.Select(Path.GetFileNameWithoutExtension)!, policy));
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors.Distinct()));
    }

    [Theory]
    [InlineData("allowed-project.xml", false)]
    [InlineData("forbidden-project.xml", true)]
    public void DocumentedPolicyAcceptsOrRejectsFixtures(string file, bool rejected)
    {
        var root = RepositoryRoot();
        var fixture = XDocument.Load(Path.Combine(root, "tests", "Goblin.Architecture.Tests", "Fixtures", file));
        var name = fixture.Descendants("AssemblyName").Single().Value;
        var references = fixture.Descendants("ProjectReference")
            .Select(item => Path.GetFileNameWithoutExtension(item.Attribute("Include")!.Value));
        var errors = ValidateReferences(name, references!, ReadPolicy(root));
        Assert.Equal(rejected, errors.Count != 0);
        if (rejected)
            Assert.Contains("Goblin.Ai -> Goblin.Rules is forbidden", errors);
    }

    [Theory]
    [InlineData("Goblin.Unregistered", "Goblin.Contracts")]
    [InlineData("Goblin.Contracts", "Goblin.Unregistered")]
    public void UnknownProductsCannotBypassPolicy(string source, string target)
    {
        Assert.NotEmpty(ValidateReferences(source, [target], ReadPolicy(RepositoryRoot())));
    }

    private static List<string> ValidateReferences(string name, IEnumerable<string> references,
        Dictionary<string, HashSet<string>> policy)
    {
        if (!policy.TryGetValue(name, out var allowed))
            return [$"{name}: undocumented product project"];
        return references.Where(target => !allowed.Contains(target))
            .Select(target => $"{name} -> {target} is forbidden").ToList();
    }

    private static Dictionary<string, HashSet<string>> ReadPolicy(string root)
    {
        // The reviewed contracts table is the source; do not maintain a second allowlist here.
        var policy = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var line in File.ReadLines(Path.Combine(root, "docs", "contracts.md")))
        {
            var cells = line.Split('|', StringSplitOptions.TrimEntries);
            if (cells.Length != 5)
                continue;
            var names = Regex.Matches(cells[1], "`(Goblin\\.[^`]+)`")
                .Select(match => match.Groups[1].Value).ToArray();
            if (names.Length == 0)
                continue;
            // Text following ';' describes an explicitly optional future library, not a product reference.
            var referenceCell = cells[3].Split(';')[0];
            var allowed = referenceCell == "keine Produktassembly" ? [] : referenceCell.Split(',')
                .Select(value => "Goblin." + value.Trim()).ToArray();
            foreach (var name in names)
                Assert.True(policy.TryAdd(name, new HashSet<string>(allowed, StringComparer.Ordinal)),
                    $"Duplicate architecture row: {name}");
        }
        Assert.NotEmpty(policy);
        Assert.Contains("Goblin.Contracts", policy.Keys);
        foreach (var target in policy.Values.SelectMany(value => value))
            Assert.Contains(target, policy.Keys);
        return policy;
    }

    private static async Task<JsonElement> EvaluateProject(string root, string project, string configuration)
    {
        var start = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        foreach (var argument in new[] { "msbuild", project, "-nologo", "-getProperty:AssemblyName",
                     "-getItem:ProjectReference", $"-property:Configuration={configuration}" })
            start.ArgumentList.Add(argument);
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw new TimeoutException($"MSBuild evaluation exceeded 30 seconds: {project}");
        }
        Assert.True(process.ExitCode == 0, await error + await output);
        using var json = JsonDocument.Parse(await output);
        return json.RootElement.Clone();
    }

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory != null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "Goblin.slnx")))
                return directory.FullName;
        throw new DirectoryNotFoundException("Tests require a checkout containing Goblin.slnx and docs/contracts.md.");
    }
}
