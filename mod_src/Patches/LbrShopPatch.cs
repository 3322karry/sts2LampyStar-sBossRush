using System;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>LBR 商店：替换库存、价格 ×0.65、删牌固定 120 且无限次。</summary>
[HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.CreateForNormalMerchant))]
public static class LbrShopInventoryPatch
{
    [HarmonyPrefix]
    public static bool Prefix(Player player, ref MerchantInventory __result)
    {
        if (!BossRushMode.IsActive(player.RunState) || !BossRushLayout.IsLbrShop(player.RunState))
        {
            return true;
        }

        __result = LbrBazaar.GetOrCreate(player)[0];
        Log.Info("[LampyStarBossRush] created LBR bazaar inventories (4 merchants)");
        return false;
    }
}

[HarmonyPatch(typeof(MerchantEntry), nameof(MerchantEntry.Cost), MethodType.Getter)]
public static class LbrShopPricePatch
{
    [HarmonyPostfix]
    public static void Postfix(MerchantEntry __instance, ref int __result)
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        if (!BossRushMode.IsActive(state) || !BossRushLayout.IsLbrShop(state))
        {
            return;
        }

        __result = __instance is MerchantCardRemovalEntry
            ? 120
            : (int)Math.Round(__result * 0.65m, MidpointRounding.AwayFromZero);
    }
}

[HarmonyPatch(typeof(MerchantCardRemovalEntry))]
public static class LbrShopRemovalPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(MerchantCardRemovalEntry.Used), MethodType.Getter)]
    public static void UsedPostfix(ref bool __result)
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        if (BossRushMode.IsActive(state) && BossRushLayout.IsLbrShop(state))
        {
            __result = false;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(MerchantCardRemovalEntry.IsStocked), MethodType.Getter)]
    public static void StockedPostfix(ref bool __result)
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        if (BossRushMode.IsActive(state) && BossRushLayout.IsLbrShop(state))
        {
            __result = true;
        }
    }
}
