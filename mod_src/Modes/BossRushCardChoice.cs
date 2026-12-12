using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>
/// 涅奥第二阶段：从 30 张角色卡中选 10 张加入牌库（不含无色卡）。
/// </summary>
public static class BossRushCardChoice
{
    public static async Task ChooseTenAsync(Neow neow)
    {
        var player = neow.Owner;
        if (player == null)
        {
            Log.Error("[LampyStarBossRush] Neow card choice: owner is null");
            return;
        }

        var options = CardCreationOptions.ForNonCombatWithUniformOdds(
        [
            player.Character.CardPool
        ]);
        List<CardCreationResult> cards = CardFactory.CreateForReward(player, 30, options).ToList();
        Log.Info($"[LampyStarBossRush] Neow cards generated={cards.Count} " +
                 $"pools={string.Join(",", cards.Select(c => c.Card.Pool.Id.Entry).Distinct())}");
        if (cards.Count == 0)
        {
            return;
        }

        int min = Math.Min(10, cards.Count);
        var prefs = new CardSelectorPrefs(
            new LocString(ModEntry.LocTableId, "boss_rush.neow.cards.prompt"),
            min,
            min)
        {
            Cancelable = false
        };

        IEnumerable<CardModel> selected = await CardSelectCmd.FromSimpleGridForRewards(
            new BlockingPlayerChoiceContext(),
            cards,
            player,
            prefs);

        int added = 0;
        foreach (CardModel card in selected)
        {
            await CardPileCmd.Add(card, PileType.Deck);
            added++;
        }

        Log.Info($"[LampyStarBossRush] Neow card choice: added {added} card(s) from {cards.Count}");
    }
}
