# Boss Rush 模式设计（0.2.0 实现）

> 目标游戏：0.114.0；框架：RitsuLib 0.6.16。
> 本文记录**已实现**的接入方式与约束，不再是最初的待确认草案。

## 1. 模式规则

- 入口：主菜单 → 单人模式 → 轮播中的 **Boss Rush** 卡片。
- 进阶固定 **A9**；开局金币 **+300**。
- 三幕固定为密林 / 巢穴 / 荣耀，每幕只有一条路径：
  - Act1：涅奥 → ? → ? → 宝箱 →（Boss → 火堆 → ? → ? → 商店）×4 → Boss
  - Act2：先古 → 宝箱 →（? → Boss → 火堆 → ? → ? → 商店 → Boss）×4 → 火堆 → Boss
  - Act3：先古 → ? → 宝箱 →（? → Boss → Boss → 火堆 → ? → ? → 商店 → Boss）×3 → 火堆 → Boss
- 所有 Boss 战内敌方生物 HP：一、二层 ×0.7，三层 ×0.65（含多阶段/召唤物）。
- Boss 节点从当前幕的全部 Boss 池随机抽取（含 Mod Boss）。
- ? 房间不会随机遇怪；同时从事件池剔除负面事件（伤害/诅咒/最大生命损失/强制战斗/明显亏损）。
- 屏蔽佛珠手链（? 不再遇怪，失去意义）与只在普通小怪战斗生效的钓鱼竿 / 祈祷轮。
- 涅奥额外选项：30 张牌中自选任意张加入牌库。

## 2. 关键 API 结论（0.114）

### 2.1 GameMode 没有 Custom

0.114 的 `GameMode` 只有 `None / Standard / Daily / Dread / Blitz`。自定义跑局实际是
`GameMode.Standard` + `isCustomGame: true`。

本模组用 `GameMode.Standard` + `isCustomGame=true`，并用 **seed 前缀 `BOSSRUSH-`** 作为跨存档的模式标记。
`RunState.Rng.StringSeed` 会随存档保存，读档后仍能识别。

### 2.2 跑局入口

- 主菜单卡片：`NSingleplayerSubmenu._Ready` postfix 复制 `%StandardButton`，插入 `%ButtonContainer` 的标准模式之后。
- 点击卡片：设置 `BossRushMode.PendingCharacterSelect`，反射调用 `OpenCharacterSelect`。
- 角色选择：`InitializeSingleplayer` postfix 标记该界面（`ConditionalWeakTable`）并把 `NAscensionPanel` 设为 9。
- 出发：`BeginRun` prefix 写入 `BOSSRUSH-` seed、替换成三幕默认 Act；`NGame.StartNewSingleplayerRun` prefix 强制 `GameMode.Standard`、`isCustomGame=true`、A9、空 modifier。

### 2.3 固定地图

`ActModel.CreateMap` 是非虚方法，用 Harmony postfix 替换 `__result` 为 `BossRushActMap`。

- `BossRushActMap : ActMap`，3 列、单列路径；每行一个点，行 0 为 Ancient，行 N+1 为 Boss。
- 三幕序列（每个循环商店前两个问号）：
  - Act1 `??T (B R ?? S)^4`
  - Act2 `T (? B R ?? S B)^4 R`
  - Act3 `?T (? B B R ?? S B)^3 R`
- 普通 Boss 节点使用 `MapPointType.Boss`；最终 Boss 用 `BossMapPoint`。
- 原版 `NNormalMapPoint.IconName` 遇到 `Boss` 会抛 `ArgumentOutOfRangeException`，因此用 Prefix 换成
  `"map_boss"`；`IconPath` / `OutlinePath` 再 Prefix 到 pck 内 `res://LampyStarBossRush/images/map/map_boss.tres`。
- 地图保存：`SerializableActMap` 会保存点、父子关系、boss/start；读档走 `SavedActMap`，不需要重新生成。

### 2.4 Boss 池

`ActModel.PullNextEncounter(RoomType.Boss)` postfix：

- `AllBossEncounters` 是 Act 的 `AllEncounters` 中 `RoomType == Boss` 的子集；RitsuLib 注册到该 Act 的 Mod Boss 会自动进入。
- 用 `RunState.Rng.UpFront.NextItem` 抽取；调用 `SetBossEncounter` 同步顶栏 Boss 图标。
- 当前允许同一 Boss 连续出现；需求未指定是否要避免重复。

### 2.5 Boss 血量

`CombatState.CreateCreature` postfix：

- 条件：模式 active + `Encounter.RoomType == RoomType.Boss` + 新 Creature 是敌人。
- 在 `SetUniqueMonsterHpValue` / `ScaleMonsterHpForMultiplayer` 之后执行，
  `MaxHp = round(MaxHp * BossHpMultiplierForAct(CurrentActIndex))`，`CurrentHp = MaxHp`；
  一、二层 0.7，三层 0.65；多阶段新生成的 Creature 同样缩放。

### 2.6 问号不遇怪

