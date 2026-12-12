using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 把涅奥原版每个选项的回调包成：原选项结算 → 30 选 10 → 随机三先古遗物选一。
/// 这样保留涅奥原有的遗物/祝福选择，不需要重写整个事件。
/// </summary>
[HarmonyPatch(typeof(Neow), "GenerateInitialOptions")]
public static class BossRushNeowPatch
{
    [HarmonyPostfix]
    public static void Postfix(Neow __instance, ref IReadOnlyList<EventOption> __result)
    {
        IRunState? runState = __instance.Owner?.RunState;
        if (!BossRushMode.IsActive(runState) || !BossRushNeowFlow.TryMark(__instance))
        {
            return;
        }

        var wrapped = new List<EventOption>(__result.Count);
        foreach (EventOption option in __result)
        {
            if (option.IsLocked)
            {
                wrapped.Add(option);
                continue;
            }

            var copy = new EventOption(
                __instance,
                async () =>
                {
                    await option.Chosen();
                    await BossRushNeowFlow.RunAsync(__instance);
                },
                option.Title,
                option.Description,
                option.TextKey,
                option.HoverTips);

            if (option.Relic != null)
            {
                try
                {
                    copy.WithRelic(option.Relic);
                }
                catch (Exception ex)
                {
                    Log.Warn($"[LampyStarBossRush] could not copy Neow relic option: {ex.Message}");
                }
            }

            wrapped.Add(copy);
        }

        __result = wrapped;
    }
}
