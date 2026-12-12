using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Godot;
using LampyStarBossRush;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.ScreenContext;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>
/// 独立的 LBR 集市房间：4 个商人按钮 + 一个共享的原版商店面板。
/// 不继承 NMerchantRoom，避免其“一房间一库存一商人按钮”的屏幕上下文空引用。
/// </summary>
public sealed class NMerchantBazaarRoom : Control, IScreenContext
{
    private static readonly MethodInfo InventorySetter =
        typeof(NMerchantInventory)
            .GetProperty(nameof(NMerchantInventory.Inventory), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .GetSetMethod(nonPublic: true)
        ?? throw new MissingMethodException("NMerchantInventory.Inventory setter not found");

    private readonly List<MerchantInventory> _inventories = new();
    private readonly List<Player> _players = new();
    private NMerchantInventory? _panel;
    private Button? _proceed;
    private readonly List<Button> _merchantButtons = new();

    public Control? DefaultFocusedControl => _merchantButtons.Count > 0 ? _merchantButtons[0] : _proceed;

    public static NMerchantBazaarRoom Create(IReadOnlyList<MerchantInventory> inventories, IReadOnlyList<Player> players)
    {
        var room = new NMerchantBazaarRoom();
        room._inventories.AddRange(inventories);
        room._players.AddRange(players);
        return room;
    }

    public override void _Ready()
    {
        try
        {
            BuildUi();
            Log.Info($"[LampyStarBossRush] LBR bazaar room ready with {_inventories.Count} merchants");
        }
        catch (Exception ex)
        {
            Log.Error($"[LampyStarBossRush] LBR bazaar room _Ready failed: {ex}");
        }
    }

    private void BuildUi()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Stop;

        var background = new ColorRect
        {
            Color = new Color(0.10f, 0.13f, 0.10f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(background);
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        var title = new Label
        {
            Text = "LBR 商店 · 四商人集市",
            Position = new Vector2(80, 40),
            Scale = Vector2.One * 1.4f
        };
        AddChild(title);

        for (int i = 0; i < _inventories.Count; i++)
        {
            int index = i;
            var button = new Button
            {
                Text = i switch
                {
                    0 => "卡牌商人 A",
                    1 => "卡牌商人 B",
                    2 => "遗物商人",
                    _ => "药水 / 删牌"
                },
                Position = new Vector2(120 + i * 300, 620),
                Size = new Vector2(240, 80),
                CustomMinimumSize = new Vector2(240, 80),
                Scale = Vector2.One * 0.9f
            };
            button.Pressed += () => TaskHelper.RunSafely(OpenMerchant(index));
            AddChild(button);
            _merchantButtons.Add(button);
        }

        _proceed = new Button
        {
            Text = "继续",
            Position = new Vector2(1100, 40),
            Size = new Vector2(180, 60),
            CustomMinimumSize = new Vector2(180, 60)
        };
        _proceed.Pressed += () => RunManager.Instance.Proceed();
        AddChild(_proceed);

        _panel = CreatePanel();
        if (_panel != null)
        {
            _panel.Initialize(_inventories[0], MerchantRoom.Dialogue);
            _panel.MouseFilter = MouseFilterEnum.Ignore;
        }
    }

    private NMerchantInventory? CreatePanel()
    {
        try
        {
            PackedScene shellScene = PreloadManager.Cache.GetScene(SceneHelper.GetScenePath("rooms/merchant_room"));
            NStandardMerchantRoom shell = shellScene.Instantiate<NStandardMerchantRoom>(PackedScene.GenEditState.Disabled);
            var template = shell.GetNode<NMerchantInventory>("%Inventory");
            string scenePath = template.SceneFilePath;
            Log.Info($"[LampyStarBossRush] LBR shop panel scene path: '{scenePath}'");

            NMerchantInventory panel;
            if (!string.IsNullOrEmpty(scenePath))
            {
                PackedScene panelScene = PreloadManager.Cache.GetScene(scenePath);
                panel = panelScene.Instantiate<NMerchantInventory>(PackedScene.GenEditState.Disabled);
                shell.Free();
            }
            else
            {
                template.Reparent(this, keepGlobalTransform: false);
                panel = template;
                shell.QueueFree();
            }

            AddChild(panel);
            panel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            return panel;
        }
        catch (Exception ex)
        {
            Log.Error($"[LampyStarBossRush] failed to create LBR shop panel: {ex}");
            return null;
        }
    }

    private async Task OpenMerchant(int index)
    {
        if (_panel == null || index >= _inventories.Count)
        {
            return;
        }

        if (_panel.IsOpen)
        {
            _panel.Close();
            await Task.Delay(500);
        }

        HideExtra("%CharacterCards", _inventories[index].CharacterCardEntries.Count);
        HideExtra("%ColorlessCards", _inventories[index].ColorlessCardEntries.Count);
        HideExtra("%Relics", _inventories[index].RelicEntries.Count);
        HideExtra("%Potions", _inventories[index].PotionEntries.Count);

        InventorySetter.Invoke(_panel, [null]);
        _panel.Initialize(_inventories[index], MerchantRoom.Dialogue);
        SetButtonsEnabled(false);
        _panel.Open();
        _panel.Connect(
            NMerchantInventory.SignalName.InventoryClosed,
            Callable.From(() =>
            {
                SetButtonsEnabled(true);
            }),
            4u);
    }

    private void HideExtra(string path, int visibleCount)
    {
        if (_panel == null)
        {
            return;
        }

        Control? container = _panel.GetNodeOrNull<Control>(path);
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

    private void SetButtonsEnabled(bool enabled)
    {
        foreach (Button button in _merchantButtons)
        {
            button.Disabled = !enabled;
        }
        if (_proceed != null)
        {
            _proceed.Disabled = !enabled;
        }
    }
}
