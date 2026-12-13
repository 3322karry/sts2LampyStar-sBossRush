# AGENTS.md — LampyStar's Boss Rush 项目记忆

> 新会话接手先读本文件，再读 `docs/DESIGN.md`。最后更新：2026-12-12（0.4.0-dev 0.115）。

## 1. 项目概览

- **是什么**：《杀戮尖塔 2》的 Boss Rush（首领连战 / boss 竞技场）模式模组，基于 **RitsuLib** 开发。
- **作者 / 署名**：LampyStar_灯星兰。
- **Mod id / 程序集 / pck 根目录**：`LampyStarBossRush`；pck 内路径统一 `res://LampyStarBossRush/...`。
- **目标游戏**：0.115.0（`sts2.dll` 10,914,816 B）。
- **RitsuLib**：0.6.19，引用 `compat/0.114.0`。
- **当前版本**：0.4.0（0.115.0；已发布 Steam 3851655751）。

### 路径

| 用途 | 路径 |
| --- | --- |
| 项目根 | `D:\vibeprograms\sts2LampyStarBossRush` |
| 游戏目录 | `D:\SteamLibrary\steamapps\common\Slay the Spire 2` |
| 部署目标 | `...\mods\LampyStarBossRush\{dll,json,pck}` |
| 游戏日志 | `C:\Users\yy150\AppData\Roaming\SlayTheSpire2\logs\godot.log` |
| 参考：同作者 0.114 项目 | `D:\vibeprograms\sts2MeloettaMod`、`sts2MeloettaAutoAnthony` |
| 反编译源码（0.114，完整） | `D:\vibeprograms\temp\decomp114-full` |
| RitsuLib 文档/源码缓存 | `C:\Users\yy150\.dsh\skills\sts2-ritsulib-mod\cache\ritsulib` |

## 2. 已实现规则

- 入口：主菜单 → 单人模式 → 轮播中的 **Boss Rush** 卡片（排在标准模式之后）。
- 进阶固定 **A9**；角色选择面板显示 9，开跑时 `NGame.StartNewSingleplayerRun` 前缀强制 9。
- 开局金币 **+300**（`RunState.CreateForNewRun` postfix）。
- 三幕固定 `OVERGROWTH / HIVE / GLORY`，`ActModel.CreateMap` postfix 返回 `BossRushActMap`。
- 固定单路径（`BossRushActMap.PatternFor`）：
  - Act1 `??T (B R ?? S)^4`
  - Act2 `T (? B R ?? S B)^4 R`
  - Act3 `?T (? B B R ?? S B)^3 R`
  - 最终 Boss 由 `BossMapPoint` 表示；每个循环商店前两个问号。
- 每个 Boss 节点：`ActModel.PullNextEncounter(Boss)` postfix 从 `AllBossEncounters` 随机（含 Mod Boss），并 `SetBossEncounter` 同步顶栏。
- Boss 战内所有敌方 `Creature`：`CombatState.CreateCreature` postfix 将 HP 分层缩放：Act1/2 ×0.7，Act3 ×0.65（`Math.Round(..., AwayFromZero)`，至少 1）。
- 问号：`RunManager.RollRoomTypeFor` postfix，Monster/Elite → Event（Event 被 ban 时退 Shop/Treasure）。
- 负面事件：`ActModel.GenerateRooms(RunState)` postfix 从 `RoomSet.events` 删除 `BossRushMode.BlockedEventIds` 中的事件（伤害/诅咒/最大生命损失/强制战斗/明显亏损）。
- 遗物过滤：`RelicModel.IsAllowed` / `IsAllowedAtNeow` / `get_IsAllowedInShops` postfix 屏蔽 `JUZU_BRACELET`、`FISHING_ROD`、`PRAYER_WHEEL`；奖励、涅奥、商店三处均生效。
- 涅奥：`Neow.GenerateInitialOptions` postfix 追加「从 30 张牌中选择」；`CardSelectCmd.FromSimpleGridForRewards` + `CardPileCmd.Add(..., Deck)`；0.3.1 起只用 `player.Character.CardPool`（不含无色）。
- Boss 地图节点图标：普通节点 `PointType.Boss` 在原版会抛异常，Prefix 换成 pck 内 `map_boss.tres`（红底骷髅 + 金边）。

