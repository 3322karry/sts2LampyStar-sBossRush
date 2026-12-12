using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Runs;

namespace LampyStarBossRush.Modes;

/// <summary>Boss Rush 固定地图的节点类型（仅用于布局计算，不写入 MapPoint）。</summary>
public enum BossRushNodeKind
{
    Unknown,
    Treasure,
    Rest,
    Shop,
    LbrRest,
    LbrShop,
    Boss
}

public readonly record struct BossRushPointSpec(int Col, BossRushNodeKind Kind);

public sealed class BossRushRow
{
    public BossRushRow(params BossRushPointSpec[] points)
    {
        Points = points;
    }

    public IReadOnlyList<BossRushPointSpec> Points { get; }
}

/// <summary>
/// 三幕固定地图的单一事实来源：布局生成、LBR 事件/商店坐标判定、双 Boss 判定都走这里。
///
/// 每个循环：非最终 Boss → LBR 回复点（L）→ 并列三选一 {?，LBR 商店，火堆}。
/// 循环数：Act1=3、Act2=3、Act3=2；最终 Boss 是女王 + 实验体 + 沙漏的三连战。
/// </summary>
public static class BossRushLayout
{
    public const int Act1Loops = 3;
    public const int Act2Loops = 3;
    public const int Act3Loops = 2;

    private static readonly int[] ZigZagColumns = [1, 0, 2];

    public static IReadOnlyList<BossRushRow> Build(int actIndex)
    {
        var rows = new List<BossRushRow>();
        int rowIndex = 0;

        void Single(BossRushNodeKind kind)
        {
            rows.Add(new BossRushRow(new BossRushPointSpec(
                ZigZagColumns[rowIndex % ZigZagColumns.Length], kind)));
            rowIndex++;
        }

        void Parallel()
        {
            rows.Add(new BossRushRow(
                new BossRushPointSpec(0, BossRushNodeKind.Unknown),
                new BossRushPointSpec(1, BossRushNodeKind.LbrShop),
                new BossRushPointSpec(2, BossRushNodeKind.Rest)));
            rowIndex++;
        }

        if (actIndex == 0)
        {
            Single(BossRushNodeKind.Unknown);
            Single(BossRushNodeKind.Unknown);
            Single(BossRushNodeKind.Treasure);
            for (int i = 0; i < Act1Loops; i++)
            {
                Single(BossRushNodeKind.Boss);
                Single(BossRushNodeKind.LbrRest);
                Parallel();
            }
        }
        else if (actIndex == 1)
        {
            Single(BossRushNodeKind.Treasure);
            for (int i = 0; i < Act2Loops; i++)
            {
                Single(BossRushNodeKind.Unknown);
                Single(BossRushNodeKind.Boss);
                Single(BossRushNodeKind.LbrRest);
                Parallel();
            }
        }
        else
        {
            Single(BossRushNodeKind.Unknown);
            Single(BossRushNodeKind.Treasure);
            for (int i = 0; i < Act3Loops; i++)
            {
                Single(BossRushNodeKind.Unknown);
                Single(BossRushNodeKind.Boss);
                Single(BossRushNodeKind.Boss);
                Single(BossRushNodeKind.LbrRest);
                Parallel();
            }
        }

        return rows;
    }

    public static BossRushNodeKind? KindAt(int actIndex, MapCoord coord)
    {
        IReadOnlyList<BossRushRow> rows = Build(actIndex);
        int row = coord.row - 1;
        if (row < 0 || row >= rows.Count)
        {
            return null;
        }

        foreach (BossRushPointSpec point in rows[row].Points)
        {
            if (point.Col == coord.col)
            {
                return point.Kind;
            }
        }
        return null;
    }

    public static bool IsLbrRest(IRunState? runState)
    {
        return KindAtCurrent(runState) == BossRushNodeKind.LbrRest;
    }

    public static bool IsLbrShop(IRunState? runState)
    {
        return KindAtCurrent(runState) == BossRushNodeKind.LbrShop;
    }

    public static bool IsFinalBoss(IRunState? runState)
    {
        MapPoint? current = runState?.CurrentMapPoint;
        MapPoint? boss = runState?.Map?.BossMapPoint;
        return current != null && boss != null && current.coord == boss.coord;
    }

    /// <summary>Act3 的非最终 Boss 节点有 25% 概率变成双 Boss（按 seed + 坐标确定，读档一致）。</summary>
    public static bool IsDoubleBoss(IRunState? runState)
    {
        if (runState == null || runState.CurrentActIndex != 2 || IsFinalBoss(runState))
        {
            return false;
        }
        MapPoint? current = runState.CurrentMapPoint;
        if (current == null || current.PointType != MapPointType.Boss)
        {
            return false;
        }

        uint hash = 2166136261u;
        foreach (char c in runState.Rng.StringSeed)
        {
            hash = (hash ^ c) * 16777619u;
        }
        hash = (hash ^ (uint)(current.coord.col * 397)) * 16777619u;
        hash = (hash ^ (uint)current.coord.row) * 16777619u;
        return hash % 100u < 25u;
    }

    public static MapPointType ToMapPointType(BossRushNodeKind kind)
    {
        return kind switch
        {
            BossRushNodeKind.Unknown => MapPointType.Unknown,
            BossRushNodeKind.Treasure => MapPointType.Treasure,
            BossRushNodeKind.Rest => MapPointType.RestSite,
            BossRushNodeKind.Shop => MapPointType.Shop,
            BossRushNodeKind.LbrRest => MapPointType.Unknown,
            BossRushNodeKind.LbrShop => MapPointType.Shop,
            BossRushNodeKind.Boss => MapPointType.Boss,
            _ => MapPointType.Unknown
        };
    }

    private static BossRushNodeKind? KindAtCurrent(IRunState? runState)
    {
        MapPoint? current = runState?.CurrentMapPoint;
        return current == null ? null : KindAt(runState!.CurrentActIndex, current.coord);
    }
}
