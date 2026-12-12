using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>
/// LBR 商店库存：15 张角色卡、6 张无色卡、9 个遗物、11 瓶药水、无限删牌。
/// 原版商店是 5/2/3/3；这里每个类别额外加 10/4/6/8。
/// </summary>
public static class LbrShopInventory
{
    private static readonly CardType[] CardTypes =
    [
        CardType.Attack, CardType.Attack, CardType.Skill, CardType.Skill, CardType.Power
    ];

    public static MerchantInventory Create(Player player)
    {
        IRunState runState = player.RunState;
        var characterPool = player.Character.CardPool
            .GetUnlockedCards(player.UnlockState, runState.CardMultiplayerConstraint)
            .ToList();

        var characterCards = new List<MerchantCardEntry>();
        for (int i = 0; i < 15; i++)
        {
            characterCards.Add(new MerchantCardEntry(player, characterPool, CardTypes[i % CardTypes.Length]));
        }

        var colorlessPool = ModelDb.CardPool<ColorlessCardPool>()
            .GetUnlockedCards(player.UnlockState, runState.CardMultiplayerConstraint)
            .ToList();
        var colorlessCards = new List<MerchantCardEntry>();
        for (int i = 0; i < 6; i++)
        {
            CardRarity rarity = i < 3 ? CardRarity.Uncommon : CardRarity.Rare;
            colorlessCards.Add(new MerchantCardEntry(player, colorlessPool, rarity));
        }

        var relics = new List<MerchantRelicEntry>();
        for (int i = 0; i < 8; i++)
        {
            relics.Add(new MerchantRelicEntry(RelicFactory.RollRarity(player.PlayerRng.Shops), player));
        }
        relics.Add(new MerchantRelicEntry(RelicRarity.Shop, player));

        var potions = PotionFactory.CreateRandomPotionsOutOfCombat(player, 11, player.PlayerRng.Shops)
            .Select(p => new MerchantPotionEntry(p.ToMutable(), player))
            .ToList();

        var inventory = new MerchantInventory(
            player,
            characterCards,
            colorlessCards,
            relics,
            potions,
            new MerchantCardRemovalEntry(player),
            new List<BlitzMerchantEntry>());
        inventory.Setup();
        return inventory;
    }
}
