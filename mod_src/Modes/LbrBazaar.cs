using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;

namespace LampyStarBossRush.Modes;

/// <summary>LBR 集市的 4 份库存与购买路由。</summary>
public static class LbrBazaar
{
    private static readonly Dictionary<ulong, List<MerchantInventory>> Inventories = new();
    private static readonly Dictionary<MerchantEntry, MerchantInventory> Owners = new();

    public static IReadOnlyList<MerchantInventory> GetOrCreate(Player player)
    {
        if (Inventories.TryGetValue(player.NetId, out List<MerchantInventory>? existing))
        {
            return existing;
        }

        List<MerchantInventory> created = LbrShopInventory.CreateMerchantInventories(player);
        Inventories[player.NetId] = created;
        foreach (MerchantInventory inventory in created)
        {
            foreach (MerchantEntry entry in inventory.AllEntries)
            {
                Owners[entry] = inventory;
            }
        }
        return created;
    }

    public static bool TryGetOwner(MerchantEntry entry, out MerchantInventory? inventory)
    {
        return Owners.TryGetValue(entry, out inventory);
    }

    public static void Clear(ulong netId)
    {
        if (!Inventories.Remove(netId))
        {
            return;
        }

        foreach (MerchantEntry entry in Owners.Keys.ToArray())
        {
            if (entry.Player.NetId == netId)
            {
                Owners.Remove(entry);
            }
        }
    }
}
