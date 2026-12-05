using System;
using System.Linq;
using Godot;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.addons.mega_text;

namespace LampyStarBossRush.Patches;

/// <summary>
/// 在单人模式子菜单追加一个 “Boss Rush” 按钮：
/// 点击后标记下一次角色选择，随后复用原版角色选择 / 出发流程。
/// </summary>
[HarmonyPatch(typeof(NSingleplayerSubmenu), nameof(NSingleplayerSubmenu._Ready))]
public static class BossRushMenuPatch
{
    [HarmonyPostfix]
    public static void Postfix(NSingleplayerSubmenu __instance)
    {
        try
        {
            Control container = __instance.GetNode<Control>("%ButtonContainer");
            if (container.GetNodeOrNull<Control>("BossRushButton") != null)
            {
                return;
            }

            var standard = __instance.GetNode<NSubmenuButton>("%StandardButton");
            var button = (NSubmenuButton)standard.Duplicate();
            button.Name = "BossRushButton";
            button.Visible = true;
            button.SetEnabled(true);
            container.AddChild(button);
            // 放在标准模式之后，避免新卡片被挤到轮播最右侧。
            container.MoveChild(button, Math.Min(standard.GetIndex() + 1, container.GetChildCount() - 1));

            var title = button.GetChildrenRecursive<MegaLabel>().FirstOrDefault();
            title?.SetTextAutoSize(ModEntry.Localization.Get(BossRushMode.TitleKey, "Boss Rush"));

            var description = button.GetChildrenRecursive<MegaRichTextLabel>().FirstOrDefault();
            if (description != null)
            {
                description.Text = ModEntry.Localization.Get(
                    BossRushMode.DescriptionKey,
                    "Fight boss after boss in a dedicated arena.");
            }

            button.SetIcon("custom");
            button.Connect(
                NClickableControl.SignalName.Released,
                Callable.From<NButton>(_ => OnBossRushPressed(__instance, button)));

            if (container is not Container)
            {
                button.Position = standard.Position + new Vector2(0, standard.Size.Y + 12);
            }

            Log.Info("[LampyStarBossRush] Boss Rush menu button added");
        }
        catch (Exception ex)
        {
            Log.Error($"[LampyStarBossRush] failed to add menu button: {ex}");
        }
    }

    private static void OnBossRushPressed(NSingleplayerSubmenu submenu, NButton button)
    {
        BossRushMode.PendingCharacterSelect = true;
        var open = AccessTools.Method(typeof(NSingleplayerSubmenu), "OpenCharacterSelect");
        if (open == null)
        {
            BossRushMode.PendingCharacterSelect = false;
            Log.Error("[LampyStarBossRush] OpenCharacterSelect not found");
            return;
        }

        open.Invoke(submenu, [button]);
    }
}
