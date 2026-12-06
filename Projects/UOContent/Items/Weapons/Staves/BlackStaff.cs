using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0xDF1, 0xDF0)]
    [SerializationGenerator(0, false)]
    public partial class BlackStaff : BaseStaff
    {
        [Constructible]
        public BlackStaff() : base(0xDF0)
        {
        }

        public override double DefaultWeight => 6.0;

        public override int OldStrengthReq => 35;
        public override int OldMinDamage => 8;
        public override int OldMaxDamage => 33;
        public override int OldSpeed => 35;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 70;
    }
}
