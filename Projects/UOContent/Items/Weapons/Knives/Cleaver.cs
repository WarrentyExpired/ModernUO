using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0xEC3, 0xEC2)]
    [SerializationGenerator(0, false)]
    public partial class Cleaver : BaseKnife
    {
        [Constructible]
        public Cleaver() : base(0xEC3)
        {
        }

        public override double DefaultWeight => 2.0;

        public override int OldStrengthReq => 10;
        public override int OldMinDamage => 2;
        public override int OldMaxDamage => 13;
        public override int OldSpeed => 40;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 50;
    }
}
