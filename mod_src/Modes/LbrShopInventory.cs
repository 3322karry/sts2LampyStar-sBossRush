using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>
/// LBR 集市：4 个商人，每个只承担原版容量的子集。
/// 卡牌 6/5/5/5，无色 2/2/2/0，遗物 3/3/3/0，药水 3/3/3/2，删牌放在第 4 个商人。
/// </summary>
public static class LbrShopInventory
{
    private static readonly CardType[] CardTypes =
    [
        CardType.Attack, CardType.Attack, CardType.Skill, CardType.Skill, CardType.Power
    ];

    private static readonly int[] CardCounts = [6, 5, 5, 5];
    private static readonly int[] ColorlessCounts = [2, 2, 2, 0];
    private static readonly int[] RelicCounts = [3, 3, 3, 0];
    private static readonly int[] PotionCounts = [3, 3, 3, 2];

    public static List<MerchantInventory> CreateMerchantInventories(Player player)
    {
        IRunState runState = player.RunState;
        var characterPool = player.Character.CardPool
            .GetUnlockedCards(player.UnlockState, runState.CardMultiplayerConstraint)
            .ToList();
        var colorlessPool = ModelDb.CardPool<ColorlessCardPool>()
            .GetUnlockedCards(player.UnlockState, runState.CardMultiplayerConstraint)
            .ToList();

        List<MerchantCardEntry> allCharacterCards = Enumerable.Range(0, CardCounts.Sum())
            .Select(i => new MerchantCardEntry(player, characterPool, CardTypes[i % CardTypes.Length]))
            .ToList();
        List<MerchantCardEntry> allColorlessCards = Enumerable.Range(0, ColorlessCounts.Sum())
            .Select(i => new MerchantCardEntry(
                player,
                colorlessPool,
                i % 3 == 2 ? CardRarity.Rare : CardRarity.Uncommon))
            .ToList();
        List<MerchantRelicEntry> allRelics = Enumerable.Range(0, RelicCounts.Sum())
            .Select(_ => new MerchantRelicEntry(RelicFactory.RollRarity(player.PlayerRng.Shops), player))
            .ToList();
        List<MerchantPotionEntry> allPotions = PotionFactory
            .CreateRandomPotionsOutOfCombat(player, PotionCounts.Sum(), player.PlayerRng.Shops)
            .Select(p => new MerchantPotionEntry(p.ToMutable(), player))
            .ToList();

        var inventories = new List<MerchantInventory>();
        int cardIndex = 0, colorlessIndex = 0, relicIndex = 0, potionIndex = 0;
        for (int i = 0; i < 4; i++)
        {
            List<MerchantCardEntry> cards = allCharacterCards
                .Skip(cardIndex).Take(CardCounts[i]).ToList();
            cardIndex += CardCounts[i];
            List<MerchantCardEntry> colorless = allColorlessCards
                .Skip(colorlessIndex).Take(ColorlessCounts[i]).ToList();
            colorlessIndex += ColorlessCounts[i];
            List<MerchantRelicEntry> relics = allRelics
                .Skip(relicIndex).Take(RelicCounts[i]).ToList();
            relicIndex += RelicCounts[i];
            List<MerchantPotionEntry> potions = allPotions
                .Skip(potionIndex).Take(PotionCounts[i]).ToList();
            potionIndex += PotionCounts[i];

            var inventory = new MerchantInventory(
                player,
                cards,
                colorless,
                relics,
                potions,
                i == 3 ? new MerchantCardRemovalEntry(player) : null,
                new List<BlitzMerchantEntry>());
            inventory.Setup();
            inventories.Add(inventory);
        }

        return inventories;
    }
}
