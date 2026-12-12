using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 每个 Boss 节点都从当前幕的全部 Boss 池重新抽取（含通过 RitsuLib 注册到该幕的 Mod Boss）。
/// </summary>
[HarmonyPatch(typeof(ActModel), nameof(ActModel.PullNextEncounter))]
public static class BossRushBossPoolPatch
{
    [HarmonyPostfix]
    public static void Postfix(ActModel __instance, RoomType roomType, ref EncounterModel __result)
    {
        if (roomType != RoomType.Boss)
        {
            return;
        }

        RunState? state = RunManager.Instance.DebugOnlyGetState();
        if (!BossRushMode.IsActive(state))
        {
            return;
        }

        if (BossRushLayout.IsFinalBoss(state))
        {
            __result = ModelDb.Encounter<FinalTripleBossEncounter>();
            return;
        }

        List<EncounterModel> bosses = __instance.AllBossEncounters
            .Where(e => e is not DeprecatedEncounter && e is not FinalTripleBossEncounter)
            .ToList();
        if (bosses.Count == 0)
        {
            Log.Warn($"[LampyStarBossRush] {__instance.Id.Entry} has no boss encounters");
            return;
        }

        EncounterModel chosen = state!.Rng.UpFront.NextItem(bosses) ?? bosses[0];
        __result = chosen;

        try
        {
            __instance.SetBossEncounter(chosen);
        }
        catch (Exception ex)
        {
            Log.Warn($"[LampyStarBossRush] could not update act boss icon: {ex.Message}");
        }
    }
}
