using System;
using System.Collections.Generic;
using ModernUO.CodeGeneratedEvents;
using Server.Accounting;
using Server.Items;
using Server.Logging;
using Server.Maps;
using Server.Misc;
using Server.Mobiles;
using Server.Network;

namespace Server.Engines.CharacterCreation;

public static partial class CharacterCreation
{
    private static readonly ILogger logger = LogFactory.GetLogger(typeof(CharacterCreation));

    private static readonly HashSet<SkillName> _allowedStartingSkills =
    [
        SkillName.Alchemy,
        SkillName.Anatomy,
        SkillName.AnimalLore,
        SkillName.AnimalTaming,
        SkillName.Archery,
        SkillName.ArmsLore,
        SkillName.Begging,
        SkillName.Blacksmith,
        SkillName.Fletching,
        SkillName.Camping,
        SkillName.Carpentry,
        SkillName.Cartography,
        SkillName.Cooking,
        SkillName.DetectHidden,
        SkillName.Discordance,
        SkillName.EvalInt,
        SkillName.Fencing,
        SkillName.Fishing,
        SkillName.Forensics,
        SkillName.Healing,
        SkillName.Herding,
        SkillName.Hiding,
        SkillName.Inscribe,
        SkillName.ItemID,
        SkillName.Lockpicking,
        SkillName.Lumberjacking,
        SkillName.Macing,
        SkillName.Magery,
        SkillName.Meditation,
        SkillName.Mining,
        SkillName.Musicianship,
        SkillName.Parry,
        SkillName.Peacemaking,
        SkillName.Poisoning,
        SkillName.Provocation,
        SkillName.MagicResist,
        SkillName.Snooping,
        SkillName.SpiritSpeak,
        SkillName.Stealing,
        SkillName.Swords,
        SkillName.Tactics,
        SkillName.Tailoring,
        SkillName.TasteID,
        SkillName.Tinkering,
        SkillName.Tracking,
        SkillName.Veterinary,
        SkillName.Wrestling
    ];

    public static readonly CityInfo[] OldHavenStartingCities =
    [
        new("Haven", "The Bountiful Harvest Inn", 3677, 2625, 0, Map.Trammel),
        new("Britain", "Sweet Dreams Inn", 1075074, 1496, 1628, 10, Map.Trammel),
        new("Magincia", "The Great Horns Tavern", 1075077, 3734, 2222, 20, Map.Trammel),
    ];

    public static readonly CityInfo[] FeluccaStartingCities =
    [
        new("Yew", "The Empath Abbey", 1075072, 633, 858, 0, Map.Felucca),
        new("Minoc", "The Barnacle", 1075073, 2476, 413, 15, Map.Felucca),
        new("Britain", "Sweet Dreams Inn", 1075074, 1496, 1628, 10, Map.Felucca),
        new("Moonglow", "The Scholars Inn", 1075075, 4408, 1168, 0, Map.Felucca),
        new("Trinsic", "The Traveler's Inn", 1075076, 1845, 2745, 0, Map.Felucca),
        new("Magincia", "The Great Horns Tavern", 1075077, 3734, 2222, 20, Map.Felucca),
        new("Jhelom", "The Mercenary Inn", 1075078, 1374, 3826, 0, Map.Felucca),
        new("Skara Brae", "The Falconer's Inn", 1075079, 618, 2234, 0, Map.Felucca),
        new("Vesper", "The Ironwood Inn", 1075080, 2771, 976, 0, Map.Felucca)
    ];

    public static readonly CityInfo[] TrammelStartingCities =
    [
        new("Yew", "The Empath Abbey", 1075072, 633, 858, 0, Map.Trammel),
        new("Minoc", "The Barnacle", 1075073, 2476, 413, 15, Map.Trammel),
        new("Moonglow", "The Scholars Inn", 1075075, 4408, 1168, 0, Map.Trammel),
        new("Trinsic", "The Traveler's Inn", 1075076, 1845, 2745, 0, Map.Trammel),
        new("Jhelom", "The Mercenary Inn", 1075078, 1374, 3826, 0, Map.Trammel),
        new("Skara Brae", "The Falconer's Inn", 1075079, 618, 2234, 0, Map.Trammel),
        new("Vesper", "The Ironwood Inn", 1075080, 2771, 976, 0, Map.Trammel),
    ];

