using System;
using Server.Items;
using Server.Mobiles;

namespace Server
{
    public class LootPack
    {
        public static readonly LootPackItem[] Gold = [new LootPackItem(typeof(Gold), 1)];

        public static readonly LootPackItem[] Instruments = [new LootPackItem(typeof(BaseInstrument), 1)];

        public static readonly LootPackItem[] LowScrollItems = [new LootPackItem(typeof(ClumsyScroll), 1)];

        public static readonly LootPackItem[] MedScrollItems = [new LootPackItem(typeof(ArchCureScroll), 1)];

        public static readonly LootPackItem[] HighScrollItems = [new LootPackItem(typeof(SummonAirElementalScroll), 1)];

        public static readonly LootPackItem[] GemItems = [new LootPackItem(typeof(Amber), 1)];

        public static readonly LootPackItem[] PotionItems =
        [
            new LootPackItem(typeof(AgilityPotion), 1),
            new LootPackItem(typeof(StrengthPotion), 1),
            new LootPackItem(typeof(RefreshPotion), 1),
            new LootPackItem(typeof(LesserCurePotion), 1),
            new LootPackItem(typeof(LesserHealPotion), 1),
            new LootPackItem(typeof(LesserPoisonPotion), 1)
        ];

        public static readonly LootPackItem[] OldMagicItems =
        [
            new LootPackItem(typeof(BaseJewel), 1),
            new LootPackItem(typeof(BaseArmor), 4),
            new LootPackItem(typeof(BaseWeapon), 3),
            new LootPackItem(typeof(BaseRanged), 1),
            new LootPackItem(typeof(BaseShield), 1)
        ];

        public static readonly LootPack LowScrolls = new(
            [new LootPackEntry(false, LowScrollItems, 100.00, 1)]
        );

        public static readonly LootPack MedScrolls = new(
            [new LootPackEntry(false, MedScrollItems, 100.00, 1)]
        );

        public static readonly LootPack HighScrolls = new(
            [new LootPackEntry(false, HighScrollItems, 100.00, 1)]
        );

        public static readonly LootPack Gems = new(
            [new LootPackEntry(false, GemItems, 100.00, 1)]
        );

        public static readonly LootPack Potions = new(
            [new LootPackEntry(false, PotionItems, 100.00, 1)]
        );

        private readonly LootPackEntry[] m_Entries;

        public LootPack(LootPackEntry[] entries) => m_Entries = entries;

        public void Generate(Mobile from, Container cont, bool spawning, int luckChance)
        {
            if (cont == null)
            {
                return;
            }

            for (var i = 0; i < m_Entries.Length; ++i)
            {
                var entry = m_Entries[i];

                if (entry.Chance <= Utility.Random(10000))
                {
                    continue;
                }

                var item = entry.Construct(from, spawning);

                if (item != null)
                {
                    if (!item.Stackable || !cont.TryDropItem(from, item, false))
                    {
                        cont.DropItem(item);
                    }
                }
            }
        }

        public static readonly LootPack OldPoor = new(
            [
                new LootPackEntry(true, Gold, 100.00, "1d25"),
                new LootPackEntry(false, Instruments, 0.02, 1)
            ]
        );

        public static readonly LootPack OldMeager = new(
            [
                new LootPackEntry(true, Gold, 100.00, "5d10+25"),
                new LootPackEntry(false, Instruments, 0.10, 1),
                new LootPackEntry(false, OldMagicItems, 1.00, 1, 1, 0, 60),
                new LootPackEntry(false, OldMagicItems, 0.20, 1, 1, 10, 70)
            ]
        );

        public static readonly LootPack OldAverage = new(
            [
                new LootPackEntry(true, Gold, 100.00, "10d10+50"),
                new LootPackEntry(false, Instruments, 0.40, 1),
                new LootPackEntry(false, OldMagicItems, 5.00, 1, 1, 20, 80),
                new LootPackEntry(false, OldMagicItems, 2.00, 1, 1, 30, 90),
                new LootPackEntry(false, OldMagicItems, 0.50, 1, 1, 40, 100)
            ]
        );

        public static readonly LootPack OldRich = new(
            [
                new LootPackEntry(true, Gold, 100.00, "10d10+250"),
                new LootPackEntry(false, Instruments, 1.00, 1),
                new LootPackEntry(false, OldMagicItems, 20.00, 1, 1, 60, 100),
                new LootPackEntry(false, OldMagicItems, 10.00, 1, 1, 65, 100),
                new LootPackEntry(false, OldMagicItems, 1.00, 1, 1, 70, 100)
            ]
        );

        public static readonly LootPack OldFilthyRich = new(
            [
                new LootPackEntry(true, Gold, 100.00, "2d125+400"),
                new LootPackEntry(false, Instruments, 2.00, 1),
                new LootPackEntry(false, OldMagicItems, 33.00, 1, 1, 50, 100),
                new LootPackEntry(false, OldMagicItems, 33.00, 1, 1, 60, 100),
                new LootPackEntry(false, OldMagicItems, 20.00, 1, 1, 70, 100),
                new LootPackEntry(false, OldMagicItems, 5.00, 1, 1, 80, 100)
            ]
        );

