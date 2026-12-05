using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 在涅奥的初始选项中追加「从 30 张牌中选择任意张加入牌库」。
/// 不注册 Modifier，因此不会触发原版“有 modifier 时替换整组涅奥选项”的分支。
/// </summary>
[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
public static class BossRushNeowPatch
{
    private const string OptionKey = "BOSS_RUSH_CARDS";

    [HarmonyPostfix]
    public static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        IRunState? runState = __instance.Owner?.RunState;
        if (!BossRushMode.IsActive(runState))
        {
            return;
        }
        if (__result.Any(o => o.TextKey == OptionKey))
        {
            return;
        }

        var title = new LocString(ModEntry.LocTableId, "boss_rush.neow.cards.title");
        var description = new LocString(ModEntry.LocTableId, "boss_rush.neow.cards.description");
        var option = new EventOption(
            __instance,
            () => BossRushCardChoice.ChooseAsync(__instance),
            title,
            description,
            OptionKey,
            Array.Empty<IHoverTip>());

        var options = __result.ToList();
        options.Add(option);
        __result = options;
    }
}
