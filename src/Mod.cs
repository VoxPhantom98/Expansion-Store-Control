using SPTarkov.Server.Core.Models.Spt.Mod;
namespace Vox.ShopControl;
public record ModMetadata : IModMetadata, SPTarkov.Server.Web.IModBlazorMetadata
{
    public string ModGuid { get; init; } = "com.expansion.store.control";
    public string Name { get; init; } = "Expansion Store Control";
    public string Author { get; init; } = "Vox";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("0.4.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
    public bool HasPrepatcher { get; init; }
    public string? WWWRootUrl { get; init; }
    public string? HomePage { get; init; } = "/expansion-store-control";
    public string? HomePageDescription { get; init; } = "Edit expansion-store prices and availability";
}

