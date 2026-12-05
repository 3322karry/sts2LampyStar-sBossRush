using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 标记由主菜单 Boss Rush 按钮打开的角色选择界面；Embark 时写入 seed 前缀并改用默认三幕。
/// </summary>
[HarmonyPatch(typeof(NCharacterSelectScreen))]
public static class BossRushCharacterSelectPatch
{
    private static readonly ConditionalWeakTable<NCharacterSelectScreen, object> BossRushScreens = new();

    [HarmonyPostfix]
    [HarmonyPatch(nameof(NCharacterSelectScreen.InitializeSingleplayer))]
    public static void AfterInitializeSingleplayer(NCharacterSelectScreen __instance)
    {
        BossRushScreens.Remove(__instance);
        if (BossRushMode.PendingCharacterSelect)
        {
            BossRushScreens.Add(__instance, new object());
            BossRushMode.PendingCharacterSelect = false;

            NAscensionPanel? panel = __instance.GetChildrenRecursive<NAscensionPanel>().FirstOrDefault();
            if (panel != null)
            {
                panel.SetMaxAscension(BossRushMode.AscensionLevel);
                panel.SetAscensionLevel(BossRushMode.AscensionLevel);
            }

            Log.Info("[LampyStarBossRush] character select marked as Boss Rush (A9)");
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(NCharacterSelectScreen.BeginRun))]
    public static void BeforeBeginRun(
        NCharacterSelectScreen __instance,
        ref string seed,
        ref List<ActModel> acts,
        ref IReadOnlyList<ModifierModel> modifiers)
    {
        if (!BossRushScreens.TryGetValue(__instance, out _))
        {
            return;
        }

        BossRushScreens.Remove(__instance);
        seed = BossRushMode.MakeSeed(seed);
        acts = ActModel.GetDefaultList().ToList();
        modifiers = new List<ModifierModel>();

        Log.Info($"[LampyStarBossRush] embark via Boss Rush button: seed={seed}");
    }
}
