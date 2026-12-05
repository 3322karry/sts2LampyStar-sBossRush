using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>Boss Rush 开局额外 +300 金币（在角色初始金币之后应用）。</summary>
[HarmonyPatch(typeof(RunState), nameof(RunState.CreateForNewRun))]
public static class BossRushStartingGoldPatch
{
    [HarmonyPostfix]
    public static void Postfix(RunState __result)
    {
        if (!BossRushMode.IsActive(__result))
        {
            return;
        }

        foreach (Player player in __result.Players)
        {
            player.Gold += BossRushMode.StartingGoldBonus;
        }
    }
}
