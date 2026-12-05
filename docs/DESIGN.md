# Boss Rush 模式设计（初稿）

> 状态：项目初始化阶段的接入点调研，玩法细节等需求确认。
> 目标游戏：0.114.0；框架：RitsuLib 0.6.16。

## 1. 目标

在《杀戮尖塔 2》中提供一个独立的 **Boss Rush** 模式：连续挑战首领（boss 竞技场），而不是标准的三幕爬塔。

具体规则（Boss 数量、顺序、间隔奖励、恢复、失败条件、难度层级）尚未确定。

## 2. 技术约束与接入点

### 2.1 游戏模式枚举不能扩展

`MegaCrit.Sts2.Core.Runs.GameMode` 是固定枚举：

```csharp
None, Standard, Daily, Custom
```

给枚举加值需要 IL 级改写，风险高且会污染存档/网络判定。**结论：Boss Rush 在 API 层复用
`GameMode.Custom`，用独立的 UI 入口 + 自定义 Act 列表表达“Boss Rush”语义。**

### 2.2 跑局构造

单机跑局由 `NGame.StartNewSingleplayerRun(...)` 创建，接收：

- 角色 `CharacterModel`
- 是否保存
- `IReadOnlyList<ActModel> acts`
- `IReadOnlyList<ModifierModel> modifiers`
- 种子、`GameMode`、Ascension 等级

Boss Rush 的天然做法：

```csharp
acts = [ new BossRushAct() /* 或 ModelDb 取注册后的实例 */ ];
modifiers = [];
gameMode = GameMode.Custom;
```

这样不需要替换标准三幕的 Act 选择逻辑，也不会影响普通跑局。

> 0.114 的实际方法签名需在实现前用反编译/反射复核；0.107 反编译源码中的参数顺序如上。

### 2.3 模式入口（候选）

| 方案 | 做法 | 优点 | 风险 |
| --- | --- | --- | --- |
| A. 主菜单独立按钮（推荐） | Harmony postfix `NSingleplayerSubmenu`，插入 “Boss Rush” 按钮，点击后进入角色选择 → `StartNewSingleplayerRun` | 玩家一眼可见，符合“新模式”预期 | 需要复刻菜单按钮样式/本地化；手柄导航要测 |
| B. 自定义模式 Modifier | 注册 `ModModifierTemplate`，在 Custom Run 里勾选 “Boss Rush” | 实现最省事，复用官方 Custom Run UI | 入口藏得深，不算“新模式” |
| C. 替换标准流程 | 干预 Act 选择，把第一幕替换为 Boss Rush Act | 无新 UI | 影响普通跑局，风险最高 |

推荐 A + B 组合：主入口用 A，B 作为调试/兼容入口。

### 2.4 内容注册

RitsuLib 侧需要新增：

```csharp
RitsuLibFramework.CreateContentPack(ModInfo.ModId)
    .Act<BossRushAct>()
    .ActEncounter<BossRushAct, BossRushEncounter>() // 或复用原版 Boss 遭遇
    .Apply();
```

- `ModActTemplate`：定义章节的房间序列（Boss 遭遇、休息点、奖励）。
- `ModEncounterTemplate`：如果复用原版 Boss，则只需在 Act 的房间列表里引用原版 `EncounterModel`，不必新建。
- 原版 Boss 模型可通过 `ModelDb` 按 entry 取；具体入口待查（`ModelDb.Encounter<T>()` 或按 id）。

### 2.5 存档 / 继续

- `RunState` 会序列化 Act 列表与房间进度；自定义 Act 的 `ModelId` 必须在读档时能解析。
- 需要验证：Boss Rush 跑到一半退出 → 主菜单 Continue → 能回到正确房间。
- 若模式使用独立存档槽/标记，建议通过 RitsuLib `RunSavedData` 槽位保存“Boss Rush 进度”，而不是改原版存档结构。

## 3. 待确认需求

1. **Boss 池**：只打本局三幕的最终 Boss？还是全部 Boss 随机/固定顺序？是否包含 Mod Boss？
2. **数量与节奏**：一局几个 Boss？每场之间是否休息/回血/选牌/商店？
3. **失败条件**：单场失败即结束，还是有限复活/生命共享？
4. **奖励**：每场后给卡牌/遗物/药水？还是纯 Boss 连战、无奖励？
5. **难度**：Ascension 如何映射？是否单独的 Boss Rush 难度层？
6. **角色**：所有原版角色 + Mod 角色都可选？是否限定角色？
7. **入口 UI**：主菜单独立按钮（推荐）还是 Custom Run modifier？按钮文案中英文？
8. **多人**：是否支持联机？首版是否只做单人？
9. **种子/每日**：是否需要固定种子挑战/排行榜？
10. **解锁**：默认开放还是需要通关一次标准模式？

## 4. 建议的实现顺序

1. 用原版 Boss 遭遇 + 固定 3 连战做最小可玩版本（无奖励、战斗间满血）。
2. 接主菜单入口与中英文文案。
3. 加战斗间奖励/恢复选项。
4. 存档继续与 Ascension。
5. 再按需求扩展 Boss 池与难度曲线。

## 5. 当前已落地

- `Modes/BossRushMode.cs`：模式 id / 本地化 key。
- `ModEntry.cs`：content pack 入口已就位（0 个注册步骤）。
- `assets/localization/ui/{eng,zhs}.json`：模式标题与描述。
- 构建/打包/安装/校验工具链。
