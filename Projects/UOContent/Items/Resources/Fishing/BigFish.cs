using System;
using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(1, false)]
public partial class BigFish : Item, ICarvable
{
    [InvalidateProperties]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    [SerializableField(0)]
    private Mobile _fisher;

    [Constructible]
    public BigFish() : base(0x09CC)
    {
        // TODO: Find correct formula.  max on OSI currently 200, OSI dev says it's not 200 as max, and ~ 1/1,000,000 chance to get highest
        Weight = 100;
        Hue = Utility.RandomBool() ? 0x847 : 0x58C;
    }

    public override int LabelNumber => 1041112; // a big fish

    public void Carve(Mobile from, Item item)
    {
        var steaks = Math.Max(16, (int)Weight) / 4;
        ScissorHelper(from, new RawFishSteak(), steaks, false);
    }

    public override void GetProperties(IPropertyList list)
    {
        base.GetProperties(list);
    }

    private void Deserialize(IGenericReader reader, int version)
    {
        Weight = Utility.RandomMinMax(3, 200);
    }
}
