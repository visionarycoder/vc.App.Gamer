using System.Reflection;
using System.Text.RegularExpressions;

namespace vc.Gamer.Manager.GameSession.Tests;

// VT-F-01..05: the Engine family contract rule (ADR-040) holds by project references.
public sealed class LayeringTests
{
    private static string Root()
    {
        string? dir = AppContext.BaseDirectory;
        while (dir is not null && !File.Exists(Path.Combine(dir, "Gamer.slnx")))
        {
            dir = Path.GetDirectoryName(dir);
        }

        return dir ?? throw new InvalidOperationException("Gamer.slnx not found.");
    }

    private static IEnumerable<(string Project, string Reference)> References(string folder) =>
        Directory.EnumerateFiles(Path.Combine(Root(), folder), "*.csproj", SearchOption.AllDirectories)
            .SelectMany(p => Regex.Matches(File.ReadAllText(p), "<ProjectReference Include=\"([^\"]+)\"")
                .Select(m => (Path.GetFileNameWithoutExtension(p), Path.GetFileNameWithoutExtension(m.Groups[1].Value.Replace('\\', '/')))));

    [Fact]
    public void EngineProjectsDoNotReferenceManagers() =>
        Assert.DoesNotContain(References(@"src\component\engine"), r => r.Reference.Contains(".Manager."));

    [Fact]
    public void ClientsReferenceManagerContractsOnly() =>
        Assert.DoesNotContain(
            References(@"src\client"),
            r => (r.Reference.Contains(".Engine.") || r.Reference.Contains(".Access.") || r.Reference.Contains(".Util."))
                 && !r.Reference.EndsWith(".Contract"));

    [Fact]
    public void TheEngineAdapterPortIsNotPartOfAnyContract()
    {
        Assembly contract = typeof(Contract.IGameSessionManager).Assembly;
        Assert.DoesNotContain(contract.GetTypes(), t => t.Name == "IGameEngine");
    }

    [Fact]
    public void TheEngineAdapterPortIsInternalToTheManager()
    {
        Type port = typeof(Service.GameSessionManager).Assembly.GetTypes().Single(t => t.Name == "IGameEngine");
        Assert.False(port.IsPublic);
    }
}
