using System.Linq;
using Godot;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// LBR 集市每个商人只承担原版容量；第 1 个商人有 6 张角色卡，需要补一个卡槽。
/// 不做整体重排/缩放，避免破坏 NCard 的卡面视觉。
/// </summary>
[HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
public static class LbrShopUiPatch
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
        Log.Info($"[LampyStarBossRush] LBR merchant slots: " +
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
