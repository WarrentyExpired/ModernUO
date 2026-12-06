using System;
using ModernUO.Serialization;

namespace Server.Items
{
    [Flippable(0xF50, 0xF4F)]
    [SerializationGenerator(0, false)]
    public partial class Crossbow : BaseRanged
    {
        [Constructible]
        public Crossbow() : base(0xF50)
        {
            Layer = Layer.TwoHanded;
            Resource = CraftResource.RegularWood;
        }

        public override double DefaultWeight => 7.0;
        public override int EffectID => 0x1BFE;
        public override Type AmmoType => typeof(Bolt);
        public override Item Ammo => new Bolt();

        public override int OldStrengthReq => 30;
        public override int OldMinDamage => 8;
        public override int OldMaxDamage => 43;
        public override int OldSpeed => 18;

        public override int DefMaxRange => 8;

        public override int InitMinHits => 31;
        public override int InitMaxHits => 80;
    }
}
