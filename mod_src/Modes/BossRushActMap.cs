using MegaCrit.Sts2.Core.Map;

namespace LampyStarBossRush.Modes;

/// <summary>
/// Boss Rush 的固定地图。布局由 <see cref="BossRushLayout"/> 统一提供：
/// 单行节点走之字形，循环末尾的 {?、LBR 商店、火堆} 是并列三选一。
/// </summary>
public sealed class BossRushActMap : ActMap
{
    private const int Columns = 3;

    private readonly MapPoint?[,] _grid;

    public override MapPoint BossMapPoint { get; }

    public override MapPoint StartingMapPoint { get; }

    protected override MapPoint?[,] Grid => _grid;

    private BossRushActMap(int actIndex)
    {
        IReadOnlyList<BossRushRow> rows = BossRushLayout.Build(actIndex);
        int rowCount = rows.Count;
        _grid = new MapPoint?[Columns, rowCount + 1];

        StartingMapPoint = new MapPoint(1, 0)
        {
            PointType = MapPointType.Ancient,
            CanBeModified = false
        };
        BossMapPoint = new MapPoint(1, rowCount + 1)
        {
            PointType = MapPointType.Boss,
            CanBeModified = false
        };
        startMapPoints.Add(StartingMapPoint);

        IReadOnlyList<MapPoint> previousRow = [StartingMapPoint];
        for (int row = 0; row < rows.Count; row++)
        {
            var currentRow = new List<MapPoint>();
            foreach (BossRushPointSpec spec in rows[row].Points)
            {
                var point = new MapPoint(spec.Col, row + 1)
                {
                    PointType = BossRushLayout.ToMapPointType(spec.Kind),
                    CanBeModified = false
                };
                _grid[spec.Col, row + 1] = point;
                currentRow.Add(point);

                foreach (MapPoint previous in previousRow)
                {
                    previous.AddChildPoint(point);
                }
            }

            previousRow = currentRow;
        }

        foreach (MapPoint point in previousRow)
        {
            point.AddChildPoint(BossMapPoint);
        }
    }

    public static BossRushActMap Create(int actIndex)
    {
        return new BossRushActMap(actIndex);
    }
}
