using System;
using Server.Items;
using Server.Mobiles;

namespace Server.SkillHandlers
{
    // Stealth cannot be static because its used as a generic for CanBeginAction.
#pragma warning disable CA1052 // Static holder types should be Static or NotInheritable
    public class Stealth
    {
        public static double HidingRequirement => 80.0;

        // TODO: Move to configuration
        public static int[,] ArmorTable { get; } =
        {
            // Gorget Glove Helmet Arms Legs Chest Shield
            /* Cloth */ { 0, 0, 0, 0, 0, 0, 0 },
            /* Leather */ { 0, 0, 0, 0, 0, 0, 0 },
            /* Studded */ { 2, 2, 0, 4, 6, 10, 0 },
            /* Bone */ { 0, 5, 10, 10, 15, 25, 0 },
            /* Spined */ { 0, 0, 0, 0, 0, 0, 0 },
            /* Horned */ { 0, 0, 0, 0, 0, 0, 0 },
            /* Barbed */ { 0, 0, 0, 0, 0, 0, 0 },
            /* Ring */ { 0, 5, 0, 10, 15, 25, 0 },
            /* Chain */ { 0, 0, 10, 0, 15, 25, 0 },
            /* Plate */ { 5, 5, 10, 10, 15, 25, 0 },
            /* Dragon */ { 5, 5, 10, 10, 15, 25, 0 },
            /* Wood */ { 5, 5, 10, 10, 15, 25, 0 },
            /* Stone */ { 5, 5, 10, 10, 15, 25, 0 }
        };

        public static void Initialize()
        {
            SkillInfo.Table[(int)SkillName.Stealth].Callback = OnUse;
        }

        public static int GetArmorRating(Mobile m) => (int)m.ArmorRating;

        public static TimeSpan OnUse(Mobile m)
        {
            if (!m.Hidden)
            {
                m.SendLocalizedMessage(502725); // You must hide first
            }
            else if (m.Skills.Hiding.Base < HidingRequirement)
            {
                m.SendLocalizedMessage(502726); // You are not hidden well enough.  Become better at hiding.
                m.RevealingAction();
            }
            else if (!m.CanBeginAction<Stealth>())
            {
                m.SendLocalizedMessage(1063086); // You cannot use this skill right now.
                m.RevealingAction();
            }
            else
            {
                var armorRating = GetArmorRating(m);

                if (armorRating >= 26)
                {
                    m.SendLocalizedMessage(502727); // You could not hope to move quietly wearing this much armor.
                    m.RevealingAction();
                }
                else if (m.CheckSkill(
                    SkillName.Stealth,
                    -20.0 + armorRating * 2,
                    80.0 + armorRating * 2
                ))
                {
                    m.AllowedStealthSteps = Math.Max((int)(m.Skills.Stealth.Value / 10.0), 1);

                    if (m is PlayerMobile pm)
                    {
                        pm.IsStealthing = true;
                    }

                    m.SendLocalizedMessage(502730); // You begin to move quietly.

                    return TimeSpan.FromSeconds(10.0);
                }
                else
                {
                    m.SendLocalizedMessage(502731); // You fail in your attempt to move unnoticed.
                    m.RevealingAction();
                }
            }

            return TimeSpan.FromSeconds(10.0);
        }
    }
#pragma warning restore CA1052 // Static holder types should be Static or NotInheritable
}
