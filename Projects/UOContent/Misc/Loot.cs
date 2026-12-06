using System;
using System.Runtime.CompilerServices;
using Server.Items;

namespace Server
{
    public static class Loot
    {
        public static Type[] WeaponTypes { get; } =
        {
            typeof(Axe), typeof(BattleAxe), typeof(DoubleAxe),
            typeof(ExecutionersAxe), typeof(Hatchet), typeof(LargeBattleAxe),
            typeof(TwoHandedAxe), typeof(WarAxe), typeof(Club),
            typeof(Mace), typeof(Maul), typeof(WarHammer),
            typeof(WarMace), typeof(Bardiche), typeof(Halberd),
            typeof(Spear), typeof(ShortSpear), typeof(Pitchfork),
            typeof(WarFork), typeof(BlackStaff), typeof(GnarledStaff),
            typeof(QuarterStaff), typeof(Broadsword), typeof(Cutlass),
            typeof(Katana), typeof(Kryss), typeof(Longsword),
            typeof(Scimitar), typeof(VikingSword), typeof(Pickaxe),
            typeof(HammerPick), typeof(ButcherKnife), typeof(Cleaver),
            typeof(Dagger), typeof(SkinningKnife), typeof(ShepherdsCrook)
        };
        public static Type[] RangedWeaponTypes { get; } =
        {
            typeof(Bow), typeof(Crossbow), typeof(HeavyCrossbow)
        };
        public static Type[] ArmorTypes { get; } =
        {
            typeof(BoneArms), typeof(BoneChest), typeof(BoneGloves),
            typeof(BoneLegs), typeof(BoneHelm), typeof(ChainChest),
            typeof(ChainLegs), typeof(ChainCoif), typeof(Bascinet),
            typeof(CloseHelm), typeof(Helmet), typeof(NorseHelm),
            typeof(OrcHelm), typeof(FemaleLeatherChest), typeof(LeatherArms),
            typeof(LeatherBustierArms), typeof(LeatherChest), typeof(LeatherGloves),
            typeof(LeatherGorget), typeof(LeatherLegs), typeof(LeatherShorts),
            typeof(LeatherSkirt), typeof(LeatherCap), typeof(FemalePlateChest),
            typeof(PlateArms), typeof(PlateChest), typeof(PlateGloves),
            typeof(PlateGorget), typeof(PlateHelm), typeof(PlateLegs),
            typeof(RingmailArms), typeof(RingmailChest), typeof(RingmailGloves),
            typeof(RingmailLegs), typeof(FemaleStuddedChest), typeof(StuddedArms),
            typeof(StuddedBustierArms), typeof(StuddedChest), typeof(StuddedGloves),
            typeof(StuddedGorget), typeof(StuddedLegs)
        };
        public static Type[] ShieldTypes { get; } =
        {
            typeof(BronzeShield), typeof(Buckler), typeof(HeaterShield),
            typeof(MetalShield), typeof(MetalKiteShield), typeof(WoodenKiteShield),
            typeof(WoodenShield)
        };

        public static Type[] GemTypes { get; } =
        {
            typeof(Amber), typeof(Amethyst), typeof(Citrine),
            typeof(Diamond), typeof(Emerald), typeof(Ruby),
            typeof(Sapphire), typeof(StarSapphire), typeof(Tourmaline)
        };

        public static Type[] JewelryTypes { get; } =
        {
            typeof(GoldRing), typeof(GoldBracelet),
            typeof(SilverRing), typeof(SilverBracelet)
        };

        public static Type[] RegTypes { get; } =
        {
            typeof(BlackPearl), typeof(Bloodmoss), typeof(Garlic),
            typeof(Ginseng), typeof(MandrakeRoot), typeof(Nightshade),
            typeof(SulfurousAsh), typeof(SpidersSilk)
        };

        public static Type[] PotionTypes { get; } =
        {
            typeof(AgilityPotion), typeof(StrengthPotion), typeof(RefreshPotion),
            typeof(LesserCurePotion), typeof(LesserHealPotion), typeof(LesserPoisonPotion)
        };

        public static Type[] InstrumentTypes { get; } =
        {
            typeof(Drums), typeof(Harp), typeof(LapHarp),
            typeof(Lute), typeof(Tambourine), typeof(TambourineTassel)
        };

        public static Type[] StatueTypes { get; } =
        {
            typeof(StatueSouth), typeof(StatueSouth2), typeof(StatueNorth),
            typeof(StatueWest), typeof(StatueEast), typeof(StatueEast2),
            typeof(StatueSouthEast), typeof(BustSouth), typeof(BustEast)
        };