## 3. 目录与构建

- `mod_src/` 是唯一编译目录（csproj `EnableDefaultCompileItems=false`）。
  - `ModEntry.cs`：Harmony `PatchAll` + `CreateContentPack(ModId).Apply()` + I18N + I18N LocTable bridge。
  - `Modes/BossRushMode.cs`：模式常量、seed 前缀、`IsActive`、A9/金币/倍率。
  - `Modes/BossRushActMap.cs`：固定地图布局。
  - `Modes/BossRushCardChoice.cs`：涅奥 30 选牌。
  - `Patches/`：地图、Boss 池、HP、问号、入口、A9/金币、图标、自动化测试。
- `assets/localization/ui/{eng,zhs}.json`：模组 UI 文本。
- `assets/images/map/`：Boss 图标 PNG；`tools/gen_tres.py` 生成 `.tres`（不入库）。
- `tools/`：
  - `prepare-libs.ps1`：从游戏 + RitsuLib 0.6.16 源目录生成 `libs/`。
  - `build.ps1`：`dotnet build -c Release` → `gen_tres.py` → `pack.py` → `verify.py`。
  - `pack.py`：stage `assets/` 到 `build/pck_root/LampyStarBossRush/`，生成 PCK。
  - `install.ps1`：备份并安装到游戏 `mods/`。
  - `gen_boss_icon.py`：生成 64×64 Boss 地图图标。
  - `make_workshop_image.py`：生成 512×512 Steam 工坊封面。
  - `restore-ritsulib.ps1`：回滚 2026-12-05 的 RitsuLib 升级。

## 4. 命令

```powershell
cd D:\vibeprograms\sts2LampyStarBossRush

pwsh -File tools/prepare-libs.ps1     # 首次/换游戏版本
pwsh -File tools/build.ps1            # 构建 + 资源转换 + 打包 + 校验
pwsh -File tools/install.ps1          # 先关游戏
```

## 5. 实机验证（2026-12-06）

环境：本机 0.114.0 / RitsuLib 0.6.16 `[compat branch: 0.114.0]`。

已确认：

- 模组加载：`LampyStar's Boss Rush 0.3.1 initialized (mode=boss_rush, i18n=True)`。
- 主菜单卡片：单人模式轮播出现「Boss Rush / 在专属竞技场中连续挑战首领。」，点击可进入角色选择。
- 角色选择面板显示 A9；开跑日志 `starting run: seed=BOSSRUSH-..., ascension=9`。
- 顶栏：A9 图标、金币 399（99+300）、seed `BOSSRUSH-...`。
- 涅奥额外选项出现并可打开 30 张牌网格，选择后加入牌库并结束事件；0.3.1 日志 `Neow cards generated=30 pools=CHAOS_IRONCLAD_CARD_POOL`（仅角色卡池，无无色）。
- 一层地图：涅奥 → ? → ? → 宝箱 → Boss → 火堆 → ? → ? → 商店 → ...，单路径；问号均进入事件，未遇怪。
- Boss 节点图标为红底骷髅；Boss 战斗随机抽到 `CEREMONIAL_BEAST`。
- Boss 血量日志：`CreateCreature monster=CEREMONIAL_BEAST encounter=CEREMONIAL_BEAST_BOSS/Boss active=True hp=262` → `scaled boss HP 262 -> 183`（0.7 取整）。
- 二/三层地图生成已用 `BOSS_RUSH_DEBUG_ACT=all` 日志验证（0.3.0 新序列）：
  - `map act=0 rows=24 points=Unknown,Unknown,Treasure,(Boss,RestSite,Unknown,Unknown,Shop)×4`
  - `map act=1 rows=31 points=Treasure,(Unknown,Boss,RestSite,Unknown,Unknown,Shop,Boss)×4,RestSite`
  - `map act=2 rows=28 points=Unknown,Treasure,(Unknown,Boss,Boss,RestSite,Unknown,Unknown,Shop,Boss)×3,RestSite`
