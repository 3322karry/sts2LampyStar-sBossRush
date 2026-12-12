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
/// 1. 初始化前把原版 5/2/3/3 槽位扩展到 21/6/9/11；
/// 2. 初始化后保留槽位在原分类容器内（避免卡面视觉脱离），把容器按表格重排并放进一个纵向滚动容器。
/// </summary>
[HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
public static class LbrShopUiPatch
{
    private const int Columns = 6;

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
        if (root == null || root.GetNodeOrNull<Control>("LbrShopScroll") != null)
        {
            return;
        }

        var scroll = new ScrollContainer
        {
            Name = "LbrShopScroll",
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto,
            ClipContents = true
        };
        root.AddChild(scroll);
        scroll.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var column = new VBoxContainer
        {
            Name = "LbrShopTable",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        column.AddThemeConstantOverride("separation", 12);
        scroll.AddChild(column);

        int total = 0;
        foreach (string path in new[] { "%CharacterCards", "%ColorlessCards", "%Relics", "%Potions" })
        {
            Control? container = __instance.GetNodeOrNull<Control>(path);
            if (container == null)
            {
                continue;
            }

            total += ArrangeContainer(container, column);
        }

        NMerchantCardRemoval? removal = __instance.GetNodeOrNull<NMerchantCardRemoval>("%MerchantCardRemoval");
        if (removal != null)
        {
            if (removal.GetParent() != column)
            {
                removal.Reparent(column, keepGlobalTransform: false);
            }
            removal.CustomMinimumSize = new Vector2(120, 120);
            total++;
        }

        Log.Info($"[LampyStarBossRush] arranged LBR shop table: slots={total}, columns={Columns}");
    }

    private static int ArrangeContainer(Control container, VBoxContainer column)
    {
        List<NMerchantSlot> slots = container.GetChildrenRecursive<NMerchantSlot>().ToList();
        if (slots.Count == 0)
        {
            return 0;
        }

        Vector2 cell = slots[0].Size;
        if (cell.X < 40f || cell.Y < 40f)
        {
            cell = new Vector2(150f, 210f);
        }

        // 槽位保持原父级，只改容器内位置，避免 NCard 卡面视觉脱离槽位。
        for (int i = 0; i < slots.Count; i++)
        {
            NMerchantSlot slot = slots[i];
            int col = i % Columns;
            int row = i / Columns;
            slot.Position = new Vector2(col * (cell.X + 8f), row * (cell.Y + 8f));
        }

        int rows = (slots.Count + Columns - 1) / Columns;
        container.ClipContents = false;
        container.CustomMinimumSize = new Vector2(
            Columns * (cell.X + 8f),
            rows * (cell.Y + 8f));
        container.Size = container.CustomMinimumSize;

        if (container.GetParent() != column)
        {
            container.Reparent(column, keepGlobalTransform: false);
        }
        return slots.Count;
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
}
