using System.Threading.Tasks;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game;

namespace LampyStarBossRush.Patches;

/// <summary>
/// LBR 集市有 4 份库存，但原版 MerchantSynchronizer 每个玩家只保存一份。
/// 单人局直接把购买路由到该条目所属的库存；多人不在本模组首版范围。
/// </summary>
[HarmonyPatch(typeof(MerchantSynchronizer), nameof(MerchantSynchronizer.PurchaseLocalEntry))]
public static class LbrBazaarPurchasePatch
{
    [HarmonyPrefix]
    public static bool Prefix(MerchantEntry entry, ref Task<bool> __result)
    {
        if (!LbrBazaar.TryGetOwner(entry, out MerchantInventory? inventory) || inventory == null)
        {
            return true;
        }

        __result = PurchaseAsync(entry, inventory);
        return false;
    }

    private static async Task<bool> PurchaseAsync(MerchantEntry entry, MerchantInventory inventory)
    {
        bool result = await entry.OnTryPurchaseUnsynchronized(inventory);
        Log.Info($"[LampyStarBossRush] LBR bazaar purchase {entry.GetType().Name}: {result}");
        return result;
    }
}
