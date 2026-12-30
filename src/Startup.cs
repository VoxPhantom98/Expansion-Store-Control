using System.Collections;
using System.Reflection;
using HarmonyLib;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Game;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Commerce;
namespace Vox.ShopControl;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 10000)]
public class Startup(ShopTable shopTable, ISptLogger<Startup> logger) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var path = Path.Combine(Path.GetDirectoryName(typeof(Startup).Assembly.Location)!, "config.json");
        try
        {
            var config = Config.Load(path);
            var extraAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => a.GetName().Name == "ExpansionStorePlusPlus");
            config.ExpansionStorePlusPlusInstalled=extraAssembly is not null;
            MethodInfo? extraPurchase=null;
            if(config.EnableExpansionStorePlusPlusIntegration && extraAssembly is not null)
            {
                try
                {
                    extraPurchase=extraAssembly.GetType("ExpansionStorePlusPlus.ExtraShopService",true)!.GetMethod("PurchaseAsync")
                        ?? throw new InvalidOperationException("Expansion Store ++ purchase method was not found.");
                    SyncExtraShop(extraAssembly,config);
                }
                catch(Exception ex)
                {
                    config.EnableExpansionStorePlusPlusIntegration=false;
                    extraPurchase=null;
                    logger.Warning("[Expansion Store Control] Optional Expansion Store ++ integration was disabled because its API was not compatible. Base-store editing remains available.",ex);
                }
            }
            var disabled = ShopEditor.Apply(shopTable.Content, config);
            PurchaseGuard.Disabled = disabled;
            var harmony = new Harmony("com.expansion.store.control");
            var prefix = new HarmonyMethod(typeof(PurchaseGuard), nameof(PurchaseGuard.Prefix)) { priority = Priority.First };
            harmony.Patch(typeof(TarcoinStoreService).GetMethod(nameof(TarcoinStoreService.TryPurchaseAsync))!, prefix: prefix);
            harmony.Patch(typeof(TarcoinStoreService).GetMethod(nameof(TarcoinStoreService.TrySpend))!,
                prefix: new HarmonyMethod(typeof(FreePurchasePayment), nameof(FreePurchasePayment.Prefix)) { priority = Priority.First });
            if (config.EnableExpansionStorePlusPlusIntegration && extraAssembly is not null)
            {
                harmony.Patch(extraPurchase!, prefix: prefix);
                logger.Info("[Expansion Store Control] Expansion Store ++ prices and purchase guard synchronized.");
            }
            config.Save(path);
            logger.Info($"[Expansion Store Control] Loaded {config.Offers.Count} configurable offers; {disabled.Count} disabled (including affected bundles). New currency pack prices: {(config.NewCurrencyPackPrice is int price ? price.ToString("N0") + " TarCoins" : "original")}.");
        }
        catch (Exception ex)
        {
            logger.Error("[Expansion Store Control] Could not apply configuration. Fix the mod config before starting the server.", ex);
            throw;
        }
        return Task.CompletedTask;
    }
    public static void SyncExtraShop(Assembly assembly, Config config)
    {
        var patches = assembly.GetType("ExpansionStorePlusPlus.ShopPatches", throwOnError: true)!;
        var service = patches.GetField("_shop", BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null)
            ?? throw new InvalidOperationException("Expansion Store ++ has not initialized; its API may have changed.");
        var changes=new List<(object Target,PropertyInfo Property,int Amount)>();
        foreach (var field in new[] { "_offers", "_trunks", "_skills" })
        {
            var registry = service.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(service) as IDictionary
                ?? throw new InvalidOperationException($"Expansion Store ++ registry {field} was not found.");
            foreach (DictionaryEntry entry in registry)
                if (config.Offers.TryGetValue((string)entry.Key, out var setting) && setting.Price is int amount)
                {
                    var property = entry.Value!.GetType().GetProperty("Price")
                        ?? throw new InvalidOperationException("Expansion Store ++ Price property was not found.");
                    if(!property.CanWrite || property.PropertyType!=typeof(int))throw new InvalidOperationException("Expansion Store ++ price property is incompatible.");
                    changes.Add((entry.Value,property,amount));
                }
        }
        foreach(var change in changes)change.Property.SetValue(change.Target,change.Amount);
    }
}
public static class PurchaseGuard
{
    public static HashSet<string> Disabled { get; set; } = new();
    // Positional Harmony argument matches both the native service and Expansion Store ++.
    public static bool Prefix(string __1, ref Task<ShopPurchaseReceipt> __result)
    {
        if (!Disabled.Contains(__1)) return true;
        __result = Task.FromResult(new ShopPurchaseReceipt(ShopPurchaseOutcome.OfferNotFound, null));
        return false;
    }
}


