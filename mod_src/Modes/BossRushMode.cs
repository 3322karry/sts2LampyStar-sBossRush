using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>
/// Boss Rush 模式的稳定标识、规则常量与运行态判定。
///
/// 该模式复用原版三幕（密林 / 巢穴 / 荣耀），通过 seed 前缀标记跑局，
/// 因此读档后仍能识别；不要依赖静态内存标记。
/// </summary>
public static class BossRushMode
{
    public const string Id = "boss_rush";

    /// <summary>Boss Rush 跑局的 seed 前缀；同时充当存档内的模式标记。</summary>
    public const string SeedPrefix = "BOSSRUSH-";

    /// <summary>进阶固定为 A9。</summary>
    public const int AscensionLevel = 9;

    /// <summary>开局额外金币。</summary>
    public const int StartingGoldBonus = 300;

    /// <summary>一、二层 Boss 生命倍率。</summary>
    public const decimal BossHpMultiplier = 0.7m;

    /// <summary>三层 Boss 生命倍率。</summary>
    public const decimal Act3BossHpMultiplier = 0.65m;

    /// <summary>涅奥额外选项展示的卡牌数量。</summary>
    public const int NeowCardCount = 30;

    public const string TitleKey = "boss_rush.mode.title";
    public const string DescriptionKey = "boss_rush.mode.description";

    /// <summary>
    /// 本模式屏蔽的遗物。佛珠手链在本模式中没有意义（问号已不会遇怪）；
    /// 钓鱼竿/祈祷轮只在普通小怪战斗中生效，Boss Rush 没有普通战斗。
    /// </summary>
    public static readonly IReadOnlySet<string> BlockedRelicIds = new HashSet<string>(StringComparer.Ordinal)
    {
        "JUZU_BRACELET",
        "FISHING_ROD",
        "PRAYER_WHEEL"
    };

    /// <summary>
    /// 本模式屏蔽的负面事件（含会造成伤害、诅咒、最大生命损失、强制战斗或明显亏损的事件）。
    /// 事件 id 来自游戏本地化 key 的前缀；需要调整时只改这一张表。
    /// </summary>
    public static readonly IReadOnlySet<string> BlockedEventIds = new HashSet<string>(StringComparer.Ordinal)
    {
        "ABYSSAL_BATHS",
        "BATTLEWORN_DUMMY",
        "BRAIN_LEECH",
        "COLOSSAL_FLOWER",
        "CRYSTAL_SPHERE",
        "DENSE_VEGETATION",
        "DOLL_ROOM",
        "DOORS_OF_LIGHT_AND_DARK",
        "DROWNING_BEACON",
        "FAKE_MERCHANT",
        "FIELD_OF_MAN_SIZED_HOLES",
        "GRAVE_OF_THE_FORGOTTEN",
        "JUNGLE_MAZE_ADVENTURE",
        "LOST_WISP",
        "LUMINOUS_CHOIR",
        "MORPHIC_GROVE",
        "MUSEUM_OF_TORTURE",
        "PUNCH_OFF",
        "REFLECTIONS",
        "ROOM_FULL_OF_CHEESE",
        "ROUND_TEA_PARTY",
        "SHRINE_OF_THE_WARLORD",
        "SLIPPERY_BRIDGE",
        "SPIRIT_GRAFTER",
        "STONE_OF_ALL_TIME",
        "SUNKEN_STATUE",
        "SUNKEN_TREASURY",
        "TABLET_OF_TRUTH",
        "THE_LANTERN_KEY",
        "THE_LEGENDS_WERE_TRUE",
        "THERMAE_NONUPEIPE",
        "THIS_OR_THAT",
        "TRASH_HEAP",
        "TRIAL",
        "UNREST_SITE",
        "WATERFALL_OF_OBVIOUS_SECRETS",
        "WELLSPRING",
        "WHISPERING_HOLLOW",
        "WUPPY_IN_TROUBLE",
        "ZEN_WEAVER"
    };

    /// <summary>主菜单按钮按下后，下一个角色选择界面属于 Boss Rush。</summary>
    public static bool PendingCharacterSelect { get; set; }

    public static bool IsBossRushSeed(string? seed)
    {
        return !string.IsNullOrEmpty(seed) &&
               seed.StartsWith(SeedPrefix, StringComparison.Ordinal);
    }

    public static string MakeSeed(string seed)
    {
        return IsBossRushSeed(seed) ? seed : SeedPrefix + seed;
    }

    public static bool IsActive(IRunState? runState)
    {
        return runState != null && IsBossRushSeed(runState.Rng.StringSeed);
    }

    public static decimal BossHpMultiplierForAct(int actIndex)
    {
        return actIndex >= 2 ? Act3BossHpMultiplier : BossHpMultiplier;
    }

    public static bool IsBlockedRelic(string relicId)
    {
        return BlockedRelicIds.Contains(relicId);
    }

    public static bool IsBlockedEvent(string eventId)
    {
        return BlockedEventIds.Contains(eventId);
    }
}