    private static CityInfo[] _availableStartingCities;

    public static CityInfo[] GetStartingCities() =>
        _availableStartingCities ??= ConstructAvailableStartingCities();

    private static CityInfo[] ConstructAvailableStartingCities()
    {
        var availableMaps = ExpansionInfo.CoreExpansion.MapSelectionFlags;

        if (availableMaps.Includes(MapSelectionFlags.Trammel))
        {
            return [..OldHavenStartingCities, ..TrammelStartingCities];
        }

        if (availableMaps.Includes(MapSelectionFlags.Felucca))
        {
            return FeluccaStartingCities;
        }

        logger.Error("No starting cities are available.");
        return [];
    }

    [GeneratedEvent(nameof(CharacterCreatedEvent))]
    public static partial void CharacterCreatedEvent(CharacterCreatedEventArgs e);

    private static void AddBackpack(this Mobile m)
    {
        var pack = m.Backpack;

        if (pack == null)
        {
            pack = new Backpack();
            pack.Movable = false;

            m.AddItem(pack);
        }

        m.PackItem(new RedBook("a book", m.Name, 20, true));
        m.PackItem(new Gold(1000)); // Starting gold can be customized here
        m.PackItem(new Dagger());
        m.PackItem(new Candle());
    }

    private static Mobile CreateMobile(Account a)
    {
        if (a.Count >= a.Limit)
        {
            return null;
        }

        for (var i = 0; i < a.Length; ++i)
        {
            if (a[i] == null)
            {
                return a[i] = new PlayerMobile();
            }
        }

        return null;
    }

    [OnEvent(nameof(CharacterCreatedEvent))]
    private static void OnCharacterCreated(CharacterCreatedEventArgs args)
    {
        if (!ProfessionInfo.GetProfession(args.Profession, out var profession))
        {
            args.Profession = 0;
        }

        var state = args.State;

        if (state == null)
        {
            return;
        }

        var newChar = CreateMobile(args.Account as Account);

        if (newChar == null)
        {
            logger.Information("Login: {NetState}: Character creation failed, account full", state);
            return;
        }

        args.Mobile = newChar;

        newChar.Player = true;
        newChar.AccessLevel = args.Account.AccessLevel;
        newChar.Female = args.Female;

        var race = Race.Human;

        newChar.Race = race;
        newChar.Hue = race.ClipSkinHue(args.Hue & 0x3FFF) | 0x8000;
        newChar.Hunger = 20;

        SetName(newChar, args.Name);
        newChar.AddBackpack();

        if (newChar.AccessLevel == AccessLevel.Player)
        {
            if (newChar is PlayerMobile pm)
            {
                if (((Account)pm.Account).Young)
                {
                    pm.Young = true;

                    newChar.BankBox.DropItem(new NewPlayerTicket
                    {
                        Owner = newChar
                    });
                }
            }

            SetStats(newChar, state, profession?.Stats ?? args.Stats);
            SetSkills(newChar, profession?.Skills ?? args.Skills);
            GiveProfessionItems(newChar, profession, args.ShirtHue, args.PantsHue);

            if (race.ValidateHair(newChar, args.HairID))
            {
                newChar.HairItemID = args.HairID;
                newChar.HairHue = race.ClipHairHue(args.HairHue & 0x3FFF);
            }

            if (race.ValidateFacialHair(newChar, args.BeardID))
            {
                newChar.FacialHairItemID = args.BeardID;
                newChar.FacialHairHue = race.ClipHairHue(args.BeardHue & 0x3FFF);
            }

            if (TestCenter.Enabled)
            {
                TestCenter.FillBankbox(newChar);
            }
        }
        else
        {
            newChar.Str = 100;
            newChar.Int = 100;
            newChar.Dex = 100;

            for (var i = 0; i < newChar.Skills.Length; i++)
            {
                newChar.Skills[i].BaseFixedPoint = 1000;
            }

            newChar.Race = Race.Human;
            newChar.Blessed = true;
            newChar.AddItem(new StaffRobe(newChar.AccessLevel));
        }

        var city = GetStartLocation(args);
        newChar.MoveToWorld(city.Location, city.Map);

        logger.Information(
            "Login: {0}: New character being created (account={1}, character={2}, serial={3}, started.city={4}, started.location={5}, started.map={6})",
            state,
            args.Account.Username,
            newChar.Name,
            newChar.Serial,
            city.City,
            city.Location,
            city.Map);

        new WelcomeTimer(newChar).Start();
    }