- 事件过滤日志：act1 `37 -> 18`、act2 `36 -> 20`、act3 `32 -> 15`（负事件剔除后剩余）。
- 遗物过滤 debug 读数：`JUZU_BRACELET allowed=False shops=False`、`FISHING_ROD allowed=False shops=False`、`PRAYER_WHEEL allowed=False shops=False`。
- Act3 Boss 血量：`scaled boss HP act=3 535 x 0.65 -> 348`。

尚未逐层实机：

- 二层 / 三层完整走通（先古、宝箱、商店、Boss 战斗与幕间过渡）。
- 多个不同 Boss 节点连续抽取、Boss 多阶段/召唤物缩放。
- 30 选牌在非铁甲战士/Mod 角色下的卡池表现。
- 存档继续（mid-run save/load）。
- 多人模式（当前只支持单人）。

## 6. 已知问题 / 注意

- 本机 BaseLib/StS2ZhFont 在古先名条动画上抛 `NullReferenceException`（`AncientSourceLabel.AddAfterSettled`），与本模组无关，不阻断流程。
- 启动日志里 `res://images/ui/run_history/eternatus_boss.png` 缺失来自既有 CalyrexMod。
- `GameMode` 在 0.114 没有 `Custom`：本模组用 `GameMode.Standard` + `isCustomGame=true` + `BOSSRUSH-` seed 前缀标记。
- 角色选择面板的 A9 显示是在 `InitializeSingleplayer` postfix 里设置的；若后续版本 UI 初始化顺序变化，需要复核。
- Boss 地图节点使用自定义 `map_boss.tres`；`assets/**/*.tres` 是生成物，不入库，构建时由 `gen_tres.py` 生成。
- 负面事件清单是人工维护的 `BossRushMode.BlockedEventIds`，按「伤害/诅咒/最大生命损失/强制战斗/明显亏损」归类；如果用户认为某个事件不该算负面，删掉对应 id 即可。
- “对特定小怪生效的遗物”当前落实为 `FISHING_ROD`（普通战斗升级）与 `PRAYER_WHEEL`（普通敌人额外奖励），另加 `JUZU_BRACELET`；若用户指其他遗物，改 `BlockedRelicIds`。
- 自动化测试环境变量：`BOSS_RUSH_AUTOSTART=1`（主菜单直接开一局，不保存）、`BOSS_RUSH_DEBUG_BOSS=1`（跳到当前幕第一个 Boss 节点）、`BOSS_RUSH_DEBUG_ACT=1|2|3|all`（依次进入二/三层并打印地图序列）、`BOSS_RUSH_DEBUG_FILTERS=1`（打印被屏蔽遗物的 IsAllowed/商店读数）。正常游玩不会触发。

## 7. 下一步

1. 实机走通二、三层，确认每条序列的房间数与先古/宝箱位置。
2. 验证多阶段 Boss（如 Eternatus/Mod Boss）每个形态都按当前幕倍率缩放（Act1/2 ×0.7，Act3 ×0.65）。
3. 处理 Boss 节点重复抽取（是否允许同一 Boss 连续出现，需求未指定）。
4. 评估存档继续、多人模式、Boss 难度曲线。
5. 可选：把 Boss 节点图标按当前幕 Boss 换成专属头像。

## 8. 绝对不要做

