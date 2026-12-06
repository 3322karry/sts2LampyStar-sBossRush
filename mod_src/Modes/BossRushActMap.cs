using MegaCrit.Sts2.Core.Map;

namespace LampyStarBossRush.Modes;

/// <summary>
/// Boss Rush 的固定单路径地图。
///
/// 房间序列（不含最终 Boss，最终 Boss 由 <see cref="ActMap.BossMapPoint"/> 表示）：
/// Act 1: ??T (B R ?? S)^4
/// Act 2: T (? B R ?? S B)^4 R
/// Act 3: ?T (? B B R ?? S B)^3 R
///
/// 其中 T=宝箱、R=火堆、S=商店、?=问号、B=普通 Boss 节点。
/// 每个循环的商店前额外插入两个问号。
/// </summary>
public sealed class BossRushActMap : ActMap
{
    private const int Columns = 3;
    private const int CenterColumn = 1;

    private readonly MapPoint?[,] _grid;

    public override MapPoint BossMapPoint { get; }

    public override MapPoint StartingMapPoint { get; }

    protected override MapPoint?[,] Grid => _grid;

    private BossRushActMap(string pattern)
    {
        int rows = pattern.Length;
        _grid = new MapPoint?[Columns, rows + 1];

        StartingMapPoint = new MapPoint(CenterColumn, 0)
        {
            PointType = MapPointType.Ancient,
            CanBeModified = false
        };
        BossMapPoint = new MapPoint(CenterColumn, rows + 1)
        {
            PointType = MapPointType.Boss,
            CanBeModified = false
        };
        startMapPoints.Add(StartingMapPoint);

        MapPoint previous = StartingMapPoint;
        for (int i = 0; i < rows; i++)
        {
            var point = new MapPoint(CenterColumn, i + 1)
            {
                PointType = ToPointType(pattern[i]),
                CanBeModified = false
            };
            _grid[CenterColumn, i + 1] = point;
            previous.AddChildPoint(point);
            previous = point;
        }

        previous.AddChildPoint(BossMapPoint);
    }

    public static BossRushActMap Create(int actIndex)
    {
        return new BossRushActMap(PatternFor(actIndex));
    }

    private static string PatternFor(int actIndex)
    {
        return actIndex switch
        {
            0 => "??T" + Repeat("BR??S", 4),
            1 => "T" + Repeat("?BR??SB", 4) + "R",
            2 => "?T" + Repeat("?BBR??SB", 3) + "R",
            _ => "T"
        };
    }

    private static string Repeat(string value, int count)
    {
        return string.Concat(Enumerable.Repeat(value, count));
    }

    private static MapPointType ToPointType(char symbol)
    {
        return symbol switch
        {
            '?' => MapPointType.Unknown,
            'T' => MapPointType.Treasure,
            'R' => MapPointType.RestSite,
            'S' => MapPointType.Shop,
            'B' => MapPointType.Boss,
            _ => MapPointType.Unknown
        };
    }
}
