using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>
/// 涅奥三阶段：原版涅奥选项 → 30 选 10（角色卡）→ 随机三个先古遗物选一。
/// 通过包装原版 EventOption 的回调实现，不改变原版涅奥事件本身。
/// </summary>
public static class BossRushNeowFlow
{
    private static readonly ConditionalWeakTable<Neow, object> Marked = new();

    private static readonly MethodInfo SetEventFinishedMethod =
        AccessTools.Method(typeof(EventModel), "SetEventFinished", [typeof(LocString)])
        ?? throw new MissingMethodException("EventModel.SetEventFinished(LocString) not found");

    public static bool TryMark(Neow neow)
    {
        if (Marked.TryGetValue(neow, out _))
        {
            return false;
        }
        Marked.Add(neow, new object());
        return true;
    }

    public static async Task RunAsync(Neow neow)
    {
        Player? player = neow.Owner;
        if (player == null || !BossRushMode.IsActive(player.RunState))
        {
            return;
        }

        await BossRushCardChoice.ChooseTenAsync(neow);
        await ChooseAncientRelicAsync(player);
        // 原版涅奥选项通常已经 SetEventFinished；这里不再重复结束事件。
    }

    private static async Task ChooseAncientRelicAsync(Player player)
    {
        IRunState runState = player.RunState;
        List<RelicModel> pool = ModelDb.AllRelics
            .Where(r => r.Rarity == RelicRarity.Ancient && r.IsAllowed(runState))
            .ToList();
        if (pool.Count == 0)
        {
            Log.Warn("[LampyStarBossRush] no ancient relics available");
            return;
        }

        var choices = new List<RelicModel>();
        var remaining = new List<RelicModel>(pool);
        while (choices.Count < 3 && remaining.Count > 0)
        {
            RelicModel? pick = runState.Rng.Niche.NextItem(remaining);
            if (pick == null)
            {
                break;
            }
            choices.Add(pick.ToMutable());
            remaining.Remove(pick);
        }

        RelicModel? selected = await RelicSelectCmd.FromChooseARelicScreen(player, choices);
        if (selected == null)
        {
            return;
        }

        await RelicCmd.Obtain(selected, player);
        Log.Info($"[LampyStarBossRush] Neow ancient relic chosen: {selected.Id.Entry}");
    }

    private static void Finish(Neow neow)
    {
        SetEventFinishedMethod.Invoke(
            neow,
            [new LocString(ModEntry.LocTableId, "boss_rush.neow.done")]);
    }
}