    private static CityInfo GetStartLocation(CharacterCreatedEventArgs args)
    {
        var availableMaps = ExpansionInfo.CoreExpansion.MapSelectionFlags;
        var m = args.Mobile;

        if (m.AccessLevel > AccessLevel.Player)
        {
            var map = availableMaps.Includes(MapSelectionFlags.Felucca) ? Map.Felucca : Map.Trammel;
            if (availableMaps.Includes(MapSelectionFlags.Felucca))
            {
                return new CityInfo("Green Acres", "Green Acres", 5445, 1153, 0, map);
            }
        }

        return args.City;
    }

    private static void SetStats(Mobile m, NetState state, byte[] stats)
    {
        var maxStats = state.NewCharacterCreation ? 90 : 80;

        var str = stats[0];
        var dex = stats[1];
        var intel = stats[2];

        if (str is < 10 or > 60 || dex is < 10 or > 60 || intel is < 10 or > 60 || str + dex + intel != maxStats)
        {
            str = 10;
            dex = 10;
            intel = 10;
        }

        m.InitStats(str, dex, intel);
    }

    private static void SetName(Mobile m, string name)
    {
        name = name.Trim();

        if (!NameVerification.ValidatePlayerName(name))
        {
            name = "Generic Player";
        }

        m.Name = name;
    }

    private static void SetSkills(Mobile m, (SkillName, byte)[] skills)
    {
        for (var i = 0; i < skills.Length; ++i)
        {
            var (name, value) = skills[i];
            if (value <= 0)
            {
                continue;
            }

            var skill = m.Skills[name];

            if (skill != null)
            {
                skill.BaseFixedPoint = value * 10;
                m.AddSkillItems(name);
            }
        }
    }

    private static void GiveProfessionItems(Mobile m, ProfessionInfo profession, int shirtHue, int pantsHue)
    {
        switch (profession?.Name.ToLowerInvariant())
        {
            case "swordsman":
            case "fencer":
            case "warrior":
            case "mace fighter":
                {
                    EquipItem(m, new Bascinet());
                    EquipItem(m, new StuddedGorget());
                    EquipItem(m, new StuddedChest());
                    EquipItem(m, new StuddedArms());
                    EquipItem(m, new StuddedGloves());
                    EquipItem(m, new StuddedLegs());
                    EquipItem(m, new ThighBoots());
                    break;
                }
        }

        m.AddShirt(shirtHue);
        m.AddPants(pantsHue);
    }

    private static void EquipItem(Mobile m, Item item, bool mustEquip = false)
    {
        if (item == null)
        {
            return;
        }

        if (item.LootType == LootType.Regular)
        {
            item.LootType = LootType.Newbied;
        }

        if (m?.EquipItem(item) == true)
        {
            return;
        }

        var pack = m?.Backpack;

        if (!mustEquip && pack != null)
        {
            pack.DropItem(item);
        }
        else
        {
            item.Delete();
        }
    }

    private static void PackItem(this Mobile m, Item item)
    {
        if (item.LootType == LootType.Regular)
        {
            item.LootType = LootType.Newbied;
        }

        var pack = m.Backpack;

        if (pack != null)
        {
            pack.DropItem(item);
        }
        else
        {
            item.Delete();
        }
    }

    private static void AddShirt(this Mobile m, int shirtHue)
    {
        var hue = Utility.ClipDyedHue(shirtHue & 0x3FFF);

        Item shirt = Utility.Random(3) switch
        {
            0 => new Shirt(hue),
            1 => new FancyShirt(hue),
            _ => new Doublet(hue)
        };

        EquipItem(m, shirt);
    }

    private static void AddPants(this Mobile m, int pantsHue)
    {
        var hue = Utility.ClipDyedHue(pantsHue & 0x3FFF);
        var female = m.Female;

        Item pants = Utility.RandomBool() switch
        {
            true when female  => new Skirt(hue),
            true              => new LongPants(hue),
            false when female => new Kilt(hue),
            false             => new ShortPants(hue)
        };

        EquipItem(m, pants);
    }