        public static Type[] RegularScrollTypes { get; } =
        {
            typeof(ReactiveArmorScroll), typeof(ClumsyScroll), typeof(CreateFoodScroll), typeof(FeeblemindScroll),
            typeof(HealScroll), typeof(MagicArrowScroll), typeof(NightSightScroll), typeof(WeakenScroll),
            typeof(AgilityScroll), typeof(CunningScroll), typeof(CureScroll), typeof(HarmScroll),
            typeof(MagicTrapScroll), typeof(MagicUnTrapScroll), typeof(ProtectionScroll), typeof(StrengthScroll),
            typeof(BlessScroll), typeof(FireballScroll), typeof(MagicLockScroll), typeof(PoisonScroll),
            typeof(TelekinesisScroll), typeof(TeleportScroll), typeof(UnlockScroll), typeof(WallOfStoneScroll),
            typeof(ArchCureScroll), typeof(ArchProtectionScroll), typeof(CurseScroll), typeof(FireFieldScroll),
            typeof(GreaterHealScroll), typeof(LightningScroll), typeof(ManaDrainScroll), typeof(RecallScroll),
            typeof(BladeSpiritsScroll), typeof(DispelFieldScroll), typeof(IncognitoScroll), typeof(MagicReflectScroll),
            typeof(MindBlastScroll), typeof(ParalyzeScroll), typeof(PoisonFieldScroll), typeof(SummonCreatureScroll),
            typeof(DispelScroll), typeof(EnergyBoltScroll), typeof(ExplosionScroll), typeof(InvisibilityScroll),
            typeof(MarkScroll), typeof(MassCurseScroll), typeof(ParalyzeFieldScroll), typeof(RevealScroll),
            typeof(ChainLightningScroll), typeof(EnergyFieldScroll), typeof(FlamestrikeScroll), typeof(GateTravelScroll),
            typeof(ManaVampireScroll), typeof(MassDispelScroll), typeof(MeteorSwarmScroll), typeof(PolymorphScroll),
            typeof(EarthquakeScroll), typeof(EnergyVortexScroll), typeof(ResurrectionScroll),
            typeof(SummonAirElementalScroll),
            typeof(SummonDaemonScroll), typeof(SummonEarthElementalScroll), typeof(SummonFireElementalScroll),
            typeof(SummonWaterElementalScroll)
        };
        public static Type[] NewWandTypes { get; } =
        {
            typeof(FireballWand), typeof(LightningWand), typeof(MagicArrowWand),
            typeof(GreaterHealWand), typeof(HarmWand), typeof(HealWand)
        };

        public static Type[] WandTypes { get; } =
        {
            typeof(ClumsyWand), typeof(FeebleWand),
            typeof(ManaDrainWand), typeof(WeaknessWand)
        };

        public static Type[] OldWandTypes { get; } =
        {
            typeof(IDWand)
        };

        public static Type[] ClothingTypes { get; } =
        {
            typeof(Cloak),
            typeof(Bonnet), typeof(Cap), typeof(FeatheredHat),
            typeof(FloppyHat), typeof(JesterHat), typeof(Surcoat),
            typeof(SkullCap), typeof(StrawHat), typeof(TallStrawHat),
            typeof(TricorneHat), typeof(WideBrimHat), typeof(WizardsHat),
            typeof(BodySash), typeof(Doublet), typeof(Boots),
            typeof(FullApron), typeof(JesterSuit), typeof(Sandals),
            typeof(Tunic), typeof(Shoes), typeof(Shirt),
            typeof(Kilt), typeof(Skirt), typeof(FancyShirt),
            typeof(FancyDress), typeof(ThighBoots), typeof(LongPants),
            typeof(PlainDress), typeof(Robe), typeof(ShortPants),
            typeof(HalfApron)
        };

        public static Type[] HatTypes { get; } =
        {
            typeof(SkullCap), typeof(Bandana), typeof(FloppyHat),
            typeof(Cap), typeof(WideBrimHat), typeof(StrawHat),
            typeof(TallStrawHat), typeof(WizardsHat), typeof(Bonnet),
            typeof(FeatheredHat), typeof(TricorneHat), typeof(JesterHat)
        };

        private static readonly Type[][] _oldWandTypes = [OldWandTypes, WandTypes, NewWandTypes];

        public static BaseWand RandomWand() => Construct<BaseWand>(_oldWandTypes);

