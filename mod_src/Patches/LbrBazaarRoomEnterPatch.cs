using System.Collections.Generic;
using System.Threading.Tasks;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Patches;

/// <summary>LBR 商店进入时替换成自建的四商人房间，避开 NMerchantRoom 的单库存假设。</summary>
[HarmonyPatch(typeof(MerchantRoom), nameof(MerchantRoom.EnterInternal))]
public static class LbrBazaarRoomEnterPatch
{
    [HarmonyPrefix]
    public static bool Prefix(MerchantRoom __instance, IRunState? runState, ref Task __result)
    {
        if (runState == null || !BossRushMode.IsActive(runState) || !BossRushLayout.IsLbrShop(runState))
        {
            return true;
        }

        __result = EnterBazaarAsync(__instance, runState);
        return false;
    }

    private static async Task EnterBazaarAsync(MerchantRoom room, IRunState runState)
    {
        IReadOnlyList<Player> players = runState.Players;
        if (players.Count == 0)
        {
            return;
        }

        await PreloadManager.LoadRoomMerchantAssets();
        var bazaar = NMerchantBazaarRoom.Create(LbrBazaar.GetOrCreate(players[0]), players);
        NRun.Instance?.SetCurrentRoom(bazaar);
        Log.Info("[LampyStarBossRush] entered independent LBR bazaar room");
        await Hook.AfterRoomEntered(runState, room);
    }
}