    private static void PackInstrument(this Mobile m)
    {
        Item instrument = Utility.Random(6) switch
        {
            0 => new Drums(),
            1 => new Harp(),
            2 => new LapHarp(),
            3 => new Lute(),
            4 => new Tambourine(),
            _ => new TambourineTassel()
        };

        m.PackItem(instrument);
    }

    private static void PackScroll(this Mobile m, int circle)
    {
        Item item = (Utility.Random(8) * (circle + 1)) switch
        {
            0  => new ClumsyScroll(),
            1  => new CreateFoodScroll(),
            2  => new FeeblemindScroll(),
            3  => new HealScroll(),
            4  => new MagicArrowScroll(),
            5  => new NightSightScroll(),
            6  => new ReactiveArmorScroll(),
            7  => new WeakenScroll(),
            8  => new AgilityScroll(),
            9  => new CunningScroll(),
            10 => new CureScroll(),
            11 => new HarmScroll(),
            12 => new MagicTrapScroll(),
            13 => new MagicUnTrapScroll(),
            14 => new ProtectionScroll(),
            15 => new StrengthScroll(),
            16 => new BlessScroll(),
            17 => new FireballScroll(),
            18 => new MagicLockScroll(),
            19 => new PoisonScroll(),
            20 => new TelekinesisScroll(),
            21 => new TeleportScroll(),
            22 => new UnlockScroll(),
            _  => new WallOfStoneScroll()
        };

        m.PackItem(item);
    }

    private static void PackTinkerPart(this Mobile m)
    {
        Item item = Utility.Random(4) switch
        {
            0 => new Axle(),
            1 => new Gears(),
            2 => new Hinge(),
            _ => new Springs()
        };

        m.PackItem(item);
    }