`RunManager.RollRoomTypeFor` postfix：`MapPointType.Unknown` 且结果为 `Monster/Elite` 时改为
`Event`（Event 被 blacklist 时退 Shop/Treasure）。这是对随机结果的兜底，不是替换整个 Unknown 逻辑。

### 2.7 涅奥 30 选牌

`Neow.GenerateInitialOptions` postfix 追加 `EventOption`（LocString 来自模组 I18N 虚拟表）。

回调：
1. `CardCreationOptions.ForNonCombatWithUniformOdds([角色卡池])`（0.3.1 起不含无色卡）
2. `CardFactory.CreateForReward(player, 30, options)`
3. `CardSelectCmd.FromSimpleGridForRewards(new BlockingPlayerChoiceContext(), cards, player, prefs)`
   - `CardSelectorPrefs(prompt, 0, 30) { Cancelable = true }`，支持任意张。
4. 对每张选中牌 `CardPileCmd.Add(card, PileType.Deck)`。
5. 反射调用 `EventModel.SetEventFinished(LocString)` 结束涅奥。

### 2.8 遗物过滤

`RelicModel.IsAllowed` / `IsAllowedAtNeow` / `get_IsAllowedInShops` postfix：
Boss Rush 下把 `JUZU_BRACELET`、`FISHING_ROD`、`PRAYER_WHEEL` 判为不可用。
覆盖奖励抓取、涅奥选项、商店库存三处；名单在 `BossRushMode.BlockedRelicIds`。

### 2.9 负面事件过滤

`ActModel.GenerateRooms(RunState)` postfix 直接裁剪 `RoomSet.events`：
删除 `BossRushMode.BlockedEventIds` 中的事件（伤害/诅咒/最大生命损失/强制战斗/明显亏损）。
剩余事件通过 `EnsureNextEventIsValid` / `PullNextEvent` 正常抽取；事件不足时原版允许重复。

## 3. 文件映射

| 文件 | 作用 |
| --- | --- |
| `Modes/BossRushMode.cs` | 常量、seed 前缀、A9/金币/倍率、`IsActive` |
| `Modes/BossRushActMap.cs` | 三幕固定序列与单路径 MapPoint |
| `Modes/BossRushCardChoice.cs` | 30 选牌 |
| `Patches/BossRushMapPatch.cs` | 替换 ActMap |
| `Patches/BossRushBossPoolPatch.cs` | Boss 池随机 |
| `Patches/BossRushBossHpPatch.cs` | Boss HP 分层 ×0.7 / 三层 ×0.65 |
| `Patches/BossRushUnknownRoomPatch.cs` | ? 不遇怪 |
| `Patches/BossRushEventFilterPatch.cs` | 从事件池剔除负面事件 |
| `Patches/BossRushRelicFilterPatch.cs` | 屏蔽佛珠/钓鱼竿/祈祷轮 |
| `Patches/BossRushNeowPatch.cs` | 涅奥额外选项 |
| `Patches/BossRushRunStartPatch.cs` | 强制 A9 / 三幕 / 自定义标记 |
| `Patches/BossRushStartingGoldPatch.cs` | +300 金币 |
| `Patches/BossRushCharacterSelectPatch.cs` | 入口标记与 A9 面板 |
| `Patches/BossRushMenuPatch.cs` | 主菜单卡片 |
| `Patches/BossRushMapIconPatch.cs` | Boss 地图图标 |
| `Patches/BossRushAutoStartPatch.cs` | 无人值守测试入口（env） |

## 4. 已知限制

- 二层/三层完整走通尚未实机；但 `BOSS_RUSH_DEBUG_ACT=all` 已打印三幕地图生成结果（含新增问号），房间序列与需求一致。
- 负面事件清单是人工维护的保守列表；判定口径为「会造成伤害/诅咒/最大生命损失/强制战斗/明显亏损」。
- “对特定小怪生效的遗物”当前落实为钓鱼竿（普通战斗升级）与祈祷轮（普通敌人额外奖励）；若指其他遗物，改 `BlockedRelicIds`。
- 同一幕内 Boss 可重复；若需要“不重复/全局唯一”需再加每幕已用集合。
- Boss 地图节点统一用骷髅图标，不显示具体 Boss 头像。
- 仅单人；多人 lobby 未适配。
- Neow 30 选牌使用角色卡池（0.3.1 起不含无色卡池）；Mod 角色的卡池通过 `player.Character.CardPool` 自动适配。
- `RunState.Rng.UpFront` 被 Boss 抽取消耗，可能与原版“预留随机数”语义有细微差异；不影响可玩性。

## 5. 测试入口

- `BOSS_RUSH_AUTOSTART=1`：主菜单直接用铁甲战士开一局（不保存）。
- `BOSS_RUSH_DEBUG_BOSS=1`：开跑后跳到当前幕第一个 Boss 节点，快速验证 Boss 池/血量。
- `BOSS_RUSH_DEBUG_ACT=all`：开跑后依次进入二、三层，日志输出每幕地图点序列。
- `BOSS_RUSH_DEBUG_FILTERS=1`：打印被屏蔽遗物的 `IsAllowed` / 商店可用读数。
