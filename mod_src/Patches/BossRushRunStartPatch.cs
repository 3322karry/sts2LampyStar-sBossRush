using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 从角色选择进入 Boss Rush 时，统一替换为三幕默认 Act、清空 modifier、
/// 固定 Custom 模式并强制 A9。seed 前缀由角色选择补丁写入。
/// </summary>
[HarmonyPatch(typeof(NGame), nameof(NGame.StartNewSingleplayerRun))]
public static class BossRushRunStartPatch
{
    [HarmonyPrefix]
    public static void Prefix(
        ref IReadOnlyList<ActModel> acts,
        ref IReadOnlyList<ModifierModel> modifiers,
        ref string seed,
        ref GameMode gameMode,
        ref bool isCustomGame,
        ref int ascensionLevel)
    {
        if (!BossRushMode.IsBossRushSeed(seed))
        {
            return;
        }

        acts = ActModel.GetDefaultList();
        modifiers = Array.Empty<ModifierModel>();
        gameMode = GameMode.Standard;
        isCustomGame = true;
        ascensionLevel = BossRushMode.AscensionLevel;

        Log.Info($"[LampyStarBossRush] starting run: seed={seed}, ascension={ascensionLevel}, " +
                 $"acts={string.Join(",", acts.Select(a => a.Id.Entry))}");
    }
}
