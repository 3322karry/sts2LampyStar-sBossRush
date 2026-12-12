using System.Reflection;
using HarmonyLib;
using LampyStarBossRush.Modes;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Utils;

namespace LampyStarBossRush;

/// <summary>
/// 模组入口。
/// 当前阶段只建立可加载的最小骨架：Harmony 初始化、RitsuLib content pack、I18N 资源自检；
/// Boss Rush 的 Act / Encounter / UI 在需求确认后通过同一入口注册。
/// </summary>
[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    private const string LocalizationResourceFolder = "res://LampyStarBossRush/localization/ui";

    private static Harmony? _harmony;
    private static I18N? _localization;
    private static string? _locTableId;

    /// <summary>模组自有 UI 文本（pck 内 <c>localization/ui/{lang}.json</c>）。</summary>
    public static I18N Localization => _localization
        ?? throw new InvalidOperationException($"{ModInfo.ModId} localization is not initialized yet.");

    /// <summary>I18N 桥接出的虚拟 LocTable ID，供 EventOption / CardSelectorPrefs 使用。</summary>
    public static string LocTableId => _locTableId
        ?? throw new InvalidOperationException($"{ModInfo.ModId} localization table is not initialized yet.");

    public static void Initialize()
    {
        try
        {
            ApplyHarmonyPatches();
            InitializeLocalization();

            // 骨架阶段 0 个注册步骤；后续改为 .Act<BossRushAct>() / .ActEncounter<...>() 等链式注册。
            RitsuLibFramework.CreateContentPack(ModInfo.ModId)
                .SharedEvent<LbrRestSite>()
                .GlobalEncounter<FinalTripleBossEncounter>()
                .Apply();

            var title = Localization.Get(BossRushMode.TitleKey, "Boss Rush");
            var localizationLoaded = Localization.ContainsKey(BossRushMode.TitleKey);
            Log.Info($"[{ModInfo.ModId}] {ModInfo.ModName} {ModInfo.Version} initialized " +
                     $"(mode={BossRushMode.Id}, i18n={localizationLoaded}, title=\"{title}\")");
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModInfo.ModId}] initialization failed: {ex}");
            throw;
        }
    }

    private static void ApplyHarmonyPatches()
    {
        _harmony = new Harmony($"com.LampyStar.{ModInfo.ModId}");

        // 逐个 patch 类安装：某一个类的目标方法在新版本不存在时，不阻断其余补丁。
        foreach (Type type in typeof(ModEntry).Assembly.GetTypes())
        {
            if (type.GetCustomAttributes(typeof(HarmonyPatch), inherit: true).Length == 0)
            {
                continue;
            }

            try
            {
                _harmony.CreateClassProcessor(type).Patch();
            }
            catch (Exception ex)
            {
                Log.Error($"[{ModInfo.ModId}] Harmony patch failed for {type.FullName}: {ex}");
            }
        }

        Log.Info($"[{ModInfo.ModId}] Harmony patches applied");
    }

    private static void InitializeLocalization()
    {
        _localization = RitsuLibFramework.CreateModLocalization(
            ModInfo.ModId,
            "ui",
            pckFolders: [LocalizationResourceFolder]);
        RitsuLibFramework.RegisterI18NLocTableBridge(ModInfo.ModId, _localization);
        _locTableId = RitsuLibFramework.GetI18NLocTableId(ModInfo.ModId);
    }
}
