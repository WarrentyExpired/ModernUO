using System;

namespace Server.Spells.First
{
    public class ReactiveArmorSpell : MagerySpell
    {
        private static readonly SpellInfo _info = new(
            "Reactive Armor",
            "Flam Sanct",
            236,
            9011,
            Reagent.Garlic,
            Reagent.SpidersSilk,
            Reagent.SulfurousAsh
        );

        public ReactiveArmorSpell(Mobile caster, Item scroll = null) : base(caster, scroll, _info)
        {
        }

        public override SpellCircle Circle => SpellCircle.First;

        public static void HandleMeleeHit(Mobile attacker, Mobile defender, ref int damage)
        {
            // UOR / LBR: damage absorption pool
            var absorb = defender.MeleeDamageAbsorb;

            if (absorb <= 0)
            {
                return;
            }

            if (absorb > damage)
            {
                var react = Math.Max(damage / 5, 1);

                defender.MeleeDamageAbsorb -= damage;
                damage = 0;

                attacker.Damage(react, defender);

                attacker.PlaySound(0x1F1);
                attacker.FixedEffect(0x374A, 10, 16);
            }
            else
            {
                defender.MeleeDamageAbsorb = 0;
                defender.SendLocalizedMessage(1005556); // Your reactive armor spell has been nullified.
                DefensiveSpell.Nullify(defender);
            }
        }

        public override bool CheckCast()
        {
            if (Caster.MeleeDamageAbsorb > 0)
            {
                Caster.SendLocalizedMessage(1005559); // This spell is already in effect.
                return false;
            }

            if (!Caster.CanBeginAction<DefensiveSpell>())
            {
                Caster.SendLocalizedMessage(1005385); // The spell will not adhere to you at this time.
                return false;
            }

            return true;
        }

        public override void OnCast()
        {
            if (Caster.MeleeDamageAbsorb > 0)
            {
                Caster.SendLocalizedMessage(1005559); // This spell is already in effect.
            }
            else if (!Caster.CanBeginAction<DefensiveSpell>())
            {
                Caster.SendLocalizedMessage(1005385); // The spell will not adhere to you at this time.
            }
            else if (CheckSequence())
            {
                if (Caster.BeginAction<DefensiveSpell>())
                {
                    var value = Math.Clamp((int)(Caster.Skills.Magery.Value + Caster.Skills.Meditation.Value + Caster.Skills.Inscribe.Value) / 3, 1, 75);

                    Caster.MeleeDamageAbsorb = value;

                    Caster.FixedParticles(0x376A, 9, 32, 5008, EffectLayer.Waist);
                    Caster.PlaySound(0x1F2);
                }
                else
                {
                    Caster.SendLocalizedMessage(1005385); // The spell will not adhere to you at this time.
                }
            }

            FinishSequence();
        }
    }
}
