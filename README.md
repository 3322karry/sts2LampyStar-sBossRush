# LampyStar's Boss Rush

《杀戮尖塔 2》(Slay the Spire 2) 的 **Boss Rush（首领连战 / boss 竞技场）** 模式模组，基于 [RitsuLib](https://github.com/BAKAOLC/STS2-RitsuLib) 开发。

- 模组 id / 程序集：`LampyStarBossRush`
- 作者：LampyStar_灯星兰
- 目标游戏：**0.115.0**
- RitsuLib：**0.6.19**（compat/0.114.0）
- 当前版本：`0.4.0-dev`（0.115.0 开发中，**尚未上传 Steam**）
- Steam Workshop 线上版本：`0.3.1`（item 3851655751）

## 0.4.0 开发内容（代码已落地）

- 涅奥改为三阶段：原版涅奥选项 → 30 选 10（仅角色卡、不含无色）→ 随机三个先古遗物选一。
- 每层循环数减一：Act1/2 各 3 轮，Act3 2 轮。
- 循环结构改为：非最终 Boss → LBR 回复点 → 并列三选一 `{?，LBR 商店，火堆}`。
- 新增事件 **LBR回复点**：回复 25% 生命，或回复 75% 生命并获得「受伤」诅咒。
- Boss 奖励额外追加：随机稀有度（普通/罕见/稀有）卡牌三选一 + 一个非先古随机遗物。
- LBR 商店：15 张角色卡、6 张无色卡、9 个遗物、11 瓶药水；价格 ×0.65；删牌固定 120 金币且无限次。
- Act3 非最终 Boss 节点 25% 概率双 Boss，双 Boss 每个再 ×0.5 血量。
- 最终 Boss 改为同时挑战女王 + 实验体 + 沙漏，血量 ×0.45。
- 地图单行节点改为之字形分布。

## 验证状态

已确认（0.115.0）：
- 模组加载：`LampyStar's Boss Rush 0.4.0 initialized`，RitsuLib 内容包 2 步注册 0 失败。
- 地图生成：Act1 `rows=13`（布局 12 行 + Boss 行），事件池过滤 Act1 `38→18`、Act2 `37→20`、Act3 `33→15`。
- 游戏可稳定进入涅奥界面。

尚未完整实机：
- 涅奥三阶段完整点击链路（30 选 10 → 先古三选一）。
- LBR 回复点、LBR 商店实际 UI（槽位扩容、价格、无限删牌）。
- Act3 双 Boss、最终三 Boss 的战斗与奖励。
- “环状排布”：当前 LBR 商店复用原版布局，环状排布尚未实现。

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

- `BOSS_RUSH_AUTOSTART=1`：主菜单直接开一局。
- `BOSS_RUSH_DEBUG_BOSS=1`：跳到当前幕第一个 Boss。
- `BOSS_RUSH_DEBUG_ACT=1|2|3|all`：进入对应幕并打印地图。
- `BOSS_RUSH_DEBUG_FILTERS=1`：打印被屏蔽遗物读数。

## 文档

- [docs/DESIGN.md](docs/DESIGN.md)
- [AGENTS.md](AGENTS.md)
