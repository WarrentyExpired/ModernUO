using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0x1401, 0x1400)]
    [SerializationGenerator(0, false)]
    public partial class Kryss : BaseSword
    {
        [Constructible]
        public Kryss() : base(0x1401)
        {
        }

        public override double DefaultWeight => 2.0;

        public override int OldStrengthReq => 10;
        public override int OldMinDamage => 3;
        public override int OldMaxDamage => 28;
        public override int OldSpeed => 53;

        public override int DefHitSound => 0x23C;
        public override int DefMissSound => 0x238;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 90;

        public override SkillName DefSkill => SkillName.Fencing;
        public override WeaponType DefType => WeaponType.Piercing;
        public override WeaponAnimation DefAnimation => WeaponAnimation.Pierce1H;
    }
}