- 不要改 `res://LampyStarBossRush/...` 前缀。
- 不要把游戏安装目录 DLL / `libs/` / `dist/` / `build/` 提交进仓库。
- 不要在没有备份的情况下覆盖游戏 `mods/STS2-RitsuLib`。
- 不要在 `ModEntry` 里吞掉注册异常；保留 `Log.Error` 并 rethrow。
- 不要给未注册模型使用与已有模型重名的类名（`DuplicateModelException` 会启动失败）。
- 不要删除 `BossRushMode.SeedPrefix` 或改变其格式；它同时是存档模式标记。

## 9. Steam Workshop 发布记录

- 条目：**3851655751** `LampyStar's Boss Rush`，public，2026-12-06 首发 v0.3.1。
- URL：https://steamcommunity.com/sharedfiles/filedetails/?id=3851655751
- 上传工作区：`D:\vibeprograms\ModUploader-win-x64\LampyStarBossRush`（`mod_id.txt` = 3851655751）。
- 内容：dll 39,424 B + json 413 B + pck 123,180 B = 163,017 B；封面 512×512（`build/workshop-image.png`）。
- 工坊 tags：`Bosses`、`Events`；`dependencies` 字段为空。模组 manifest 已声明 `STS2-RitsuLib` >= 0.6.16，游戏加载器会校验。
- **已知**：尝试把工坊依赖写成非空数组（数字或字符串）都会触发上传器配置解析失败；只更新依赖的二次上传遇到 `k_EResultFail`（Steam 上传会话问题，原条目未损坏）。若必须在工坊页面显示依赖，建议在 Steam 网页手动添加，或重启 Steam 后重试。
- 后续发版：更新 `content/` 三件套和 `workshop.json` 的 `changeNote`，运行 `ModUploader.exe upload -w <workspace>`。

## 10. 0.4.0-dev（0.115.0 / RitsuLib 0.6.19）

- **目标升级**：csproj 指向 `libs/game/0.115.0` + `libs/ritsu-0.115.0`（compat 0.114.0）；manifest `min_game_version=0.115.0`、RitsuLib >= 0.6.19。
- **代码落地**：
  - 涅奥三阶段（原版选项 → 30 选 10 无无色 → 随机三先古遗物）：`BossRushNeowPatch` + `BossRushNeowFlow` + `BossRushCardChoice`。
  - LBR 回复点事件 `LbrRestSite`，以及固定坐标 `PullNextEvent` 强制。
  - 地图改为 `BossRushLayout` 驱动：Act1/2 3 轮、Act3 2 轮；非最终 Boss → LBR 回复点 → 并列 `{?，LBR 商店，火堆}`；单行之字形。
  - 最终 Boss：`FinalTripleBossEncounter`（Queen + TestSubject + Aeonglass），HP ×0.45。
  - Act3 非最终 Boss 25% 双 Boss：`BossRushDoubleBossPatch`，每个额外 ×0.5 HP。
  - Boss 额外奖励：`RewardsSet.WithRewardsFromRoom` postfix，追加随机稀有度卡组 + 非先古遗物。
  - LBR 商店：`LbrShopInventory`（15 角色卡/6 无色/9 遗物/11 药水）、价格 ×0.65、删牌 120 且无限；`LbrShopUiCapacityPatch` 复制原版槽位。
- **已实机**：0.115.0 加载 0.4.0；内容包 2 步注册；地图 Act1 rows=13；事件过滤 act1 38→18 / act2 37→20 / act3 33→15；稳定进入涅奥界面。
- **未实机/待办**：
  - 涅奥三阶段完整点击链路（30 选 10 → 先古三选一）未走通。
  - LBR 商店槽位扩容/价格/无限删牌未打开验证；“环状排布”尚未实现（当前沿用原版布局）。
  - Act3 双 Boss、最终三 Boss 战斗与奖励未测。
- **已知噪声**：`FinalTripleBossEncounter` 的 `run_history` 图标资源缺失，日志报错但不阻断；可后续补自定义图标。
- **发布状态**：0.4.0-dev 仅本机安装，**未上传 Steam**；线上仍为 0.3.1（3851655751）。

