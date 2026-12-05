# LampyStar's Boss Rush

《杀戮尖塔 2》(Slay the Spire 2) 的 **Boss Rush（首领连战）** 模式模组，基于 [RitsuLib](https://github.com/BAKAOLC/STS2-RitsuLib) 开发。

- 模组 id / 程序集：`LampyStarBossRush`
- 作者：LampyStar_灯星兰
- 目标游戏：**0.114.0**
- RitsuLib：**0.6.16**（`compat/0.114.0`）
- 当前版本：`0.1.0`（项目骨架，模式内容待需求确认）

## 当前状态

已完成项目初始化与可加载骨架：

- `[ModInitializer]` 入口、Harmony 初始化、RitsuLib content pack（当前 0 个注册步骤）。
- 模组自有 I18N（`res://LampyStarBossRush/localization/ui/{eng,zhs}.json`），启动时自检并写日志。
- DLL + manifest + PCK 的构建、校验、安装工具链。
- 已在本机 0.114.0 实机验证加载（见 `AGENTS.md` 的验证记录）。

Boss Rush 的 Act、Encounter、模式入口 UI、奖励与存档逻辑尚未实现，等需求细化后接入。

## 目录

```text
mod_src/                 # 唯一参与编译的源码
  ModEntry.cs            # 入口：Harmony + content pack + I18N
  ModInfo.cs             # ModId / 名称 / 版本
  Modes/BossRushMode.cs  # 模式稳定 id 与本地化 key
assets/localization/ui/  # 模组 UI 文本（eng/zhs）
tools/                   # build / pack / verify / install
docs/DESIGN.md           # 模式接入点、技术约束、待确认需求
libs/                    # 游戏与 RitsuLib 引用程序集（不入库）
```

## 构建与安装

```powershell
# 首次：从本机游戏与 RitsuLib 0.6.16 目录准备引用程序集
pwsh -File tools/prepare-libs.ps1

# 构建 + 打包 + 离线校验
pwsh -File tools/build.ps1

# 安装到本机游戏 mods（游戏需先关闭）
pwsh -File tools/install.ps1
```

单独命令：

```powershell
dotnet build LampyStarBossRush.csproj -c Release
python -X utf8 tools/pack.py
python -X utf8 tools/verify.py
```

## 依赖

| 依赖 | 版本 | 说明 |
| --- | --- | --- |
| Slay the Spire 2 | 0.114.0 | 引用 `sts2.dll` / `0Harmony.dll` / `GodotSharp.dll` / `SmartFormat.dll` |
| STS2-RitsuLib | >= 0.6.16 | 运行时必须包含 `compat/0.114.0` |

## 文档

- [docs/DESIGN.md](docs/DESIGN.md)：Boss Rush 模式的接入方案与待确认需求。
- [AGENTS.md](AGENTS.md)：给后续 AI / 人类协作者的项目记忆与命令速查。
