namespace Vox.ShopControl;

// SPT's payment helper rejects amount <= 0. A zero-priced offer should require
// no debit while the normal purchase path still validates and delivers it.
public static class FreePurchasePayment
{
    public static bool Prefix(int __1, ref bool __result)
    {
        if (__1 != 0) return true;
        __result = true;
        return false;
    }
}

