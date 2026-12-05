using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>Boss Rush 跑局使用固定单路径地图，替换原版随机地图。</summary>
[HarmonyPatch(typeof(ActModel), nameof(ActModel.CreateMap))]
public static class BossRushMapPatch
{
    [HarmonyPostfix]
    public static void Postfix(ActModel __instance, RunState runState, ref ActMap __result)
    {
        if (!BossRushMode.IsActive(runState))
        {
            return;
        }

        __result = BossRushActMap.Create(__instance.Index);
        Log.Info($"[LampyStarBossRush] map act={__instance.Index} rows={__result.GetRowCount()} " +
                 $"points={string.Join(",", __result.GetAllMapPoints().Select(p => p.PointType))}");
    }
}
