using System.Reflection;
using System.Text.Json;
using vc.Gamer.Access.Catalog.Contract;
using vc.Ifx.Component;
using vc.Ifx.Errors;

namespace vc.Gamer.Access.Catalog.Service;

public sealed class CatalogAccess : ICatalogAccess
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
    };

    private readonly Lazy<string> document;

    public CatalogAccess()
        : this(ReadEmbeddedDocument)
    {
    }

    public CatalogAccess(string document)
        : this(() => document)
    {
    }

    private CatalogAccess(Func<string> documentSource)
    {
        document = new Lazy<string>(documentSource);
    }

    public Task<ComponentResponse<IReadOnlyList<CatalogGame>>> ListGamesAsync(CancellationToken cancellationToken)
    {
        try
        {
            CatalogDocument? parsed = JsonSerializer.Deserialize<CatalogDocument>(document.Value, Options);
            if (parsed?.Games is not { } games || games.Select(game => game.Key).Distinct().Count() != games.Count)
            {
                return Task.FromResult(Malformed("The catalog must list each game once."));
            }

            return Task.FromResult(new ComponentResponse<IReadOnlyList<CatalogGame>>(true, games));
        }
        catch (JsonException exception)
        {
            return Task.FromResult(Malformed(exception.Message));
        }
    }

    private static ComponentResponse<IReadOnlyList<CatalogGame>> Malformed(string description) =>
        new(false, null, null, new FaultCollection([new Fault(CatalogReasonCodes.Malformed, description)]));

    private static string ReadEmbeddedDocument()
    {
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("catalog.json")
            ?? throw new InvalidOperationException("The catalog document is not embedded.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private sealed record CatalogDocument(List<CatalogGame>? Games);
}
