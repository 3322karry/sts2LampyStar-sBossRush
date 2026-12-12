using Godot;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 原版商店场景每种槽位是固定数量（5 卡 / 2 无色 / 3 遗物 / 3 药水）。
/// LBR 商店库存更大，初始化前先复制槽位节点，避免 GetChild 越界。
/// </summary>
[HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
public static class LbrShopUiCapacityPatch
{
    [HarmonyPrefix]
    public static void Prefix(NMerchantInventory __instance, MerchantInventory inventory)
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        if (!BossRushMode.IsActive(state) || !BossRushLayout.IsLbrShop(state))
        {
            return;
        }

        Expand(__instance, "%CharacterCards", inventory.CharacterCardEntries.Count);
        Expand(__instance, "%ColorlessCards", inventory.ColorlessCardEntries.Count);
        Expand(__instance, "%Relics", inventory.RelicEntries.Count);
        Expand(__instance, "%Potions", inventory.PotionEntries.Count);
        Log.Info($"[LampyStarBossRush] expanded LBR shop slots: " +
                 $"{inventory.CharacterCardEntries.Count}/{inventory.ColorlessCardEntries.Count}/" +
                 $"{inventory.RelicEntries.Count}/{inventory.PotionEntries.Count}");
    }

    private static void Expand(Node root, string path, int required)
    {
        Control? container = root.GetNodeOrNull<Control>(path);
        if (container == null || container.GetChildCount() == 0)
        {
            return;
        }

        while (container.GetChildCount() < required)
        {
            Node clone = container.GetChild(0).Duplicate();
            container.AddChild(clone);
        }
    }
}
