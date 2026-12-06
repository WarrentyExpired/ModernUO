using System;
using Server.Mobiles;

namespace Server.Engines.CannedEvil;

public enum ChampionSpawnType
{
    Abyss,
    Arachnid,
    ColdBlood,
    ForestLord,
    VerminHorde,
    UnholyTerror
}

public class ChampionSpawnInfo
{
    public ChampionSpawnType Type { get; }

    public Type Champion { get; }

    public Type[][] SpawnTypes { get; }

    public TextDefinition[] LevelNames { get; }

    public ChampionSpawnInfo(ChampionSpawnType type, Type champion, TextDefinition[] levelNames, Type[][] spawnTypes)
    {
        Type = type;
        Champion = champion;
        LevelNames = levelNames;
        SpawnTypes = spawnTypes;
    }

    // After updating this table, make sure to update ChampionTitleContext.
    public static ChampionSpawnInfo[] Table { get; } = {
        new(ChampionSpawnType.Abyss, typeof(Semidar), new TextDefinition[]{ 1113118, 1113107, 1113096 }, new[]
        {
            new[]{ typeof(GreaterMongbat), typeof(Imp) },         // Level 1
            new[]{ typeof(Gargoyle), typeof(Harpy) },             // Level 2
            new[]{ typeof(FireGargoyle), typeof(StoneGargoyle) }, // Level 3
            new[]{ typeof(Daemon), typeof(Succubus) }             // Level 4
        }),
        new(ChampionSpawnType.Arachnid, typeof(Mephitis), new TextDefinition[]{ 1113117, 1113106, 1113095 }, new[]
        {
            new[]{ typeof(Scorpion), typeof(GiantSpider) },           // Level 1
            new[]{ typeof(TerathanDrone), typeof(TerathanWarrior) },  // Level 2
            new[]{ typeof(DreadSpider), typeof(TerathanMatriarch) },  // Level 3
            new[]{ typeof(PoisonElemental), typeof(TerathanAvenger) } // Level 4
        }),
        new(ChampionSpawnType.ColdBlood, typeof(Rikktor), new TextDefinition[]{ 1113115, 1113104, 1113093 }, new[]
        {
            new[]{ typeof(Lizardman), typeof(GiantSerpent) },     // Level 1
            new[]{ typeof(LavaLizard), typeof(OphidianWarrior) }, // Level 2
            new[]{ typeof(Drake), typeof(OphidianArchmage) },     // Level 3
            new[]{ typeof(Dragon), typeof(OphidianKnight) }       // Level 4
        }),
        new(ChampionSpawnType.ForestLord, typeof(LordOaks), new TextDefinition[]{ 1113116, 1113105, 1113094 }, new[]
        {
            new[]{ typeof(Pixie), typeof(ShadowWisp) },                // Level 1
            new[]{ typeof(Kirin), typeof(Wisp) },                      // Level 2
            new[]{ typeof(Centaur), typeof(Unicorn) },                 // Level 3
            new[]{ typeof(EtherealWarrior), typeof(SerpentineDragon) } // Level 4
        }),
        new(ChampionSpawnType.VerminHorde, typeof(Barracoon), new TextDefinition[]{ 1113119, 1113108, 1113097 }, new[]
        {
            new[]{ typeof(GiantRat), typeof(Slime) },            // Level 1
            new[]{ typeof(DireWolf), typeof(Ratman) },           // Level 2
            new[]{ typeof(HellHound), typeof(RatmanMage) },      // Level 3
            new[]{ typeof(RatmanArcher), typeof(SilverSerpent) } // Level 4
        }),
        new(ChampionSpawnType.UnholyTerror, typeof(Neira), new TextDefinition[]{ 1113120, 1113109, 1113098 }, new[]
        {
            new[]{ typeof(Ghoul), typeof(Shade), typeof(Spectre), typeof(Wraith) },
            new[]{ typeof(BoneMagi), typeof(Mummy), typeof(SkeletalMage) },    // Level 2
            new[]{ typeof(BoneKnight), typeof(Lich), typeof(SkeletalKnight) }, // Level 3
            new[]{ typeof(LichLord), typeof(RottingCorpse) }                   // Level 4
        }),
    };

    public static ChampionSpawnInfo GetInfo(ChampionSpawnType type)
    {
        var v = (int)type;

        if (v < 0 || v >= Table.Length)
        {
            v = 0;
        }

        return Table[v];
    }
}
