using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// Act3 非最终 Boss 节点 25% 概率双 Boss：第一个 Boss 生成后，额外生成第二个 Boss。
/// 两个 Boss 的血量都由 BossRushBossHpPatch 再乘 0.5。
/// </summary>
[HarmonyPatch(typeof(CombatState), nameof(CombatState.CreateCreature))]
public static class BossRushDoubleBossPatch
{
    private static readonly ConditionalWeakTable<CombatState, object> Spawned = new();

    [HarmonyPostfix]
    public static void Postfix(CombatState __instance, Creature __result)
    {
        if (!BossRushMode.IsActive(__instance.RunState))
        {
            return;
        }
        if (__instance.Encounter?.RoomType != RoomType.Boss || __result.Monster == null)
        {
            return;
        }
        if (__instance.Encounter is FinalTripleBossEncounter || !BossRushLayout.IsDoubleBoss(__instance.RunState))
        {
            return;
        }
        if (Spawned.TryGetValue(__instance, out _))
        {
            return;
        }

        Spawned.Add(__instance, new object());
        IRunState runState = __instance.RunState;
        var candidates = runState.Act.AllBossEncounters
            .Where(e => e.Id != __instance.Encounter.Id && e is not FinalTripleBossEncounter)
            .ToList();
        if (candidates.Count == 0)
        {
            return;
        }

        EncounterModel second = runState.Rng.UpFront.NextItem(candidates) ?? candidates[0];
        MonsterModel? monster = second.AllPossibleMonsters.FirstOrDefault();
        if (monster == null)
        {
            return;
        }

        Log.Info($"[LampyStarBossRush] double boss: adding {second.Id.Entry}");
        __instance.CreateCreature(monster.ToMutable(), CombatSide.Enemy, null);
    }
}