## 11. LBR 商店 MCP 实机验证（2026-12-12）

- 启动方式：`BOSS_RUSH_AUTOSTART=1` + `BOSS_RUSH_DEBUG_SHOP=1`（debug 跳到 Act1 LBR 商店坐标），MCP REST 返回 `state_type=shop`。
- 库存计数（MCP）：`card=21`（15 角色 + 6 无色）、`relic=9`、`potion=11`、`card_removal=1 price=120 is_stocked=true`。
- 价格：卡牌示例 33/48/50/51/25/56/116，符合 ×0.65 后的区间；删牌固定 120。
- 截图：`docs/lbr-shop-0.4.0.png`。
- **UI 发现**：原版商店场景只有 5/2/3/3 个槽位，复制出的额外槽位与原件重叠，截图只显示 7 张卡 / 6 个遗物 / 3 瓶药水；库存数据本身完整。**环状排布尚未实现**。
- 下一步：在 `LbrShopUiCapacityPatch` 后按环形/网格重排所有槽位（或自建商店场景），再补截图验证全部 21/9/11。

## 12. LBR 商店环状排布尝试与边界（2026-12-12）

- 实现：`LbrShopUiPatch` 在 Initialize 后把槽位按同心双环排列（外环 21 张卡 scale 0.52、内环 9 遗物 + 11 药水 + 删牌 scale 0.44），日志 `arranged LBR shop ring: cards=21, relics=9, potions=11, removal=1`。
- 截图：`docs/lbr-shop-ring-0.4.0.png`。
- **边界/失败现象**：价格标签、遗物和药水图标进入环位，但卡牌牌面视觉没有跟随槽位移动，截图只剩一圈价格标签。原因是 `NMerchantCard` 的 `NCard` 视觉层由独立节点/全局锚点承载，直接移动/缩放 `NMerchantSlot` 不会同步卡面。
- 尺寸边界：1392×787 内单个可读环最多约 12–16 张 150×210 卡；42 个选项若全部同环且保持可读尺寸放不下，必须缩小到不可读或改用多环/分页/自建场景。
- 结论：环状排布的**数据位置**已生效，但**视觉层**不可用；不能作为可交付 UI。下一步应自建 LBR 商店场景（或重锚定 `NCard` 视觉后按环摆放），并做分页/轮转，避免一次显示 42 个。

## 14. 0.4.0 正式发布（2026-12-13）

- Steam Workshop 条目 **3851655751** 已更新到 0.4.0：public，file_size 183,709 B，tags `Bosses,Events`。
- 发布内容：0.115.0 + RitsuLib 0.6.19；单 LBR 商店、并列 `{?，LBR 商店，火堆}` 地图；涅奥三阶段；LBR 回复点；Boss 额外奖励；Act3 双 Boss；最终三 Boss。
- 已移除 4 商人 / 4 商店方案。
- **已知**：LBR 商店沿用原版场景，超出 5/2/3/3 的槽位重叠，实际只显示约 7 卡 / 6 遗物 / 3 药水；库存/价格/删牌数据正确，UI 待分页修复。

## 15. GitHub 发布（2026-12-13）

- 仓库：https://github.com/3322karry/sts2LampyStar-sBossRush
- 分支 `main` 已推送（merge commit `5b7ef0f`，包含远端 LICENSE）；tag `v0.4.0` 已推送。
- Release `480136755`：https://github.com/3322karry/sts2LampyStar-sBossRush/releases/tag/v0.4.0
  - 资产：`LampyStarBossRush.dll` 58,880 B、`LampyStarBossRush.json` 413 B、`LampyStarBossRush.pck` 124,416 B。
- 远端初始 commit 只有 LICENSE；通过 `--allow-unrelated-histories` 合并，未覆盖远端文件。
