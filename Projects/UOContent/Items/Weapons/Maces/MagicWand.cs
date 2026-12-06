using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(0, false)]
    public partial class MagicWand : BaseBashing
    {
        [Constructible]
        public MagicWand() : base(0xDF2)
        {
        }

        public override double DefaultWeight => 1.0;

        public override int OldStrengthReq => 0;
        public override int OldMinDamage => 2;
        public override int OldMaxDamage => 6;
        public override int OldSpeed => 35;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 110;
    }
}
