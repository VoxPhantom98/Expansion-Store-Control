using SPTarkov.Server.Core.Models.Eft.Game;
namespace Vox.ShopControl;
public static class ShopEditor
{
    private static readonly HashSet<string> CurrencyTemplates = new()
    {
        "5449016a4bdc2d6f028b456f", "5696686a4bdc2da3298b456a", "569668774bdc2da2298b4568"
    };
    public static HashSet<string> Apply(ShopContent shop, Config config)
    {
        config.Validate();
        var prices = shop.Prices.GroupBy(p => p.Id.ToString()).ToDictionary(g => g.Key, g => g.First());
        shop.Locale.TryGetValue("en", out var english);
        foreach (var offer in shop.Offers)
        {
            var id = offer.Id.ToString();
            prices.TryGetValue(id, out var price);
            if (!config.Offers.ContainsKey(id))
            {
                var currency = offer.Items.Any(item => item.GameReward is not null &&
                    CurrencyTemplates.Contains(item.GameReward.ItemTemplate.ToString() ?? ""));
                config.Offers[id] = new OfferSetting
                {
                    Name = english?.GetValueOrDefault(offer.NameKey ?? "") is { Length: > 0 } name ? name : offer.NameKey ?? id,
                    PurchaseMethod = offer.PurchaseMethod ?? "",
                    OriginalPrice = price?.AmountWithDiscount,
                    Price = currency ? config.NewCurrencyPackPrice : null
                };
            }
        }
        CatalogGroups.Update(shop, config);
        foreach (var price in shop.Prices)
        {
            if (CatalogGroups.Managed(price.Id.ToString(),config) && config.Offers.TryGetValue(price.Id.ToString(), out var setting) && setting.Price is int amount)
            {
                price.Amount = amount;
                price.AmountWithDiscount = amount;
            }
        }
        var disabled = config.Offers.Where(p => CatalogGroups.Managed(p.Key,config) && !p.Value.Enabled).Select(p => p.Key).ToHashSet();
        // A bundle containing a disabled offer must not provide an alternate purchase route.
        bool changed;
        do
        {
            changed = false;
            foreach (var offer in shop.Offers)
                if (CatalogGroups.Managed(offer.Id.ToString(),config) && offer.Items.Any(i => i.OfferId is { } child && disabled.Contains(child.ToString())))
                    changed |= disabled.Add(offer.Id.ToString());
        } while (changed);
        foreach (var page in shop.Pages)
            page.Blocks.RemoveAll(b => disabled.Contains(b.OfferId.ToString()));
        // Keep offer definitions for ownership and bundle-history checks; purchases are blocked by the server guard.
        return disabled;
    }
}