    private static void AddSkillItems(this Mobile m, SkillName skill)
    {
        switch (skill)
        {
            case SkillName.Alchemy:
                {
                    m.PackItem(new Bottle(4));
                    m.PackItem(new MortarPestle());
                    EquipItem(m, new Robe(Utility.RandomPinkHue()));
                    break;
                }
            case SkillName.Anatomy:
                {
                    m.PackItem(new Bandage(3));
                    EquipItem(m, new Robe(Utility.RandomYellowHue()));
                    break;
                }
            case SkillName.AnimalLore:
                {
                    EquipItem(m, new ShepherdsCrook());
                    EquipItem(m, new Robe(Utility.RandomGreenHue()));
                    break;
                }
            case SkillName.AnimalTaming:
                {
                    EquipItem(m, new ShepherdsCrook());
                    break;
                }
            case SkillName.Archery:
                {
                    m.PackItem(new Arrow(25));
                    EquipItem(m, new Bow());
                    break;
                }
            case SkillName.ArmsLore:
                {
                    EquipItem(m, new Dagger());
                    break;
                }
            case SkillName.Begging:
                {
                    EquipItem(m, new GnarledStaff());
                    break;
                }
            case SkillName.Blacksmith:
                {
                    m.PackItem(new Tongs());
                    m.PackItem(new Pickaxe());
                    m.PackItem(new Pickaxe());
                    m.PackItem(new IronIngot(50));
                    EquipItem(m, new HalfApron(Utility.RandomYellowHue()));
                    break;
                }
            case SkillName.Fletching:
                {
                    m.PackItem(new Board(14));
                    m.PackItem(new Feather(5));
                    m.PackItem(new Shaft(5));
                    break;
                }
            case SkillName.Camping:
                {
                    m.PackItem(new Bedroll());
                    m.PackItem(new Kindling(5));
                    break;
                }
            case SkillName.Carpentry:
                {
                    m.PackItem(new Board(10));
                    m.PackItem(new Saw());
                    EquipItem(m, new HalfApron(Utility.RandomYellowHue()));
                    break;
                }
            case SkillName.Cartography:
                {
                    m.PackItem(new BlankMap());
                    m.PackItem(new BlankMap());
                    m.PackItem(new BlankMap());
                    m.PackItem(new BlankMap());
                    m.PackItem(new Sextant());
                    break;
                }
            case SkillName.Cooking:
                {
                    m.PackItem(new Kindling(2));
                    m.PackItem(new RawLambLeg());
                    m.PackItem(new RawChickenLeg());
                    m.PackItem(new RawFishSteak());
                    m.PackItem(new SackFlour());
                    m.PackItem(new Pitcher(BeverageType.Water));
                    break;
                }
            case SkillName.DetectHidden:
                {
                    EquipItem(m, new Cloak(0x455));
                    break;
                }
            case SkillName.Discordance:
                {
                    m.PackInstrument();
                    break;
                }
            case SkillName.Fencing:
                {
                    EquipItem(m, new Kryss());
                    break;
                }
            case SkillName.Fishing:
                {
                    EquipItem(m, new FishingPole());
                    var hue = Utility.RandomYellowHue();
                    EquipItem(m, new FloppyHat(hue));
                    break;
                }
            case SkillName.Healing:
                {
                    m.PackItem(new Bandage(50));
                    m.PackItem(new Scissors());
                    break;
                }
            case SkillName.Herding:
                {
                    EquipItem(m, new ShepherdsCrook());
                    break;
                }
            case SkillName.Hiding:
                {
                    EquipItem(m, new Cloak(0x455));
                    break;
                }
            case SkillName.Inscribe:
                {
                    m.PackItem(new BlankScroll(2));
                    m.PackItem(new BlueBook());
                    break;
                }
            case SkillName.ItemID:
                {
                    EquipItem(m, new GnarledStaff());
                    break;
                }
            case SkillName.Lockpicking:
                {
                    m.PackItem(new Lockpick(20));
                    break;
                }
            case SkillName.Lumberjacking:
                {
                    EquipItem(m, new Hatchet());
                    break;
                }
            case SkillName.Macing:
                {
                    EquipItem(m, new Club());
                    break;
                }
            case SkillName.Magery:
                {
                    var regs = new BagOfReagents(30) { LootType = LootType.Regular };

                    foreach (var item in regs.Items)
                    {
                        item.LootType = LootType.Newbied;
                    }

                    m.PackItem(regs);
                    m.PackScroll(0);
                    m.PackScroll(1);
                    m.PackScroll(2);

                    EquipItem(m, new Spellbook(0x382A8C38ul));
                    var hue = Utility.RandomYellowHue();
                    EquipItem(m, new Robe(hue));
                    EquipItem(m, new WizardsHat());
                    break;
                }
            case SkillName.Mining:
                {
                    m.PackItem(new Pickaxe());
                    break;
                }
            case SkillName.Musicianship:
                {
                    m.PackInstrument();
                    break;
                }
            case SkillName.Parry:
                {
                    EquipItem(m, new WoodenShield());
                    break;
                }
            case SkillName.Peacemaking:
                {
                    m.PackInstrument();
                    break;
                }
            case SkillName.Poisoning:
                {
                    m.PackItem(new LesserPoisonPotion());
                    m.PackItem(new LesserPoisonPotion());
                    break;
                }
            case SkillName.Provocation:
                {
                    m.PackInstrument();
                    break;
                }
            case SkillName.Stealing:
            case SkillName.Snooping:
                {
                    m.PackItem(new Lockpick(20));
                    break;
                }
            case SkillName.SpiritSpeak:
                {
                    EquipItem(m, new Cloak(0x455));
                    break;
                }
            case SkillName.Tactics:
            case SkillName.Swords:
                {
                    EquipItem(m, new Katana());
                    break;
                }
            case SkillName.Tailoring:
                {
                    m.PackItem(new BoltOfCloth());
                    m.PackItem(new SewingKit());
                    break;
                }
            case SkillName.Tinkering:
                {
                    m.PackTinkerPart();
                    m.PackTinkerPart();
                    m.PackTinkerPart();
                    m.PackItem(new TinkerTools());
                    break;
                }
            case SkillName.Tracking:
                {
                    m.FindItemOnLayer(Layer.Shoes)?.Delete();
                    var hue = Utility.RandomYellowHue();
                    EquipItem(m, new Boots(hue));
                    EquipItem(m, new SkinningKnife());
                    break;
                }
            case SkillName.Veterinary:
                {
                    m.PackItem(new Bandage(5));
                    m.PackItem(new Scissors());
                    break;
                }
            case SkillName.Wrestling:
                {
                    EquipItem(m, new LeatherGloves());
                    break;
                }
        }
    }
}
