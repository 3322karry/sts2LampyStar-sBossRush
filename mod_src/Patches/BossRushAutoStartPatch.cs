using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 自动化测试入口：设置环境变量 BOSS_RUSH_AUTOSTART=1 时，从主菜单直接用铁甲战士开一局
/// Boss Rush（不保存），用于无人值守的实机回归。正常游玩不会触发。
///
/// BOSS_RUSH_DEBUG_BOSS=1 时，开跑后直接跳到当前幕第一个 Boss 节点，快速验证 Boss 池与血量。
/// </summary>
[HarmonyPatch(typeof(NMainMenu), nameof(NMainMenu._Ready))]
public static class BossRushAutoStartPatch
{
    private static bool _started;

    [HarmonyPostfix]
    public static void Postfix()
    {
        if (_started || System.Environment.GetEnvironmentVariable("BOSS_RUSH_AUTOSTART") != "1")
        {
            return;
        }

        _started = true;
        Log.Info("[LampyStarBossRush] BOSS_RUSH_AUTOSTART=1, starting test run");
        TaskHelper.RunSafely(StartAsync());
    }

    private static async Task StartAsync()
    {
        if (Engine.GetMainLoop() is SceneTree tree)
        {
            await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        if (NGame.Instance == null)
        {
            Log.Error("[LampyStarBossRush] autostart: NGame.Instance is null");
            return;
        }

        Player player = Player.CreateForNewRun<Ironclad>(UnlockState.all, 1UL);
        await NGame.Instance.StartNewSingleplayerRun(
            player,
            shouldSave: false,
            ActModel.GetDefaultList(),
            Array.Empty<ModifierModel>(),
            BossRushMode.MakeSeed("TEST"),
            GameMode.Standard,
            isCustomGame: true,
            BossRushMode.AscensionLevel);

        string? debugAct = System.Environment.GetEnvironmentVariable("BOSS_RUSH_DEBUG_ACT");
        if (debugAct is "1" or "2" or "3" or "all")
        {
            await Task.Delay(1500);
            Log.Info("[LampyStarBossRush] debug act: entering act 2");
            await RunManager.Instance.EnterAct(1);

            if (debugAct is "2" or "3" or "all")
            {
                await Task.Delay(1500);
                Log.Info("[LampyStarBossRush] debug act: entering act 3");
                await RunManager.Instance.EnterAct(2);
            }
        }

        if (System.Environment.GetEnvironmentVariable("BOSS_RUSH_DEBUG_FILTERS") == "1")
        {
            RunState? filterState = RunManager.Instance.DebugOnlyGetState();
            if (filterState != null)
            {
                foreach (string relicId in BossRushMode.BlockedRelicIds)
                {
                    RelicModel? relic = ModelDb.AllRelics.FirstOrDefault(r => r.Id.Entry == relicId);
                    Log.Info(relic == null
                        ? $"[LampyStarBossRush] filter relic {relicId} MISSING"
                        : $"[LampyStarBossRush] filter relic {relicId} allowed={relic.IsAllowed(filterState)} shops={relic.IsAllowedInShops}");
                }
            }
        }

        if (System.Environment.GetEnvironmentVariable("BOSS_RUSH_DEBUG_SHOP") == "1")
        {
            await Task.Delay(1500);
            RunState? shopState = RunManager.Instance.DebugOnlyGetState();
            if (shopState == null)
            {
                Log.Error("[LampyStarBossRush] debug shop: no run state");
                return;
            }

            IReadOnlyList<BossRushRow> rows = BossRushLayout.Build(shopState.CurrentActIndex);
            for (int row = 0; row < rows.Count; row++)
            {
                foreach (BossRushPointSpec spec in rows[row].Points)
                {
                    if (spec.Kind != BossRushNodeKind.LbrShop)
                    {
                        continue;
                    }

                    var coord = new MapCoord(spec.Col, row + 1);
                    Log.Info($"[LampyStarBossRush] debug shop: jumping to {coord}");
                    await RunManager.Instance.EnterMapCoordDebug(coord, RoomType.Shop, MapPointType.Shop);
                    return;
                }
            }

            Log.Error("[LampyStarBossRush] debug shop: no LBR shop coordinate");
            return;
        }

        if (System.Environment.GetEnvironmentVariable("BOSS_RUSH_DEBUG_BOSS") != "1")
        {
            return;
        }

        await Task.Delay(1500);
        RunState? state = RunManager.Instance.DebugOnlyGetState();
        MapPoint? bossPoint = state?.Map.GetAllMapPoints().FirstOrDefault(p => p.PointType == MapPointType.Boss);
        if (bossPoint == null)
        {
            Log.Error("[LampyStarBossRush] debug boss: no boss map point");
            return;
        }

        Log.Info($"[LampyStarBossRush] debug boss act={state!.CurrentActIndex + 1} jumping to {bossPoint.coord}");
        await RunManager.Instance.EnterMapCoordDebug(
            bossPoint.coord,
            RoomType.Boss,
            MapPointType.Boss);
    }
}
