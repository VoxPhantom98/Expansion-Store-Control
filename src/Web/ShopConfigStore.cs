using SPTarkov.DI.Annotations;
namespace Vox.ShopControl.Web;

public sealed record ConfigSnapshot(Config Config, string Revision);

[Injectable]
public sealed class ShopConfigStore
{
    private readonly object gate = new();
    private readonly string path;
    public ShopConfigStore() : this(Path.Combine(Path.GetDirectoryName(typeof(ShopConfigStore).Assembly.Location)!, "config.json")) { }
    private ShopConfigStore(string path) => this.path = path;
    public static ShopConfigStore OpenAt(string path) => new(path);
    public ConfigSnapshot Read()
    {
        lock (gate)
        {
            var raw = File.ReadAllText(path);
            var config = System.Text.Json.JsonSerializer.Deserialize<Config>(raw, Config.Json)
                ?? throw new InvalidDataException("Config cannot be null.");
            config.Validate();
            return new(config, raw);
        }
    }
    public ConfigSnapshot Save(Config config, string expectedRevision)
    {
        lock (gate)
        {
            config.Validate();
            if (File.ReadAllText(path) != expectedRevision)
                throw new InvalidOperationException("The config changed since this page loaded. Reload the saved settings before editing again.");
            // Keep the exact previous file for recovery, independently of the runtime shop data.
            File.Copy(path, path + ".bak", overwrite: true);
            config.Save(path);
            return Read();
        }
    }
}