        public static BaseClothing RandomClothing() => Construct<BaseClothing>(ClothingTypes);

        public static BaseWeapon RandomRangedWeapon() => Construct<BaseWeapon>(RangedWeaponTypes);

        public static BaseWeapon RandomWeapon() => Construct<BaseWeapon>(WeaponTypes);

        private static readonly Type[][] _oldWeaponOrJewelryTypes = [WeaponTypes, JewelryTypes];

        public static Item RandomWeaponOrJewelry() => Construct(_oldWeaponOrJewelryTypes);

        public static BaseJewel RandomJewelry() => Construct<BaseJewel>(JewelryTypes);

        public static BaseArmor RandomArmor() => Construct<BaseArmor>(ArmorTypes);

        public static BaseHat RandomHat() => Construct<BaseHat>(HatTypes);

        private static readonly Type[][] _oldArmorOrHatTypes = [ArmorTypes, HatTypes];

        public static Item RandomArmorOrHat() => Construct(_oldArmorOrHatTypes);

        public static BaseShield RandomShield() => Construct<BaseShield>(ShieldTypes);

        private static readonly Type[][] _oldArmorOrShieldTypes = [ArmorTypes, ShieldTypes];

        public static BaseArmor RandomArmorOrShield() => Construct<BaseArmor>(_oldArmorOrShieldTypes);

        private static readonly Type[][] _oldArmorOrHatOrShieldOrJewelryTypes =
            [ArmorTypes, HatTypes, ShieldTypes, JewelryTypes];

        public static Item RandomArmorOrShieldOrJewelry() => Construct(_oldArmorOrHatOrShieldOrJewelryTypes);

        private static readonly Type[][] _oldWeaponOrRangedOrArmorOrHatOrShieldTypes =
        [
            WeaponTypes, RangedWeaponTypes, ArmorTypes, HatTypes, ShieldTypes
        ];

        public static Item RandomArmorOrShieldOrWeapon() => Construct(_oldWeaponOrRangedOrArmorOrHatOrShieldTypes);

        private static readonly Type[][] _oldWeaponOrRangedOrArmorOrHatOrShieldOrJewelryTypes =
        [
            WeaponTypes, RangedWeaponTypes, ArmorTypes, HatTypes, ShieldTypes, JewelryTypes
        ];

        public static Item RandomArmorOrShieldOrWeaponOrJewelry() => Construct(_oldWeaponOrRangedOrArmorOrHatOrShieldOrJewelryTypes);

        public static Item RandomGem() => Construct(GemTypes);

        public static Item RandomReagent() => Construct(RegTypes);



        public static Item RandomPossibleReagent() => Construct(RegTypes);

        public static Item RandomPotion() => Construct(PotionTypes);


        public static BaseInstrument RandomInstrument() => Construct<BaseInstrument>(InstrumentTypes);

        public static Item RandomStatue() => Construct(StatueTypes);

        public static SpellScroll RandomScroll(int minIndex, int maxIndex, SpellbookType type) =>
            Construct<SpellScroll>(RegularScrollTypes, Utility.RandomMinMax(minIndex, maxIndex));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Item Construct(Type type) => Construct<Item>(type);

        public static T Construct<T>(Type type) where T : Item
        {
            if (type == null)
            {
                return null;
            }

            try
            {
                return type.CreateInstance<T>();
            }
            catch
            {
                return null;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Item Construct(params ReadOnlySpan<Type> types) => Construct<Item>(types.RandomElement());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T Construct<T>(params ReadOnlySpan<Type> types) where T : Item => Construct<T>(types.RandomElement());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Item Construct(ReadOnlySpan<Type> types, int index) => Construct<Item>(types, index);

        public static T Construct<T>(ReadOnlySpan<Type> types, int index) where T : Item
        {
            if (index >= 0 && index < types.Length)
            {
                return Construct<T>(types[index]);
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Item Construct(params Type[][] types) => Construct<Item>(types);

        public static T Construct<T>(params Type[][] types) where T : Item
        {
            var totalLength = 0;

            for (var i = 0; i < types.Length; ++i)
            {
                totalLength += types[i].Length;
            }

            if (totalLength > 0)
            {
                var index = Utility.Random(totalLength);

                for (var i = 0; i < types.Length; ++i)
                {
                    if (index >= 0 && index < types[i].Length)
                    {
                        return Construct<T>(types[i][index]);
                    }

                    index -= types[i].Length;
                }
            }

            return null;
        }
    }
}
