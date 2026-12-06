using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0xF4D, 0xF4E)]
    [SerializationGenerator(0, false)]
    public partial class Bardiche : BasePoleArm
    {
        [Constructible]
        public Bardiche() : base(0xF4D)
        {
        }

        public override double DefaultWeight => 7.0;

        public override int OldStrengthReq => 40;
        public override int OldMinDamage => 5;
        public override int OldMaxDamage => 43;
        public override int OldSpeed => 26;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 100;
    }
}
