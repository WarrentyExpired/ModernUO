using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0x1407, 0x1406)]
    [SerializationGenerator(0, false)]
    public partial class WarMace : BaseBashing
    {
        [Constructible]
        public WarMace() : base(0x1407)
        {
        }

        public override double DefaultWeight => 17.0;

        public override int OldStrengthReq => 30;
        public override int OldMinDamage => 10;
        public override int OldMaxDamage => 30;
        public override int OldSpeed => 32;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 110;
    }
}
