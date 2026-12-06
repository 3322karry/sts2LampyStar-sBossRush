using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 本模式屏蔽佛珠手链与只在普通小怪战斗中生效的遗物（钓鱼竿 / 祈祷轮）。
/// 覆盖奖励抓取（IsAllowed）、涅奥选项（IsAllowedAtNeow）与商店（IsAllowedInShops）。
/// </summary>
[HarmonyPatch(typeof(RelicModel))]
public static class BossRushRelicFilterPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(RelicModel.IsAllowed))]
    public static void IsAllowedPostfix(RelicModel __instance, IRunState runState, ref bool __result)
    {
        if (__result && BossRushMode.IsActive(runState) && BossRushMode.IsBlockedRelic(__instance.Id.Entry))
        {
            __result = false;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(RelicModel.IsAllowedAtNeow))]
    public static void IsAllowedAtNeowPostfix(RelicModel __instance, Player player, ref bool __result)
    {
        if (__result && BossRushMode.IsActive(player.RunState) &&
            BossRushMode.IsBlockedRelic(__instance.Id.Entry))
        {
            __result = false;
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch("get_IsAllowedInShops")]
    public static void IsAllowedInShopsPostfix(RelicModel __instance, ref bool __result)
    {
        if (__result &&
            BossRushMode.IsActive(RunManager.Instance.DebugOnlyGetState()) &&
            BossRushMode.IsBlockedRelic(__instance.Id.Entry))
        {
            __result = false;
        }
    }
}
