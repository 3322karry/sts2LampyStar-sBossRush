using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>LBR 回复点坐标固定返回 LBR 事件，而不是从普通事件池随机。</summary>
[HarmonyPatch(typeof(ActModel), nameof(ActModel.PullNextEvent))]
public static class LbrRestEventPatch
{
    [HarmonyPrefix]
    public static bool Prefix(ActModel __instance, RunState runState, ref EventModel __result)
    {
        if (!BossRushMode.IsActive(runState) || !BossRushLayout.IsLbrRest(runState))
        {
            return true;
        }

        __result = ModelDb.Event<LbrRestSite>();
        runState.AddVisitedEvent(__result);
        Log.Info($"[LampyStarBossRush] forced LBR rest event at {runState.CurrentMapPoint?.coord}");
        return false;
    }
}
