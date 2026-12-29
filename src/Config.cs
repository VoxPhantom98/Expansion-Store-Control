using System.Text.Json;
namespace Vox.ShopControl;
public sealed class Config
{
    public bool EnableExpansionStorePlusPlusIntegration { get; set; }
    public bool ExpansionStorePlusPlusInstalled { get; set; }
    public List<ShopGroup> Groups { get; set; } = new();
    public int? NewCurrencyPackPrice { get; set; }
    public Dictionary<string, OfferSetting> Offers { get; set; } = new();
    public static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true, PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true, ReadCommentHandling = JsonCommentHandling.Skip
    };
    public static Config Load(string path)
    {
        var config = File.Exists(path)
            ? JsonSerializer.Deserialize<Config>(File.ReadAllText(path), Json)
                ?? throw new InvalidDataException("Config cannot be null.")
            : new Config();
        config.Validate();
        return config;
    }
    public void Validate()
    {
        if (NewCurrencyPackPrice < 0 || Offers is null)
            throw new InvalidDataException("NewCurrencyPackPrice must be nonnegative and Offers must be an object.");
        foreach (var (id, item) in Offers)
        {
            if (item is null || item.Price < 0)
                throw new InvalidDataException($"Invalid offer {id}: Price must be null or a nonnegative integer.");
        }
    }
    public void Save(string path)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(this, Json));
        File.Move(temp, path, overwrite: true);
    }
}
public sealed class OfferSetting
{
    public string Source { get; set; } = "Base store";
    public List<string> Groups { get; set; } = new();
    public string Name { get; set; } = "";
    public string PurchaseMethod { get; set; } = "";
    public int? OriginalPrice { get; set; }
    public bool Enabled { get; set; } = true;
    public int? Price { get; set; }
}
public sealed class ShopGroup
{
    public string Id { get; set; } = "";
    public string? ParentId { get; set; }
    public string Name { get; set; } = "";
    public string Path { get; set; } = "";
    public int Order { get; set; }
    public bool ExpansionStorePlusPlus { get; set; }
}

