using System;
using Server.Engines.BulkOrders;
using Server.Engines.Craft.T2A;
using Server.Items;
using Server.Spells;

namespace Server.Engines.Craft;

public class DefInscription : CraftSystem
{
    private static readonly Type typeofSpellScroll = typeof(SpellScroll);

    private static readonly Type[] regTypes =
    {
        typeof(BlackPearl),
        typeof(Bloodmoss),
        typeof(Garlic),
        typeof(Ginseng),
        typeof(MandrakeRoot),
        typeof(Nightshade),
        typeof(SulfurousAsh),
        typeof(SpidersSilk)
    };

    private int _circle, _mana;
    private int _index;

    public static void Initialize()
    {
        CraftSystem = new DefInscription();
    }

    private DefInscription() : base(1, 1, 1.25)
    {
    }

    public override SkillName MainSkill => SkillName.Inscribe;

    public override TextDefinition GumpTitle { get; } = 1044009;

    public static CraftSystem CraftSystem { get; private set; }

    public override bool RequiresTool => !T2ACraftSystem.Enabled;

    public override double GetChanceAtMin(CraftItem item) => 0.0;

    public override int CanCraft(Mobile from, BaseTool tool, Type typeItem)
    {
        if (RequiresTool)
        {
            if (tool?.Deleted != false || tool.UsesRemaining < 0)
            {
                return 1044038; // You have worn out your tool!
            }

            if (!BaseTool.CheckAccessible(tool, from))
            {
                return 1044263; // The tool must be on your person to use.
            }
        }

        var scroll = typeItem?.CreateEntityInstance<SpellScroll>();

        if (scroll != null)
        {
            var hasSpell = Spellbook.Find(from, scroll.SpellID)?.HasSpell(scroll.SpellID) == true;

            scroll.Delete();

            return hasSpell ? 0 : 1042404; // null : You don't have that spell!
        }

        return 0;
    }

    public override void PlayCraftEffect(Mobile from)
    {
        from.PlaySound(0x249);
    }

    public override int PlayEndingEffect(
        Mobile from, bool failed, bool lostMaterial, bool toolBroken, int quality,
        bool makersMark, CraftItem item
    )
    {
        if (toolBroken)
        {
            from.SendLocalizedMessage(1044038); // You have worn out your tool
        }

        if (!typeofSpellScroll.IsAssignableFrom(item.ItemType)) // not a scroll
        {
            if (failed)
            {
                if (lostMaterial)
                {
                    return 1044043; // You failed to create the item, and some of your materials are lost.
                }

                return 1044157; // You failed to create the item, but no materials were lost.
            }

            if (quality == 0)
            {
                return 502785; // You were barely able to make this item.  It's quality is below average.
            }

            if (makersMark && quality == 2)
            {
                return 1044156; // You create an exceptional quality item and affix your maker's mark.
            }

            if (quality == 2)
            {
                return 1044155; // You create an exceptional quality item.
            }

            return 1044154; // You create the item.
        }

        if (failed)
        {
            return 501630; // You fail to inscribe the scroll, and the scroll is ruined.
        }

        return 501629; // You inscribe the spell and put the scroll in your backpack.
    }

