using System;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Rooms;

namespace LampyStarBossRush.Patches;

/// <summary>
/// Boss 战内创建的所有敌方生物（含多阶段/召唤物）生命值 ×0.7。
/// 在 CreateCreature 的 HP 随机与多人缩放之后执行，避免被后续逻辑覆盖。
/// </summary>
[HarmonyPatch(typeof(CombatState), nameof(CombatState.CreateCreature))]
public static class BossRushBossHpPatch
{
    [HarmonyPostfix]
    public static void Postfix(CombatState __instance, Creature __result)
    {
        bool active = BossRushMode.IsActive(__instance.RunState);
        if (!active)
        {
            return;
        }
        if (__instance.Encounter?.RoomType != RoomType.Boss || __result.Monster == null)
        {
            return;
        }

        int original = __result.MaxHp;
        int actIndex = __instance.RunState.CurrentActIndex;
        decimal multiplier = BossRushMode.BossHpMultiplierForAct(actIndex);
        if (__instance.Encounter is FinalTripleBossEncounter)
        {
            multiplier = 0.45m;
        }
        else if (BossRushLayout.IsDoubleBoss(__instance.RunState))
        {
            multiplier *= 0.5m;
        }
        int hp = Math.Max(1, (int)Math.Round(
            original * multiplier,
            MidpointRounding.AwayFromZero));
        __result.SetMaxHpInternal(hp);
        __result.SetCurrentHpInternal(hp);
        Log.Info($"[LampyStarBossRush] scaled boss HP act={actIndex + 1} {original} x {multiplier} -> {hp}");
    }
}
