using System;
using Server.Items;

namespace Server.Misc
{
    public static class RegenRates
    {
        [CallPriority(10)]
        public static void Configure()
        {
            Mobile.DefaultHitsRate = TimeSpan.FromSeconds(11.0);
            Mobile.DefaultStamRate = TimeSpan.FromSeconds(7.0);
            Mobile.DefaultManaRate = TimeSpan.FromSeconds(7.0);

            Mobile.ManaRegenRateHandler = Mobile_ManaRegenRate;
        }

        private static void CheckBonusSkill(Mobile m, int cur, int max, SkillName skill)
        {
            if (!m.Alive)
            {
                return;
            }

            var n = (double)cur / max;
            var v = Math.Sqrt(m.Skills[skill].Value * 0.005);

            n *= 1.0 - v;
            n += v;

            m.CheckSkill(skill, n);
        }

        private static TimeSpan Mobile_ManaRegenRate(Mobile from)
        {
            if (from.Skills == null)
            {
                return Mobile.DefaultManaRate;
            }

            if (!from.Meditating)
            {
                CheckBonusSkill(from, from.Mana, from.ManaMax, SkillName.Meditation);
            }

            var armorPenalty = GetArmorOffset(from);
            var medPoints = (from.Int + from.Skills.Meditation.Value) * 0.5;

            var rate = medPoints switch
            {
                <= 0   => 7.0,
                <= 100 => 7.0 - 239 * medPoints / 2400 + 19 * medPoints * medPoints / 48000,
                < 120  => 1.0,
                _      => 0.75
            };

            rate += armorPenalty;

            if (from.Meditating)
            {
                rate *= 0.5;
            }

            rate = Math.Clamp(rate, 0.5, 7.0);

            return TimeSpan.FromSeconds(rate);
        }

        public static double GetArmorOffset(Mobile from)
        {
            var rating = 0.0;

            rating += GetArmorMeditationValue(from.ShieldArmor as BaseArmor);
            rating += GetArmorMeditationValue(from.NeckArmor as BaseArmor);
            rating += GetArmorMeditationValue(from.HandArmor as BaseArmor);
            rating += GetArmorMeditationValue(from.HeadArmor as BaseArmor);
            rating += GetArmorMeditationValue(from.ArmsArmor as BaseArmor);
            rating += GetArmorMeditationValue(from.LegsArmor as BaseArmor);
            rating += GetArmorMeditationValue(from.ChestArmor as BaseArmor);

            return rating / 4;
        }

        private static double GetArmorMeditationValue(BaseArmor ar)
        {
            if (ar == null)
            {
                return 0.0;
            }

            return ar.MeditationAllowance switch
            {
                ArmorMeditationAllowance.None => ar.BaseArmorRatingScaled,
                ArmorMeditationAllowance.Half => ar.BaseArmorRatingScaled / 2.0,
                ArmorMeditationAllowance.All  => 0.0,
                _                             => ar.BaseArmorRatingScaled
            };
        }
    }
}
