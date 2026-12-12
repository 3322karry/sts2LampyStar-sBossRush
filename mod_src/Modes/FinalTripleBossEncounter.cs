using System.Collections.Generic;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Rooms;

namespace LampyStarBossRush.Modes;

/// <summary>最终挑战：女王 + 实验体 + 沙漏同时登场。</summary>
public sealed class FinalTripleBossEncounter : EncounterModel
{
    public override RoomType RoomType => RoomType.Boss;

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Queen>(),
        ModelDb.Monster<TestSubject>(),
        ModelDb.Monster<Aeonglass>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Queen>().ToMutable(), "queen"),
            (ModelDb.Monster<TestSubject>().ToMutable(), null),
            (ModelDb.Monster<Aeonglass>().ToMutable(), null)
        ];
    }
}
