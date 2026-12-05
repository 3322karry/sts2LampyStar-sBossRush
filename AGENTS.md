# AGENTS.md — LampyStar's Boss Rush 项目记忆

> 新会话接手先读本文件，再读 `docs/DESIGN.md`。最后更新：2026-12-05（项目初始化）。

## 1. 项目概览

- **是什么**：《杀戮尖塔 2》的 Boss Rush（首领连战 / boss 竞技场）模式模组，基于 **RitsuLib** 开发。
- **作者 / 署名**：LampyStar_灯星兰。
- **Mod id / 程序集 / pck 根目录**：`LampyStarBossRush`；pck 内路径统一 `res://LampyStarBossRush/...`。
- **目标游戏**：0.114.0（`sts2.dll` 10,700,288 B）。
- **RitsuLib**：0.6.16，引用 `compat/0.114.0`。
- **当前版本**：0.1.0（骨架；Boss Rush 玩法尚未实现，需求待用户细化）。

### 路径

| 用途 | 路径 |
| --- | --- |
| 项目根 | `D:\vibeprograms\sts2LampyStarBossRush` |
| 游戏目录 | `D:\SteamLibrary\steamapps\common\Slay the Spire 2` |
| 部署目标 | `...\mods\LampyStarBossRush\{dll,json,pck}` |
| 游戏日志 | `C:\Users\yy150\AppData\Roaming\SlayTheSpire2\logs\godot.log` |
| 参考：同作者 0.114 项目 | `D:\vibeprograms\sts2MeloettaMod`、`sts2MeloettaAutoAnthony` |
| 反编译源码（0.107，仅参考） | `D:\vibeprograms\sts2CalyrexMod\decompiled` |
| RitsuLib 文档/源码缓存 | `C:\Users\yy150\.dsh\skills\sts2-ritsulib-mod\cache\ritsulib` |

## 2. 目录与构建

- `mod_src/` 是唯一编译目录（csproj `EnableDefaultCompileItems=false`）。
  - `ModEntry.cs`：Harmony `PatchAll` + `RitsuLibFramework.CreateContentPack(ModId).Apply()` + I18N。
  - `ModInfo.cs`：身份常量。
  - `Modes/BossRushMode.cs`：模式 id、标题/描述本地化 key。
- `assets/`：pck 资源。当前只有 `localization/ui/{eng,zhs}.json`。
- `tools/`：
  - `prepare-libs.ps1`：从游戏目录 + RitsuLib 0.6.16 源目录生成 `libs/`。
  - `build.ps1`：`dotnet build -c Release` → `pack.py` → `verify.py`。
  - `pack.py`：stage `assets/` 到 `build/pck_root/LampyStarBossRush/`，生成 PCK，输出 `dist/LampyStarBossRush/`。
  - `install.ps1`：备份并复制 `dist/` 到游戏 `mods/LampyStarBossRush/`。
- `libs/` 与 `dist/`、`bin/`、`obj/` 均不入库。

## 3. 命令

```powershell
cd D:\vibeprograms\sts2LampyStarBossRush

pwsh -File tools/prepare-libs.ps1     # 首次/换游戏版本
pwsh -File tools/build.ps1            # 构建 + 打包 + 校验
dotnet build LampyStarBossRush.csproj -c Release
python -X utf8 tools/pack.py
python -X utf8 tools/verify.py
pwsh -File tools/install.ps1          # 先关游戏
```

## 4. 已确认的技术事实

- **`GameMode` 枚举是固定的**：`None / Standard / Daily / Custom`（0.107 反编译源码；0.114 目标同）。
  不能干净地给枚举加新值。专属模式应复用 `GameMode.Custom` 语义，在外层 UI/存档标记上区分 Boss Rush。
- 单机跑局入口：`NGame.Instance.StartNewSingleplayerRun(character, shouldSave, acts, modifiers, seed, gameMode, ascensionLevel, dailyTime)`。
  Boss Rush 可通过“自定义 Act 列表 + 0 个原版 modifier”构造，`GameMode.Custom`。
