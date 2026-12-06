using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0x143B, 0x143A)]
    [SerializationGenerator(0, false)]
    public partial class Maul : BaseBashing
    {
        [Constructible]
        public Maul() : base(0x143B)
        {
        }

        public override double DefaultWeight => 10.0;

        public override int OldStrengthReq => 20;
        public override int OldMinDamage => 10;
        public override int OldMaxDamage => 30;
        public override int OldSpeed => 30;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 70;
    }
}
