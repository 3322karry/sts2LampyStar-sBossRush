using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// Boss 奖励额外追加：一组随机稀有度（普通/罕见/稀有）卡牌奖励 + 一个非先古随机遗物。
/// 挂在非异步的 RewardsSet.WithRewardsFromRoom 上，避免 async 方法签名问题。
/// </summary>
[HarmonyPatch(typeof(RewardsSet), nameof(RewardsSet.WithRewardsFromRoom))]
public static class BossRushBossRewardPatch
{
    [HarmonyPostfix]
    public static void Postfix(AbstractRoom room, RewardsSet __result)
    {
        Player player = __result.Player;
        if (!BossRushMode.IsActive(player.RunState) ||
            room is not CombatRoom combatRoom ||
            combatRoom.Encounter?.RoomType != RoomType.Boss)
        {
            return;
        }

        CardRarity[] rarities = [CardRarity.Common, CardRarity.Uncommon, CardRarity.Rare];
        CardRarity rarity = rarities[player.RunState.Rng.Niche.NextInt(rarities.Length)];
        var options = new CardCreationOptions(
            [player.Character.CardPool],
            CardCreationSource.Other,
            CardRarityOddsType.Uniform,
            c => c.Rarity == rarity);
        __result.Rewards.Add(new CardReward(options, 3, player));

        List<RelicModel> relics = ModelDb.AllRelics
            .Where(r => r.Rarity != RelicRarity.Ancient &&
                        r.Rarity != RelicRarity.Starter &&
                        r.IsAllowed(player.RunState))
            .ToList();
        if (relics.Count > 0)
        {
            RelicModel relic = player.RunState.Rng.Niche.NextItem(relics)!;
            __result.Rewards.Add(new RelicReward(relic.ToMutable(), player));
        }

        Log.Info($"[LampyStarBossRush] extra boss reward: {rarity} card group + relic");
    }
}
