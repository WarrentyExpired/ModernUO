using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(0, false)]
    [Flippable(0xf45, 0xf46)]
    public partial class ExecutionersAxe : BaseAxe
    {
        [Constructible]
        public ExecutionersAxe() : base(0xF45)
        {
        }

        public override double DefaultWeight => 8.0;

        public override int OldStrengthReq => 35;
        public override int OldMinDamage => 6;
        public override int OldMaxDamage => 33;
        public override int OldSpeed => 37;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 70;
    }
}