    private void AddSpell(Type type, params Reg[] regs)
    {
        double minSkill, maxSkill;

        switch (_circle)
        {
            default:
                {
                    minSkill = -25.0;
                    maxSkill = 25.0;
                    break;
                }
            case 1:
                {
                    minSkill = -10.8;
                    maxSkill = 39.2;
                    break;
                }
            case 2:
                {
                    minSkill = 03.5;
                    maxSkill = 53.5;
                    break;
                }
            case 3:
                {
                    minSkill = 17.8;
                    maxSkill = 67.8;
                    break;
                }
            case 4:
                {
                    minSkill = 32.1;
                    maxSkill = 82.1;
                    break;
                }
            case 5:
                {
                    minSkill = 46.4;
                    maxSkill = 96.4;
                    break;
                }
            case 6:
                {
                    minSkill = 60.7;
                    maxSkill = 110.7;
                    break;
                }
            case 7:
                {
                    minSkill = 75.0;
                    maxSkill = 125.0;
                    break;
                }
        }

        var index = AddCraft(
            type,
            1044369 + _circle,
            1044381 + _index++,
            minSkill,
            maxSkill,
            regTypes[(int)regs[0]],
            1044353 + (int)regs[0],
            1,
            1044361 + (int)regs[0]
        );

        for (var i = 1; i < regs.Length; ++i)
        {
            AddRes(index, regTypes[(int)regs[i]], 1044353 + (int)regs[i], 1, 1044361 + (int)regs[i]);
        }

        AddRes(index, typeof(BlankScroll), 1044377, 1, 1044378);

        SetManaReq(index, _mana, 1042403);
    }
    public override void InitCraftList()
    {
        _circle = 0;
        _mana = 4;

        AddSpell(typeof(ReactiveArmorScroll), Reg.Garlic, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(ClumsyScroll), Reg.Bloodmoss, Reg.Nightshade);
        AddSpell(typeof(CreateFoodScroll), Reg.Garlic, Reg.Ginseng, Reg.MandrakeRoot);
        AddSpell(typeof(FeeblemindScroll), Reg.Nightshade, Reg.Ginseng);
        AddSpell(typeof(HealScroll), Reg.Garlic, Reg.Ginseng, Reg.SpidersSilk);
        AddSpell(typeof(MagicArrowScroll), Reg.SulfurousAsh);
        AddSpell(typeof(NightSightScroll), Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(WeakenScroll), Reg.Garlic, Reg.Nightshade);

        _circle = 1;
        _mana = 6;

        AddSpell(typeof(AgilityScroll), Reg.Bloodmoss, Reg.MandrakeRoot);
        AddSpell(typeof(CunningScroll), Reg.Nightshade, Reg.MandrakeRoot);
        AddSpell(typeof(CureScroll), Reg.Garlic, Reg.Ginseng);
        AddSpell(typeof(HarmScroll), Reg.Nightshade, Reg.SpidersSilk);
        AddSpell(typeof(MagicTrapScroll), Reg.Garlic, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(MagicUnTrapScroll), Reg.Bloodmoss, Reg.SulfurousAsh);
        AddSpell(typeof(ProtectionScroll), Reg.Garlic, Reg.Ginseng, Reg.SulfurousAsh);
        AddSpell(typeof(StrengthScroll), Reg.Nightshade, Reg.MandrakeRoot);

        _circle = 2;
        _mana = 9;

        AddSpell(typeof(BlessScroll), Reg.Garlic, Reg.MandrakeRoot);
        AddSpell(typeof(FireballScroll), Reg.BlackPearl);
        AddSpell(typeof(MagicLockScroll), Reg.Bloodmoss, Reg.Garlic, Reg.SulfurousAsh);
        AddSpell(typeof(PoisonScroll), Reg.Nightshade);
        AddSpell(typeof(TelekinesisScroll), Reg.Bloodmoss, Reg.MandrakeRoot);
        AddSpell(typeof(TeleportScroll), Reg.Bloodmoss, Reg.MandrakeRoot);
        AddSpell(typeof(UnlockScroll), Reg.Bloodmoss, Reg.SulfurousAsh);
        AddSpell(typeof(WallOfStoneScroll), Reg.Bloodmoss, Reg.Garlic);

        _circle = 3;
        _mana = 11;

        AddSpell(typeof(ArchCureScroll), Reg.Garlic, Reg.Ginseng, Reg.MandrakeRoot);
        AddSpell(typeof(ArchProtectionScroll), Reg.Garlic, Reg.Ginseng, Reg.MandrakeRoot, Reg.SulfurousAsh);
        AddSpell(typeof(CurseScroll), Reg.Garlic, Reg.Nightshade, Reg.SulfurousAsh);
        AddSpell(typeof(FireFieldScroll), Reg.BlackPearl, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(GreaterHealScroll), Reg.Garlic, Reg.SpidersSilk, Reg.MandrakeRoot, Reg.Ginseng);
        AddSpell(typeof(LightningScroll), Reg.MandrakeRoot, Reg.SulfurousAsh);
        AddSpell(typeof(ManaDrainScroll), Reg.BlackPearl, Reg.SpidersSilk, Reg.MandrakeRoot);
        AddSpell(typeof(RecallScroll), Reg.BlackPearl, Reg.Bloodmoss, Reg.MandrakeRoot);

        _circle = 4;
        _mana = 14;

        AddSpell(typeof(BladeSpiritsScroll), Reg.BlackPearl, Reg.Nightshade, Reg.MandrakeRoot);
        AddSpell(typeof(DispelFieldScroll), Reg.BlackPearl, Reg.Garlic, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(IncognitoScroll), Reg.Bloodmoss, Reg.Garlic, Reg.Nightshade);
        AddSpell(typeof(MagicReflectScroll), Reg.Garlic, Reg.MandrakeRoot, Reg.SpidersSilk);
        AddSpell(typeof(MindBlastScroll), Reg.BlackPearl, Reg.MandrakeRoot, Reg.Nightshade, Reg.SulfurousAsh);
        AddSpell(typeof(ParalyzeScroll), Reg.Garlic, Reg.MandrakeRoot, Reg.SpidersSilk);
        AddSpell(typeof(PoisonFieldScroll), Reg.BlackPearl, Reg.Nightshade, Reg.SpidersSilk);
        AddSpell(typeof(SummonCreatureScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk);

        _circle = 5;
        _mana = 20;

        AddSpell(typeof(DispelScroll), Reg.Garlic, Reg.MandrakeRoot, Reg.SulfurousAsh);
        AddSpell(typeof(EnergyBoltScroll), Reg.BlackPearl, Reg.Nightshade);
        AddSpell(typeof(ExplosionScroll), Reg.Bloodmoss, Reg.MandrakeRoot);
        AddSpell(typeof(InvisibilityScroll), Reg.Bloodmoss, Reg.Nightshade);
        AddSpell(typeof(MarkScroll), Reg.Bloodmoss, Reg.BlackPearl, Reg.MandrakeRoot);
        AddSpell(typeof(MassCurseScroll), Reg.Garlic, Reg.MandrakeRoot, Reg.Nightshade, Reg.SulfurousAsh);
        AddSpell(typeof(ParalyzeFieldScroll), Reg.BlackPearl, Reg.Ginseng, Reg.SpidersSilk);
        AddSpell(typeof(RevealScroll), Reg.Bloodmoss, Reg.SulfurousAsh);

        _circle = 6;
        _mana = 40;

        AddSpell(typeof(ChainLightningScroll), Reg.BlackPearl, Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SulfurousAsh);
        AddSpell(typeof(EnergyFieldScroll), Reg.BlackPearl, Reg.MandrakeRoot, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(FlamestrikeScroll), Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(GateTravelScroll), Reg.BlackPearl, Reg.MandrakeRoot, Reg.SulfurousAsh);
        AddSpell(typeof(ManaVampireScroll), Reg.BlackPearl, Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk);
        AddSpell(typeof(MassDispelScroll), Reg.BlackPearl, Reg.Garlic, Reg.MandrakeRoot, Reg.SulfurousAsh);
        AddSpell(typeof(MeteorSwarmScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SulfurousAsh, Reg.SpidersSilk);
        AddSpell(typeof(PolymorphScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk);

        _circle = 7;
        _mana = 50;

        AddSpell(typeof(EarthquakeScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.Ginseng, Reg.SulfurousAsh);
        AddSpell(typeof(EnergyVortexScroll), Reg.BlackPearl, Reg.Bloodmoss, Reg.MandrakeRoot, Reg.Nightshade);
        AddSpell(typeof(ResurrectionScroll), Reg.Bloodmoss, Reg.Garlic, Reg.Ginseng);
        AddSpell(typeof(SummonAirElementalScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk);
        AddSpell(typeof(SummonDaemonScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(SummonEarthElementalScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk);
        AddSpell(typeof(SummonFireElementalScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk, Reg.SulfurousAsh);
        AddSpell(typeof(SummonWaterElementalScroll), Reg.Bloodmoss, Reg.MandrakeRoot, Reg.SpidersSilk);
        int index;
        // Runebook
        index = AddCraft(typeof(Runebook), 1044294, 1041267, 45.0, 95.0, typeof(BlankScroll), 1044377, 8, 1044378);
        AddRes(index, typeof(RecallScroll), 1044445, 1, 1044253);
        AddRes(index, typeof(GateTravelScroll), 1044446, 1, 1044253);

        MarkOption = true;
    }

    private enum Reg
    {
        BlackPearl,
        Bloodmoss,
        Garlic,
        Ginseng,
        MandrakeRoot,
        Nightshade,
        SulfurousAsh,
        SpidersSilk
    }
}
