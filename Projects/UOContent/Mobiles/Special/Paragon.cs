using System;
using Server.Items;

namespace Server.Mobiles;

public static class Paragon
{
    public const double ChestChance = 0.10;               // Chance that a paragon will carry a paragon chest
    public const double ChocolateIngredientChance = 0.20; // Chance that a paragon will drop a chocolatiering ingredient

    public static Map[] Maps =
    {
        Map.Ilshenar
    };

    private static readonly TimeSpan FastRegenRate = TimeSpan.FromSeconds(0.5);
    private static readonly TimeSpan CPUSaverRate = TimeSpan.FromSeconds(2);

    public static Type[] Artifacts =
    {
    };

    public static int Hue = 0x501; // Paragon hue

    // Buffs
    public const double HitsBuff = 5.0;
    public const double StrBuff = 1.05;
    public const double IntBuff = 1.20;
    public const double DexBuff = 1.20;
    public const double SkillsBuff = 1.20;
    public const double SpeedBuff = 1.20;
    public const double FameBuff = 1.40;
    public const double KarmaBuff = 1.40;
    public const int DamageBuff = 5;

    public static void Convert(BaseCreature bc)
    {
        if (bc.IsParagon)
        {
            return;
        }

        bc.Hue = Hue;

        if (bc.HitsMaxSeed >= 0)
        {
            bc.HitsMaxSeed = (int)(bc.HitsMaxSeed * HitsBuff);
        }

        bc.RawStr = (int)(bc.RawStr * StrBuff);
        bc.RawInt = (int)(bc.RawInt * IntBuff);
        bc.RawDex = (int)(bc.RawDex * DexBuff);

        bc.Hits = bc.HitsMax;
        bc.Mana = bc.ManaMax;
        bc.Stam = bc.StamMax;

        for (var i = 0; i < bc.Skills.Length; i++)
        {
            var skill = bc.Skills[i];

            if (skill.Base > 0.0)
            {
                skill.Base *= SkillsBuff;
            }
        }

        bc.PassiveSpeed /= SpeedBuff;
        bc.ActiveSpeed /= SpeedBuff;
        bc.ScaleMoveSpeed(1.0 / SpeedBuff);
        bc.CurrentSpeed = bc.PassiveSpeed;

        bc.DamageMin += DamageBuff;
        bc.DamageMax += DamageBuff;

        if (bc.Fame > 0)
        {
            bc.Fame = (int)(bc.Fame * FameBuff);
        }

        if (bc.Fame > 32000)
        {
            bc.Fame = 32000;
        }

        // TODO: Mana regeneration rate = Sqrt( buffedFame ) / 4

        if (bc.Karma != 0)
        {
            bc.Karma = (int)(bc.Karma * KarmaBuff);

            if (bc.Karma.Abs() > 32000)
            {
                bc.Karma = 32000 * Math.Sign(bc.Karma);
            }
        }

        new ParagonStamRegen(bc).Start();
    }

    public static void UnConvert(BaseCreature bc)
    {
        if (!bc.IsParagon)
        {
            return;
        }

        bc.Hue = 0;

        if (bc.HitsMaxSeed >= 0)
        {
            bc.HitsMaxSeed = (int)(bc.HitsMaxSeed / HitsBuff);
        }

        bc.RawStr = (int)(bc.RawStr / StrBuff);
        bc.RawInt = (int)(bc.RawInt / IntBuff);
        bc.RawDex = (int)(bc.RawDex / DexBuff);

        bc.Hits = bc.HitsMax;
        bc.Mana = bc.ManaMax;
        bc.Stam = bc.StamMax;

        for (var i = 0; i < bc.Skills.Length; i++)
        {
            var skill = bc.Skills[i];

            if (skill.Base > 0.0)
            {
                skill.Base /= SkillsBuff;
            }
        }

        bc.PassiveSpeed *= SpeedBuff;
        bc.ActiveSpeed *= SpeedBuff;
        bc.ScaleMoveSpeed(SpeedBuff);
        bc.SnapSpeedsToTable(); // an ulp of scaling drift must not read as hand-tuned
        bc.CurrentSpeed = bc.PassiveSpeed;

        bc.DamageMin -= DamageBuff;
        bc.DamageMax -= DamageBuff;

        if (bc.Fame > 0)
        {
            bc.Fame = (int)(bc.Fame / FameBuff);
        }

        if (bc.Karma != 0)
        {
            bc.Karma = (int)(bc.Karma / KarmaBuff);
        }
    }

    public static bool CheckConvert(BaseCreature bc) => false;

    public static bool CheckConvert(BaseCreature bc, Point3D location, Map m) => false;

    public static bool CheckArtifactChance(Mobile m, BaseCreature bc)
    {
        return false;
    }

    public static void GiveArtifactTo(Mobile m)
    {
    }

    private class ParagonStamRegen : Timer
    {
        private readonly BaseCreature m_Owner;

        public ParagonStamRegen(Mobile m) : base(FastRegenRate, FastRegenRate) => m_Owner = m as BaseCreature;

        protected override void OnTick()
        {
            if (!m_Owner.Deleted && m_Owner.IsParagon && m_Owner.Map != Map.Internal)
            {
                m_Owner.Stam++;

                Delay = Interval = m_Owner.Stam < m_Owner.StamMax * .75 ? FastRegenRate : CPUSaverRate;
            }
            else
            {
                Stop();
            }
        }
    }
}
