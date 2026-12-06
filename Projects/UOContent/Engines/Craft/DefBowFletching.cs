using System;
using Server.Items;

namespace Server.Engines.Craft;

public class DefBowFletching : CraftSystem
{
    public static void Initialize()
    {
        CraftSystem = new DefBowFletching();
    }

    private DefBowFletching() : base(1, 1, 1.25)
    {
    }

    public override SkillName MainSkill => SkillName.Fletching;

    public override TextDefinition GumpTitle { get; } = 1044006;

    public static CraftSystem CraftSystem { get; private set; }

    public override CraftECA ECA => CraftECA.FiftyPercentChanceMinusTenPercent;

    public override double GetChanceAtMin(CraftItem item) => 0.5;

    public override int CanCraft(Mobile from, BaseTool tool, Type itemType)
    {
        if (tool?.Deleted != false || tool.UsesRemaining < 0)
        {
            return 1044038; // You have worn out your tool!
        }

        if (!BaseTool.CheckAccessible(tool, from))
        {
            return 1044263; // The tool must be on your person to use.
        }

        return 0;
    }

    public override void PlayCraftEffect(Mobile from)
    {
        // no animation
        // if (from.Body.Type == BodyType.Human && !from.Mounted)
        // from.Animate( 33, 5, 1, true, false, 0 );

        from.PlaySound(0x55);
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

    public override void InitCraftList()
    {
        int index;

        // Materials
        AddCraft(typeof(Kindling), 1044457, 1023553, 0.0, 00.0, typeof(Log), 1044041, 1, 1044351);

        index = AddCraft(typeof(Shaft), 1044457, 1027124, 0.0, 40.0, typeof(Log), 1044041, 1, 1044351);
        SetUseAllRes(index, true);

        // Ammunition
        index = AddCraft(typeof(Arrow), 1044565, 1023903, 0.0, 40.0, typeof(Shaft), 1044560, 1, 1044561);
        AddRes(index, typeof(Feather), 1044562, 1, 1044563);
        SetUseAllRes(index, true);

        index = AddCraft(typeof(Bolt), 1044565, 1027163, 0.0, 40.0, typeof(Shaft), 1044560, 1, 1044561);
        AddRes(index, typeof(Feather), 1044562, 1, 1044563);
        SetUseAllRes(index, true);
        // Weapons
        AddCraft(typeof(Bow), 1044566, 1025042, 30.0, 70.0, typeof(Log), 1044041, 7, 1044351);
        AddCraft(typeof(Crossbow), 1044566, 1023919, 60.0, 100.0, typeof(Log), 1044041, 7, 1044351);
        AddCraft(typeof(HeavyCrossbow), 1044566, 1025117, 80.0, 120.0, typeof(Log), 1044041, 10, 1044351);
        MarkOption = true;
        Repair = false;

        SetSubRes(typeof(Log), 1072643);

        /*
        AddSubRes(typeof(Log), 1072643, 0.0, 1044041, 1072652);
        AddSubRes(typeof(OakLog), 1072644, 65.0, 1044041, 1072652);
        AddSubRes(typeof(AshLog), 1072645, 80.0, 1044041, 1072652);
        AddSubRes(typeof(YewLog), 1072646, 95.0, 1044041, 1072652);
        AddSubRes(typeof(HeartwoodLog), 1072647, 100.0, 1044041, 1072652);
        AddSubRes(typeof(BloodwoodLog), 1072648, 100.0, 1044041, 1072652);
        AddSubRes(typeof(FrostwoodLog), 1072649, 100.0, 1044041, 1072652);
        */
    }
}
