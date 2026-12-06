using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0x13b4, 0x13b3)]
    [SerializationGenerator(0, false)]
    public partial class Club : BaseBashing
    {
        [Constructible]
        public Club() : base(0x13B4)
        {
        }

        public override double DefaultWeight => 9.0;

        public override int OldStrengthReq => 10;
        public override int OldMinDamage => 8;
        public override int OldMaxDamage => 24;
        public override int OldSpeed => 40;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 40;
    }
}
