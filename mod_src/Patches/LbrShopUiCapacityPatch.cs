using System.Collections.Generic;
using System.Linq;
using Godot;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// LBR 商店 UI：
/// 1. 原版场景每种槽位固定 5/2/3/3，初始化前复制到 21/6/9/11；
/// 2. 初始化后把所有槽位重排成同心双环（单环在 1392×787 下放不下 41 个可读槽位）。
/// </summary>
[HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
public static class LbrShopUiPatch
{
    [HarmonyPrefix]
    public static void Prefix(NMerchantInventory __instance, MerchantInventory inventory)
    {
        if (!IsLbrShop())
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

    [HarmonyPostfix]
    public static void Postfix(NMerchantInventory __instance)
    {
        if (!IsLbrShop())
        {
            return;
        }

        Control? root = __instance.GetNodeOrNull<Control>("%SlotsContainer");
        if (root == null)
        {
            return;
        }

        List<NMerchantCard> cards = root.GetChildrenRecursive<NMerchantCard>().ToList();
        List<NMerchantRelic> relics = root.GetChildrenRecursive<NMerchantRelic>().ToList();
        List<NMerchantPotion> potions = root.GetChildrenRecursive<NMerchantPotion>().ToList();
        List<NMerchantCardRemoval> removals = root.GetChildrenRecursive<NMerchantCardRemoval>().ToList();
        if (removals.Count == 0)
        {
            NMerchantCardRemoval? removal = __instance.GetNodeOrNull<NMerchantCardRemoval>("%MerchantCardRemoval");
            if (removal != null)
            {
                removals.Add(removal);
            }
        }

        Vector2 size = root.Size;
        if (size.X < 100f || size.Y < 100f)
        {
            size = new Vector2(1392f, 787f);
        }
        Vector2 center = size * 0.5f;

        LayoutRing(cards.Cast<NMerchantSlot>().ToList(), root, center, size.X * 0.44f, size.Y * 0.34f, 0.52f);
        LayoutRing(
            relics.Cast<NMerchantSlot>().Concat(potions).Concat(removals).ToList(),
            root,
            center,
            size.X * 0.29f,
            size.Y * 0.22f,
            0.44f);

        Log.Info($"[LampyStarBossRush] arranged LBR shop ring: cards={cards.Count}, " +
                 $"relics={relics.Count}, potions={potions.Count}, removal={removals.Count}");
    }

    private static bool IsLbrShop()
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        return BossRushMode.IsActive(state) && BossRushLayout.IsLbrShop(state);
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

    private static void LayoutRing(
        IReadOnlyList<NMerchantSlot> slots,
        Control root,
        Vector2 center,
        float radiusX,
        float radiusY,
        float scale)
    {
        if (slots.Count == 0)
        {
            return;
        }

        Vector2 rootGlobal = root.GlobalPosition;
        for (int i = 0; i < slots.Count; i++)
        {
            NMerchantSlot slot = slots[i];
            float angle = -Mathf.Pi / 2f + Mathf.Tau * i / slots.Count;
            Vector2 target = center + new Vector2(
                Mathf.Cos(angle) * radiusX,
                Mathf.Sin(angle) * radiusY);

            slot.Scale = Vector2.One * scale;
            slot.PivotOffset = slot.Size * 0.5f;
            slot.GlobalPosition = rootGlobal + target - slot.Size * 0.5f;
        }
    }
}
