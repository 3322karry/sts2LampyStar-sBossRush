namespace LampyStarBossRush.Modes;

/// <summary>
/// Boss Rush 模式的稳定标识与本地化键。
/// 这里是模式层的单一事实来源：UI、存档标记、调试命令都引用这些常量，不要散落字符串。
/// </summary>
public static class BossRushMode
{
    /// <summary>模式内部 id（存档、日志、调试用；不是游戏 GameMode 枚举值）。</summary>
    public const string Id = "boss_rush";

    public const string TitleKey = "boss_rush.mode.title";
    public const string DescriptionKey = "boss_rush.mode.description";
}
