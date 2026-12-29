using SPTarkov.Server.Core.Models.Eft.Game;
namespace Vox.ShopControl;
public static class CatalogGroups
{
    public static bool IsExtra(string id) => id.StartsWith("fe2ce", StringComparison.OrdinalIgnoreCase);
    public static bool Managed(string id, Config config) => !IsExtra(id) || config.EnableExpansionStorePlusPlusIntegration;
    public static void Update(ShopContent shop, Config config)
    {
        shop.Locale.TryGetValue("en",out var en);
        var menu=shop.Menu.ToDictionary(m=>m.Id.ToString());
        string Name(ShopMenuItem m) => en?.GetValueOrDefault(m.NameKey ?? "") is {Length:>0} text ? text : "Other offers";
        string Path(ShopMenuItem m, HashSet<string> seen)
        {
            var id=m.Id.ToString();
            if(!seen.Add(id))return Name(m);
            return m.ParentId is {} parent && menu.TryGetValue(parent,out var p) ? Path(p,seen)+" / "+Name(m) : Name(m);
        }
        config.Groups=shop.Menu.Select(m=>new ShopGroup
        {
            Id=m.Id.ToString(),ParentId=m.ParentId,Name=Name(m),Path=Path(m,new()),Order=m.Order,
            ExpansionStorePlusPlus=IsExtra(m.Id.ToString())
        }).ToList();
        foreach(var offer in shop.Offers)
        {
            var id=offer.Id.ToString();
            if(!config.Offers.TryGetValue(id,out var setting))continue;
            setting.Source=IsExtra(id)?"Expansion Store ++":"Base store";
            var pages=shop.Pages.Where(p=>p.Blocks.Any(b=>b.OfferId==offer.Id)).Select(p=>p.Id.ToString()).ToHashSet();
            var groups=shop.Menu.Where(m=>m.PageId is {} page && pages.Contains(page.ToString())).Select(m=>m.Id.ToString()).ToList();
            if(groups.Count>0 || setting.Groups.Count==0)setting.Groups=groups;
        }
    }
    public static IEnumerable<ShopGroup> AvailableGroups(Config config) => config.Groups
        .Where(g=>!g.ExpansionStorePlusPlus || config.EnableExpansionStorePlusPlusIntegration);
    public static bool Within(Config config,OfferSetting offer,string groupId)
    {
        if(groupId=="all")return true;
        if(groupId=="other")return offer.Groups.Count==0;
        if(groupId=="extra")return offer.Source=="Expansion Store ++";
        var groups=config.Groups.ToDictionary(g=>g.Id);
        foreach(var member in offer.Groups)
        {
            var current=member;var seen=new HashSet<string>();
            while(seen.Add(current))
            {
                if(current==groupId)return true;
                if(!groups.TryGetValue(current,out var g)||g.ParentId is null)break;
                current=g.ParentId;
            }
        }
        return false;
    }
    public static string PrimaryPath(Config config,OfferSetting offer) => config.Groups
        .Where(g=>offer.Groups.Contains(g.Id))
        .OrderBy(g=>g.Name=="Hot"?1:0).ThenByDescending(g=>g.Path.Count(c=>c=='/'))
        .Select(g=>g.Path).FirstOrDefault() ?? (offer.Source=="Expansion Store ++"?"Expansion Store ++":"Other offers");
}

