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
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 4 商人集市：复用同一个原版商店面板，切换 4 份库存，避免复制商店场景导致的屏幕上下文异常。
/// </summary>
[HarmonyPatch(typeof(NStandardMerchantRoom), nameof(NStandardMerchantRoom._Ready))]
public static class LbrBazaarRoomPatch
{
    private static readonly AccessTools.FieldRef<NMerchantRoom, List<Player>> PlayersRef =
        AccessTools.FieldRefAccess<NMerchantRoom, List<Player>>("_players");

    private static readonly MethodInfo InventorySetter =
        typeof(NMerchantInventory)
            .GetProperty(nameof(NMerchantInventory.Inventory), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .GetSetMethod(nonPublic: true)
        ?? throw new MissingMethodException("NMerchantInventory.Inventory setter not found");

    [HarmonyPostfix]
    public static void Postfix(NStandardMerchantRoom __instance)
    {
        IRunState? state = RunManager.Instance.DebugOnlyGetState();
        if (!BossRushMode.IsActive(state) || !BossRushLayout.IsLbrShop(state))
        {
            return;
        }

        List<Player> players = PlayersRef(__instance);
        if (players.Count == 0)
        {
            return;
        }

        IReadOnlyList<MerchantInventory> inventories = LbrBazaar.GetOrCreate(players[0]);
        if (inventories.Count <= 1)
        {
            return;
        }

        var buttonTemplate = __instance.GetNode<NMerchantButton>("%MerchantButton");
        for (int i = 1; i < inventories.Count; i++)
        {
            try
            {
                var button = (NMerchantButton)buttonTemplate.Duplicate();
                button.Name = $"LbrMerchant{i}";
                button.Position = new Vector2(180 + i * 250, 590);
                button.Scale = Vector2.One * 0.7f;
                __instance.AddChild(button);

                int index = i;
                button.Connect(
                    NMerchantButton.SignalName.MerchantOpened,
                    Callable.From<NMerchantButton>(_ =>
                        TaskHelper.RunSafely(OpenMerchant(__instance, inventories, index))));
                Log.Info($"[LampyStarBossRush] LBR bazaar merchant {i + 1} button ready");
            }
            catch (Exception ex)
            {
                Log.Error($"[LampyStarBossRush] failed to create LBR merchant {i + 1}: {ex}");
            }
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
