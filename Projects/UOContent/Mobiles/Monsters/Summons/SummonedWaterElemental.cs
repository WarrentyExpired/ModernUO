using ModernUO.Serialization;

namespace Server.Mobiles
{
    [SerializationGenerator(0, false)]
    public partial class SummonedWaterElemental : BaseCreature
    {
        [Constructible]
        public SummonedWaterElemental() : base(AIType.AI_Mage)
        {
            Body = 16;
            BaseSoundID = 278;


                SetStr(126, 155);
                SetDex(66, 85);
                SetInt(101, 125);

                SetHits(76, 93);

                SetDamage(7, 9);

                SetDamageType(ResistanceType.Physical, 100);

                SetResistance(ResistanceType.Physical, 35, 45);
                SetResistance(ResistanceType.Fire, 10, 25);
                SetResistance(ResistanceType.Cold, 10, 25);
                SetResistance(ResistanceType.Poison, 60, 70);
                SetResistance(ResistanceType.Energy, 5, 10);

                SetSkill(SkillName.EvalInt, 60.1, 75.0);
                SetSkill(SkillName.Magery, 60.1, 75.0);
                SetSkill(SkillName.MagicResist, 100.1, 115.0);
                SetSkill(SkillName.Tactics, 50.1, 70.0);
                SetSkill(SkillName.Wrestling, 50.1, 70.0);

            VirtualArmor = 40;
            ControlSlots = 3;
            CanSwim = true;
        }

        public override bool DeleteCorpseOnDeath => Summoned;

        public override string CorpseName => "a water elemental corpse";
        public override string DefaultName => "a water elemental";

        public override bool BleedImmune => true;

        public override double DispelDifficulty => 117.5;
        public override double DispelFocus => 45.0;
    }
}
