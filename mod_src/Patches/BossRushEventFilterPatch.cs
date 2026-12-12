using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 从本模式的幕事件池中移除负面事件（伤害/诅咒/最大生命损失/强制战斗/明显亏损）。
/// 在 ActModel.GenerateRooms 之后直接裁剪 RoomSet.events，后续 EnsureNextEventIsValid / PullNextEvent 自然跳过。
/// </summary>
[HarmonyPatch(typeof(ActModel), "GenerateRooms", new[] { typeof(RunState) })]
public static class BossRushEventFilterPatch
{
    [HarmonyPostfix]
    public static void Postfix(ActModel __instance, RunState runState)
    {
        if (!BossRushMode.IsActive(runState))
        {
            return;
        }

        RoomSet rooms = __instance.GetRoomsDebug();
        int before = rooms.events.Count;
        rooms.events.RemoveAll(e => e is LbrRestSite || BossRushMode.IsBlockedEvent(e.Id.Entry));
        int after = rooms.events.Count;

        if (after == 0)
        {
            Log.Error($"[LampyStarBossRush] act {__instance.Index + 1} has no non-negative events left");
        }
        else
        {
            Log.Info($"[LampyStarBossRush] act {__instance.Index + 1} events {before} -> {after} " +
                     $"(blocked {before - after})");
        }
    }
}