        public static readonly LootPack OldUltraRich = new(
            [
                new LootPackEntry(true, Gold, 100.00, "5d100+500"),
                new LootPackEntry(false, Instruments, 2.00, 1),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 40, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 40, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 50, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 50, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 60, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 60, 100)
            ]
        );

        public static readonly LootPack OldSuperBoss = new(
            [
                new LootPackEntry(true, Gold, 100.00, "5d100+500"),
                new LootPackEntry(false, Instruments, 2.00, 1),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 40, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 40, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 40, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 50, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 50, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 50, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 60, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 60, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 60, 100),
                new LootPackEntry(false, OldMagicItems, 100.00, 1, 1, 70, 100)
            ]
        );

        public static LootPack Poor => OldPoor;

        public static LootPack Meager => OldMeager;

        public static LootPack Average => OldAverage;

        public static LootPack Rich => OldRich;

        public static LootPack FilthyRich => OldFilthyRich;

        public static LootPack UltraRich => OldUltraRich;

        public static LootPack SuperBoss => OldSuperBoss;
    }

    public class LootPackEntry
    {
        private readonly bool m_AtSpawnTime;

        public LootPackEntry(bool atSpawnTime, LootPackItem[] items, double chance, string quantity) : this(
            atSpawnTime,
            items,
            chance,
            new LootPackDice(quantity)
        )
        {
        }

        public LootPackEntry(bool atSpawnTime, LootPackItem[] items, double chance, int quantity) : this(
            atSpawnTime,
            items,
            chance,
            new LootPackDice(0, 0, quantity)
        )
        {
        }

        public LootPackEntry(
            bool atSpawnTime, LootPackItem[] items, double chance, string quantity, int maxProps,
            int minIntensity, int maxIntensity
        ) : this(
            atSpawnTime,
            items,
            chance,
            new LootPackDice(quantity),
            maxProps,
            minIntensity,
            maxIntensity
        )
        {
        }

        public LootPackEntry(
            bool atSpawnTime, LootPackItem[] items, double chance, int quantity, int maxProps,
            int minIntensity, int maxIntensity
        ) : this(
            atSpawnTime,
            items,
            chance,
            new LootPackDice(0, 0, quantity),
            maxProps,
            minIntensity,
            maxIntensity
        )
        {
        }

        public LootPackEntry(
            bool atSpawnTime, LootPackItem[] items, double chance, LootPackDice quantity, int maxProps = 0,
            int minIntensity = 0, int maxIntensity = 0
        )
        {
            m_AtSpawnTime = atSpawnTime;
            Items = items;
            Chance = (int)(100 * chance);
            Quantity = quantity;
            MaxProps = maxProps;
            MinIntensity = minIntensity;
            MaxIntensity = maxIntensity;
        }

        public int Chance { get; set; }

        public LootPackDice Quantity { get; set; }

        public int MaxProps { get; set; }

        public int MinIntensity { get; set; }

        public int MaxIntensity { get; set; }

        public LootPackItem[] Items { get; set; }

    public Item Construct(Mobile from, bool spawning)
        {
            if (m_AtSpawnTime != spawning)
            {
                return null;
            }

            var totalChance = 0;

            for (var i = 0; i < Items.Length; ++i)
            {
                totalChance += Items[i].Chance;
            }

            var rnd = Utility.Random(totalChance);

            for (var i = 0; i < Items.Length; ++i)
            {
                var item = Items[i];

                if (rnd < item.Chance)
                {
                    return Mutate(from, item.Construct());
                }

                rnd -= item.Chance;
            }

            return null;
        }

        private int GetRandomOldBonus()
        {
            var rnd = Utility.RandomMinMax(MinIntensity, MaxIntensity);

            if (rnd < 50)
            {
                return 1;
            }

            rnd -= 50;

            if (rnd < 25)
            {
                return 2;
            }

            rnd -= 25;

            if (rnd < 14)
            {
                return 3;
            }

            rnd -= 14;

            if (rnd < 8)
            {
                return 4;
            }

            return 5;
        }

        public Item Mutate(Mobile from, Item item)
        {
            if (item == null)
            {
                return null;
            }

            if (item is BaseWeapon && Utility.Random(100) < 1)
            {
                item.Delete();
                return new FireHorn();
            }

            if (item is BaseWeapon or BaseArmor or BaseJewel or BaseHat)
            {

                if (item is BaseWeapon weapon)
                {
                    if (Utility.Random(100) < 80)
                    {
                        weapon.AccuracyLevel = (WeaponAccuracyLevel)GetRandomOldBonus();
                    }

                    if (Utility.Random(100) < 60)
                    {
                        weapon.DamageLevel = (WeaponDamageLevel)GetRandomOldBonus();
                    }

                    if (Utility.Random(100) < 40)
                    {
                        weapon.DurabilityLevel = (WeaponDurabilityLevel)GetRandomOldBonus();
                    }

                    if (Utility.Random(100) < 5)
                    {
                        weapon.Slayer = SlayerName.Silver;
                    }
                    else if (from != null && weapon.AccuracyLevel == 0 && weapon.DamageLevel == 0 &&
                        weapon.DurabilityLevel == 0 && weapon.Slayer == SlayerName.None && Utility.Random(100) < 5)
                    {
                        weapon.Slayer = SlayerGroup.GetLootSlayerType(from.GetType());
                    }
                }
                else if (item is BaseArmor armor)
                {
                    if (Utility.Random(100) < 80)
                    {
                        armor.ProtectionLevel = (ArmorProtectionLevel)GetRandomOldBonus();
                    }

                    if (Utility.Random(100) < 40)
                    {
                        armor.Durability = (ArmorDurabilityLevel)GetRandomOldBonus();
                    }
                }
            }
            else if (item is BaseInstrument instr)
            {
                SlayerName slayer;
                slayer = SlayerGroup.GetLootSlayerType(from.GetType());

                if (slayer == SlayerName.None)
                {
                    instr.Delete();
                    return null;
                }

                instr.Quality = InstrumentQuality.Regular;
                instr.Slayer = slayer;
            }

            if (item.Stackable)
            {
                item.Amount = Quantity.Roll(); // We set the amount, even if it can be negative so we get an error log

                if (item.Amount <= 0)
                {
                    item.Delete();
                    return null;
                }
            }

            return item;
        }
    }

    public class LootPackItem
    {
        private static readonly Type[] m_BlankTypes = [typeof(BlankScroll)];

        public LootPackItem(Type type, int chance)
        {
            Type = type;
            Chance = chance;
        }

        public Type Type { get; set; }

        public int Chance { get; set; }

        public Item Construct()
        {
            try
            {
                if (Type == typeof(BaseRanged))
                {
                    return Loot.RandomRangedWeapon();
                }

                if (Type == typeof(BaseWeapon))
                {
                    return Loot.RandomWeapon();
                }

                if (Type == typeof(BaseArmor))
                {
                    return Loot.RandomArmorOrHat();
                }

                if (Type == typeof(BaseShield))
                {
                    return Loot.RandomShield();
                }

                if (Type == typeof(BaseJewel))
                {
                    return Loot.RandomArmorOrShieldOrWeapon();
                }

                if (Type == typeof(BaseInstrument))
                {
                    return Loot.RandomInstrument();
                }

                if (Type == typeof(Amber)) // gem
                {
                    return Loot.RandomGem();
                }

                if (Type == typeof(ClumsyScroll)) // low scroll
                {
                    return RandomScroll(0, 1, 3);
                }

                if (Type == typeof(ArchCureScroll)) // med scroll
                {
                    return RandomScroll(1, 4, 7);
                }

                if (Type == typeof(SummonAirElementalScroll)) // high scroll
                {
                    return RandomScroll(2, 8, 8);
                }

                return Type.CreateInstance<Item>();
            }
            catch
            {
                return null;
            }
        }

        public static Item RandomScroll(int index, int minCircle, int maxCircle)
        {
            --minCircle;
            --maxCircle;

            var scrollCount = (maxCircle - minCircle + 1) * 8;

            if (index == 0)
            {
                scrollCount += m_BlankTypes.Length;
            }

            var rnd = Utility.Random(scrollCount);

            if (index == 0 && rnd < m_BlankTypes.Length)
            {
                return Loot.Construct(m_BlankTypes);
            }

            if (index == 0)
            {
                rnd -= m_BlankTypes.Length;
            }

            return Loot.RandomScroll(minCircle * 8, maxCircle * 8 + 7, SpellbookType.Regular);
        }
    }

    public class LootPackDice
    {
        public LootPackDice(string str)
        {
            var start = 0;
            var index = str.IndexOf('d', start);

            if (index < start)
            {
                return;
            }

            Count = Utility.ToInt32(str.AsSpan(start, index));

            start = index + 1;
            index = str.IndexOf('+', start);

            var negative = index < start;

            if (negative)
            {
                index = str.IndexOf('-', start);
            }

            if (index < start)
            {
                index = str.Length;
            }

            Sides = Utility.ToInt32(str.AsSpan(start, index - start));

            if (index == str.Length)
            {
                return;
            }

            start = index + 1;
            index = str.Length;

            Bonus = Utility.ToInt32(str.AsSpan(start, index - start));

            if (negative)
            {
                Bonus *= -1;
            }
        }

        public LootPackDice(int count, int sides, int bonus)
        {
            Count = count;
            Sides = sides;
            Bonus = bonus;
        }

        public int Count { get; set; }

        public int Sides { get; set; }

        public int Bonus { get; set; }

        public int Roll()
        {
            var v = Bonus;

            for (var i = 0; i < Count; ++i)
            {
                v += Utility.Random(1, Sides);
            }

            return v;
        }
    }
}
