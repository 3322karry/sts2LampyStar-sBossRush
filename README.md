# LampyStar's Boss Rush

《杀戮尖塔 2》(Slay the Spire 2) 的 **Boss Rush（首领连战 / boss 竞技场）** 模式模组，基于 [RitsuLib](https://github.com/BAKAOLC/STS2-RitsuLib) 开发。

- 模组 id / 程序集：`LampyStarBossRush`
- 作者：LampyStar_灯星兰
- 目标游戏：**0.114.0**
- RitsuLib：**0.6.16**（`compat/0.114.0`）
- 当前版本：`0.3.1`
- Steam Workshop：[LampyStar's Boss Rush](https://steamcommunity.com/sharedfiles/filedetails/?id=3851655751)（item `3851655751`）

## 模式规则（已实现）

- 入口：主菜单 → **单人模式** → 轮播中的 **Boss Rush** 卡片 → 选角色出发。
- 进阶固定为 **A9**（角色选择面板会显示 9；实际开跑也强制 9）。
- 开局金币 **+300**。
- 三幕固定为 **密林 / 巢穴 / 荣耀**，地图只有一条路径：
  - 一层：涅奥 - 问号 - 问号 - 宝箱 -（Boss - 火堆 - 问号 - 问号 - 商店）×4 - Boss
  - 二层：先古 - 宝箱 -（问号 - Boss - 火堆 - 问号 - 问号 - 商店 - Boss）×4 - 火堆 - Boss
  - 三层：先古 - 问号 - 宝箱 -（问号 - Boss - Boss - 火堆 - 问号 - 问号 - 商店 - Boss）×3 - 火堆 - Boss
- 所有 **Boss 战内的敌方生物**（含多阶段/召唤物）生命值：一、二层 **×0.7**，三层 **×0.65**。
- 每个 Boss 节点从**当前幕的全部 Boss 池**随机抽取（含 RitsuLib Mod Boss）。
- 问号房间**不会随机遇怪**：原本会 roll 到普通/精英战斗时改为事件；同时从事件池剔除负面事件（伤害/诅咒/最大生命损失/强制战斗/明显亏损）。
- 屏蔽 **佛珠手链**（问号已不会遇怪，失去意义）与只在普通小怪战斗中生效的 **钓鱼竿 / 祈祷轮**；奖励、涅奥选项、商店三处都过滤。
- 涅奥额外提供一个选项：**从 30 张牌中选择任意张加入牌库**（仅角色卡池，不含无色卡）。

## 当前状态

已完成首版可玩闭环，并在本机 0.114.0 实机验证：

- 菜单卡片、角色选择、A9、开局金币、涅奥额外选项、固定地图、问号事件、Boss 随机池、Boss 血量倍率。
- 地图已扩展到每层循环商店前两个问号；三层 Boss 血量倍率 0.65 已实测（535 -> 348）。
- 佛珠手链 / 钓鱼竿 / 祈祷轮在奖励、涅奥、商店三处均被过滤（debug 读数 `allowed=False shops=False`）。
- 一层地图与问号事件已走通；Boss 血量实测 Act1 `262 -> 183`（0.7）、Act3 `535 -> 348`（0.65）。
- 二、三层地图序列已用日志核对，但尚未逐层完整游玩。

已知非本模组问题：本机 BaseLib/StS2ZhFont 在古先名条动画上会抛 `NullReferenceException`（不阻断本模组流程）；启动日志里的 `eternatus_boss.png` 缺失来自既有 CalyrexMod。

## 目录

```text
mod_src/
  ModEntry.cs                 # 入口：Harmony + content pack + I18N
  ModInfo.cs                  # ModId / 名称 / 版本
  Modes/                      # 模式常量、固定地图、涅奥选牌
  Patches/                    # 地图、Boss 池、血量、问号、入口、A9/金币
assets/
  localization/ui/            # 中英文 UI 文本
  images/map/                 # Boss 地图节点图标（png -> tres）
tools/
  build.ps1                   # 构建 + gen_tres + 打包 + 校验
  pack.py / verify.py
  install.ps1
  gen_boss_icon.py / gen_tres.py
  restore-ritsulib.ps1        # 回滚 2026-12-05 的 RitsuLib 升级
docs/DESIGN.md
```

## 构建与安装

```powershell
# 首次：从本机游戏与 RitsuLib 0.6.16 目录准备引用程序集
pwsh -File tools/prepare-libs.ps1

# 构建 + 资源转换 + 打包 + 离线校验
pwsh -File tools/build.ps1

# 安装到本机游戏 mods（游戏需先关闭）
pwsh -File tools/install.ps1
```

单独命令：

```powershell
dotnet build LampyStarBossRush.csproj -c Release
python -X utf8 tools/gen_tres.py
python -X utf8 tools/pack.py
python -X utf8 tools/verify.py
```

## 依赖

| 依赖 | 版本 | 说明 |
| --- | --- | --- |
| Slay the Spire 2 | 0.114.0 | 引用 `sts2.dll` / `0Harmony.dll` / `GodotSharp.dll` / `SmartFormat.dll` |
| STS2-RitsuLib | >= 0.6.16 | 运行时必须包含 `compat/0.114.0` |

## 自动化测试

设置环境变量后启动游戏：

- `BOSS_RUSH_AUTOSTART=1`：从主菜单直接用铁甲战士开一局 Boss Rush（不保存），用于无人值守回归。
- `BOSS_RUSH_DEBUG_BOSS=1`：配合 autostart，开跑后直接跳到当前幕第一个 Boss 节点，验证 Boss 池/血量。
- `BOSS_RUSH_DEBUG_ACT=all`：配合 autostart，依次进入二、三层并打印地图序列，验证固定地图。
- `BOSS_RUSH_DEBUG_FILTERS=1`：打印被屏蔽遗物的 `IsAllowed` / 商店可用读数。

正常游玩不会触发这些分支。

## Steam Workshop

已发布：[LampyStar's Boss Rush](https://steamcommunity.com/sharedfiles/filedetails/?id=3851655751)（item `3851655751`，public）。

- 上传工作区：`D:\vibeprograms\ModUploader-win-x64\LampyStarBossRush`
- 内容：`LampyStarBossRush.dll / .json / .pck`（163,017 B），封面 `image.png`。
- 工坊 manifest 的 RitsuLib 依赖由模组 manifest 的 `dependencies` 保证；工坊依赖字段当前为空（上传器对非空数组解析失败，条目不依赖该字段加载）。

## 文档

- [docs/DESIGN.md](docs/DESIGN.md)：实现方式、接入点与已知限制。
- [AGENTS.md](AGENTS.md)：给后续 AI / 人类协作者的项目记忆与命令速查。
