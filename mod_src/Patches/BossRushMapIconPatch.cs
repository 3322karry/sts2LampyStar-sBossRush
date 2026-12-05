using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 原版普通地图节点没有 Boss 图标（会抛 ArgumentOutOfRangeException）。
/// Boss Rush 的普通行 Boss 节点使用本模组 pck 内的 skull 图标。
/// 必须用 Prefix 提前返回，因为原方法会先抛异常，Postfix 来不及执行。
/// </summary>
[HarmonyPatch(typeof(NNormalMapPoint))]
public static class BossRushMapIconPatch
{
    private const string IconKey = "map_boss";
    private const string IconResource = "res://LampyStarBossRush/images/map/map_boss.tres";
    private const string OutlineResource = "res://LampyStarBossRush/images/map/map_boss_outline.tres";

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NNormalMapPoint.IconName))]
    public static bool IconNamePrefix(MapPointType pointType, ref string __result)
    {
        if (pointType != MapPointType.Boss)
        {
            return true;
        }

        __result = IconKey;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NNormalMapPoint.IconPath))]
    public static bool IconPathPrefix(string filename, ref string __result)
    {
        if (filename != IconKey)
        {
            return true;
        }

        __result = IconResource;
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NNormalMapPoint.OutlinePath))]
    public static bool OutlinePathPrefix(string filename, ref string __result)
    {
        if (filename != IconKey)
        {
            return true;
        }

        __result = OutlineResource;
        return false;
    }
}