- 主菜单单人入口：`NSingleplayerSubmenu`；模式按钮的推荐注入点是该菜单（Harmony postfix）或直接在角色选择后分流。
- RitsuLib 提供 `ModActTemplate`、`ModEncounterTemplate`、`ModMonsterTemplate`、`ModModifierTemplate`，以及
  `.Act<T>()` / `.ActEncounter<TAct,TEncounter>()` 等 content pack 注册 API。
- 模组 I18N 通过 `RitsuLibFramework.CreateModLocalization(modId, instanceName, pckFolders: [...])` 读取 pck 内 JSON；
  当前实例名 `ui`，目录 `res://LampyStarBossRush/localization/ui`。
- RitsuLib content pack 的 Entry 使用 `StringHelper.Slugify` 规则；类型名与本地化 key 必须严格对应。
- **裸 PNG 不能从 mod pck 直接加载**（没有 `.import`）；将来美术资源一律先转 `.tres`（参考 MeloettaMod 的 `tools/gen_tres.py`）。

## 5. 已做验证（2026-12-05 23:48）

- 构建：`dotnet build -c Release` → 0 警告 / 0 错误；`LampyStarBossRush.dll` 11,776 B。
- 打包：`LampyStarBossRush.pck` 536 B，内含
  `res://LampyStarBossRush/localization/ui/{eng,zhs}.json`；`tools/verify.py` 全过。
- 实机（本机 0.114.0 / RitsuLib 0.6.16 `[compat branch: 0.114.0]`）：
  - `[LampyStarBossRush] LampyStar's Boss Rush 0.1.0 initialized (mode=boss_rush, i18n=True, title="Boss Rush")`
  - `[LampyStarBossRush] [ContentPack] Applied 0 deferred registration step(s); 0 failed.`
  - `Finished mod initialization for 'LampyStar's Boss Rush'`、`Loaded 41 mods`、`Time to main menu`。
- **环境修复**：本机 `mods/STS2-RitsuLib` 原为 0.6.12，与工坊 0.6.16 重复且导致 PikaMod / WineFox /
  CharacterModIsolation / RandomSpire 等 mod 依赖检查失败（日志 `you have v0.6.12`）。
  已备份原目录到 `D:\vibeprograms\temp\mods-hold\STS2-RitsuLib-0.6.12-backup-20261205-234614`，
  并用工坊 0.6.16 覆盖；回滚脚本 `tools/restore-ritsulib.ps1`。
- 本次启动到主菜单后进程退出；日志尾部是既有 mod 的
  `eternatus_boss_outline.png` 缺失与 Godot `Invalid Task ID`，与本模组无关（本模组 0 内容注册）。
  首次正式实机测试时若仍复现，再单独排查。

## 6. 下一步（等需求）

1. 明确 Boss Rush 规则：Boss 数量/顺序、战斗间奖励与恢复、失败条件、是否爬塔式推进。
2. 决定模式入口：主菜单独立按钮 / 自定义模式 modifier / 两者都有。
3. 实现 `BossRushAct` + Boss 遭遇复用（优先复用原版 Boss 遭遇，而不是新做怪物）。
4. 存档/继续、角色选择、Ascension 与多人适配。
5. UI 文案与难度曲线。

## 7. 绝对不要做

- 不要改 `res://LampyStarBossRush/...` 前缀。
- 不要把游戏安装目录里的 DLL 提交进仓库；`libs/` 已被 `.gitignore`。
- 不要在没有备份的情况下覆盖游戏 `mods/STS2-RitsuLib`（2026-12-05 已从 0.6.12 升级到 0.6.16，备份与回滚脚本见 §5）。
- 不要在 `ModEntry` 里吞掉注册异常；保留 `Log.Error` 并 rethrow。
- 不要给未注册的 Token/模型使用与已有模型重名的类名（会 `DuplicateModelException` 导致启动失败）。
