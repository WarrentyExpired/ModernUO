using System.IO;
using Server.Json;

namespace Server;

public static class SkillsInfo
{
    public static SkillName RandomSkill() => (SkillName)Utility.Random(49); // 0..48 (up to RemoveTrap)

    public static readonly SkillName[] CombatSkills =
    [
        SkillName.Parry,
        SkillName.Tactics,
        SkillName.Archery,
        SkillName.Swords,
        SkillName.Macing,
        SkillName.Fencing,
        SkillName.Wrestling
    ];

    public static SkillName RandomCombatSkill() => CombatSkills.RandomElement();

    public static readonly SkillName[] CraftSkills =
    [
        SkillName.Alchemy,
        SkillName.Blacksmith,
        SkillName.Fletching,
        SkillName.Carpentry,
        SkillName.Cartography,
        SkillName.Cooking,
        SkillName.Inscribe,
        SkillName.Tailoring,
        SkillName.Tinkering
    ];

    public static SkillName RandomCraftSkill() => CraftSkills.RandomElement();

    public static readonly SkillName[] MagicSkills =
    [
        SkillName.EvalInt,
        SkillName.Magery,
        SkillName.MagicResist,
        SkillName.Meditation
    ];

    public static SkillName RandomMagicSkill() => MagicSkills.RandomElement();

    public static readonly SkillName[] GatheringSkills =
    [
        SkillName.Fishing,
        SkillName.Mining,
        SkillName.Lumberjacking
    ];

    public static SkillName RandomGatheringSkill() => GatheringSkills.RandomElement();

    public static readonly SkillName[] BardSkills =
    [
        SkillName.Peacemaking,
        SkillName.Discordance,
        SkillName.Provocation,
        SkillName.Musicianship
    ];

    public static SkillName RandomBardSkill() => BardSkills.RandomElement();

    public static void Configure()
    {
        SkillInfo.Table = JsonConfig.Deserialize<SkillInfo[]>(Path.Combine(Core.BaseDirectory, "Data/skills.json"));
    }
}
