# LampyStar's Boss Rush

《杀戮尖塔 2》(Slay the Spire 2) 的 **Boss Rush（首领连战）** 模式模组，基于 [RitsuLib](https://github.com/BAKAOLC/STS2-RitsuLib) 开发。

- 模组 id / 程序集：`LampyStarBossRush`
- 作者：LampyStar_灯星兰
- 目标游戏：**0.115.0**
- RitsuLib：**0.6.19**（compat/0.114.0）
- 当前版本：`0.4.0`
- Steam Workshop：[LampyStar's Boss Rush](https://steamcommunity.com/sharedfiles/filedetails/?id=3851655751)（item `3851655751`）

## 规则

- 入口：主菜单 → 单人模式 → Boss Rush 卡片。
- 进阶固定 **A9**；开局金币 **+300**。
- 三幕固定密林 / 巢穴 / 荣耀，单路径循环：
  `Boss → LBR 回复点 → {?，LBR 商店，火堆}`
  - Act1/2 各 3 个循环，Act3 2 个循环。
- 最终 Boss：女王 + 实验体 + 沙漏同时登场，血量 ×0.45。
- Boss 血量：Act1/2 ×0.7，Act3 ×0.65；Act3 非最终 Boss 节点 25% 概率双 Boss，每个再 ×0.5。
- 问号房间不会随机遇怪；负面事件从事件池剔除。
- 佛珠手链、钓鱼竿、祈祷轮在本模式屏蔽。
- 涅奥三阶段：原版祝福 → 30 选 10（仅角色卡、无无色）→ 随机三先古遗物选一。
- 每个 Boss 奖励额外追加：随机稀有度卡组 + 非先古遗物。
- LBR 商店：15 张角色卡 / 6 张无色卡 / 9 个遗物 / 11 瓶药水；价格 ×0.65；删牌 120 金币且无限次。

## 已知限制

- LBR 商店仍使用原版商店场景，固定槽位为 5/2/3/3；超出的槽位会重叠，实际只能看到部分商品（约 7 卡 / 6 遗物 / 3 药水）。库存数据和价格正确，UI 待后续分页/滚动修复。
- 仅单人；多人未适配。

## 构建

```powershell
pwsh -File tools/build.ps1
pwsh -File tools/install.ps1
```

## 依赖

| 依赖 | 版本 |
| --- | --- |
| Slay the Spire 2 | 0.115.0 |
| STS2-RitsuLib | >= 0.6.19（compat 0.114.0） |

## 自动化测试

- `BOSS_RUSH_AUTOSTART=1`
- `BOSS_RUSH_DEBUG_SHOP=1`
- `BOSS_RUSH_DEBUG_BOSS=1`
- `BOSS_RUSH_DEBUG_ACT=1|2|3|all`
- `BOSS_RUSH_DEBUG_FILTERS=1`

## 文档

- [docs/DESIGN.md](docs/DESIGN.md)
- [AGENTS.md](AGENTS.md)
