using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using LampyStarBossRush.Modes;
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
/// 涅奥额外选项：生成 30 张牌，允许玩家选择任意张加入牌库，然后结束涅奥事件。
/// </summary>
public static class BossRushCardChoice
{
    private static readonly MethodInfo SetEventFinishedMethod =
        AccessTools.Method(typeof(EventModel), "SetEventFinished", [typeof(LocString)])
        ?? throw new MissingMethodException("EventModel.SetEventFinished(LocString) not found");

    public static async Task ChooseAsync(Neow neow)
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
        List<CardCreationResult> cards = CardFactory.CreateForReward(player, BossRushMode.NeowCardCount, options).ToList();
        Log.Info($"[LampyStarBossRush] Neow cards generated={cards.Count} " +
                 $"pools={string.Join(",", cards.Select(c => c.Card.Pool.Id.Entry).Distinct())}");
        if (cards.Count == 0)
        {
            Log.Error("[LampyStarBossRush] Neow card choice: generated 0 cards");
            FinishEvent(neow);
            return;
        }

        var prefs = new CardSelectorPrefs(
            new LocString(ModEntry.LocTableId, "boss_rush.neow.cards.prompt"),
            0,
            cards.Count)
        {
            Cancelable = true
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
        FinishEvent(neow);
    }

    private static void FinishEvent(Neow neow)
    {
        SetEventFinishedMethod.Invoke(
            neow,
            [new LocString(ModEntry.LocTableId, "boss_rush.neow.cards.done")]);
    }
}
