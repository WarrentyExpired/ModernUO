using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0xF49, 0xF4a)]
    [SerializationGenerator(0, false)]
    public partial class Axe : BaseAxe
    {
        [Constructible]
        public Axe() : base(0xF49)
        {
        }

        public override double DefaultWeight => 4.0;

        public override int OldStrengthReq => 35;
        public override int OldMinDamage => 6;
        public override int OldMaxDamage => 33;
        public override int OldSpeed => 37;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 110;
    }
}
