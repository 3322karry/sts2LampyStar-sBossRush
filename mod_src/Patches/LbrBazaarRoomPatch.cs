using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 4 商人集市：标准房间保留原版外壳/单面板，额外 3 个商人按钮挂在 NGame 根节点上，
/// 点击时切换同一个 NMerchantInventory 的库存，避免复制商店场景造成屏幕上下文异常。
/// </summary>
[HarmonyPatch(typeof(NStandardMerchantRoom), nameof(NStandardMerchantRoom._Ready))]
public static class LbrBazaarRoomPatch
{
    private static readonly MethodInfo InventorySetter =
        typeof(NMerchantInventory)
            .GetProperty(nameof(NMerchantInventory.Inventory), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .GetSetMethod(nonPublic: true)
        ?? throw new MissingMethodException("NMerchantInventory.Inventory setter not found");

    [HarmonyPostfix]
    public static void Postfix(NStandardMerchantRoom __instance)
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        if (!BossRushMode.IsActive(state) || !BossRushLayout.IsLbrShop(state) || state.Players.Count == 0)
        {
            return;
        }

        try
        {
            IReadOnlyList<MerchantInventory> inventories = LbrBazaar.GetOrCreate(state.Players[0]);
            if (inventories.Count <= 1)
            {
                return;
            }

            var buttonTemplate = __instance.GetNode<NMerchantButton>("%MerchantButton");
            Log.Info($"[LampyStarBossRush] LBR bazaar template found: {buttonTemplate != null}");
            for (int i = 1; i < inventories.Count; i++)
            {
                var button = (NMerchantButton)buttonTemplate.Duplicate();
                button.Name = $"LbrMerchant{i}";
                button.TopLevel = true;
                button.Position = new Vector2(180 + i * 250, 640);
                button.Scale = Vector2.One * 0.7f;
                button.ZIndex = 100;
                NGame.Instance.AddChild(button);

                int index = i;
                button.Connect(
                    NMerchantButton.SignalName.MerchantOpened,
                    Callable.From<NMerchantButton>(_ =>
                        TaskHelper.RunSafely(OpenMerchant(__instance, inventories, index))));
                Log.Info($"[LampyStarBossRush] LBR bazaar merchant {i + 1} button ready");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"[LampyStarBossRush] failed to build LBR bazaar buttons: {ex}");
        }
    }

    private static async Task OpenMerchant(
        NStandardMerchantRoom room,
        IReadOnlyList<MerchantInventory> inventories,
        int index)
    {
        NMerchantInventory panel = room.Inventory;
        if (panel.IsOpen)
        {
            panel.Close();
            await Task.Delay(500);
        }

        HideExtra(panel, "%CharacterCards", inventories[index].CharacterCardEntries.Count);
        HideExtra(panel, "%ColorlessCards", inventories[index].ColorlessCardEntries.Count);
        HideExtra(panel, "%Relics", inventories[index].RelicEntries.Count);
        HideExtra(panel, "%Potions", inventories[index].PotionEntries.Count);

        InventorySetter.Invoke(panel, [null]);
        panel.Initialize(inventories[index], MerchantRoom.Dialogue);
        room.ProceedButton.Disable();
        panel.Open();
        panel.Connect(
            NMerchantInventory.SignalName.InventoryClosed,
            Callable.From(() =>
            {
                room.ProceedButton.Enable();
                room.ProceedButton.SetPulseState(isPulsing: true);
            }),
            4u);
        Log.Info($"[LampyStarBossRush] opened LBR bazaar merchant {index + 1}");
    }

    private static void HideExtra(NMerchantInventory panel, string path, int visibleCount)
    {
        Control? container = panel.GetNodeOrNull<Control>(path);
        if (container == null)
        {
            return;
        }

        for (int i = 0; i < container.GetChildCount(); i++)
        {
            if (container.GetChild(i) is Control slot)
            {
                slot.Visible = i < visibleCount;
            }
        }
    }
}

[HarmonyPatch(typeof(MerchantRoom), nameof(MerchantRoom.Exit))]
public static class LbrBazaarExitPatch
{
    [HarmonyPostfix]
    public static void Postfix(IRunState? runState)
    {
        if (runState == null)
        {
            return;
        }

        foreach (var player in runState.Players)
        {
            LbrBazaar.Clear(player.NetId);
        }
    }
}
