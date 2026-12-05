using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>Boss Rush 的 ? 房间不会随机遇怪（普通/精英战斗都不允许）。</summary>
[HarmonyPatch(typeof(RunManager), "RollRoomTypeFor")]
public static class BossRushUnknownRoomPatch
{
    [HarmonyPostfix]
    public static void Postfix(MapPointType pointType, IEnumerable<RoomType> blacklist, ref RoomType __result)
    {
        if (pointType != MapPointType.Unknown)
        {
            return;
        }
        if (__result != RoomType.Monster && __result != RoomType.Elite)
        {
            return;
        }
        if (!BossRushMode.IsActive(RunManager.Instance.DebugOnlyGetState()))
        {
            return;
        }

        HashSet<RoomType> blocked = blacklist as HashSet<RoomType> ?? blacklist.ToHashSet();
        __result = !blocked.Contains(RoomType.Event)
            ? RoomType.Event
            : !blocked.Contains(RoomType.Shop)
                ? RoomType.Shop
                : RoomType.Treasure;
    }
}
