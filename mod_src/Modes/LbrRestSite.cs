using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace LampyStarBossRush.Modes;

/// <summary>
/// LBR 回复点：每个非最终 Boss 后的固定事件。
/// 选项 1：回复 25% 最大生命；选项 2：回复 75% 最大生命并获得一张「受伤」诅咒。
/// </summary>
public sealed class LbrRestSite : ModEventTemplate
{
    public override string LocTable => ModEntry.LocTableId;

    public override EventAssetProfile AssetProfile =>
        new(InitialPortraitPath: "res://images/events/self_help_book.png");

    public override LocString InitialDescription => new(ModEntry.LocTableId, "lbr_rest.description");

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        var heal25 = new EventOption(
            this,
            () => HealAsync(25, addCurse: false),
            new LocString(ModEntry.LocTableId, "lbr_rest.heal25.title"),
            new LocString(ModEntry.LocTableId, "lbr_rest.heal25.description"),
            "LBR_HEAL_25",
            Array.Empty<IHoverTip>());

        var heal75 = new EventOption(
            this,
            () => HealAsync(75, addCurse: true),
            new LocString(ModEntry.LocTableId, "lbr_rest.heal75.title"),
            new LocString(ModEntry.LocTableId, "lbr_rest.heal75.description"),
            "LBR_HEAL_75",
            Array.Empty<IHoverTip>());

        return [heal25, heal75];
    }

    private async Task HealAsync(int percent, bool addCurse)
    {
        if (Owner == null)
        {
            SetEventFinished(new LocString(ModEntry.LocTableId, "lbr_rest.done"));
            return;
        }

        int amount = Math.Max(1, (int)Math.Ceiling(Owner.Creature.MaxHp * percent / 100m));
        await CreatureCmd.Heal(Owner.Creature, amount);
        if (addCurse)
        {
            await CardPileCmd.AddCurseToDeck<Injury>(Owner);
        }

        SetEventFinished(new LocString(ModEntry.LocTableId, "lbr_rest.done"));
    }
}
