using System;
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

    /// <summary>Boss 及 Boss 战内所有形态/召唤物的生命倍率。</summary>
    public const decimal BossHpMultiplier = 0.7m;

    /// <summary>涅奥额外选项展示的卡牌数量。</summary>
    public const int NeowCardCount = 30;

    public const string TitleKey = "boss_rush.mode.title";
    public const string DescriptionKey = "boss_rush.mode.description";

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
}
