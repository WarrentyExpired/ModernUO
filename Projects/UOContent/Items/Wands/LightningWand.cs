using ModernUO.Serialization;
using Server.Spells.Fourth;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class LightningWand : BaseWand
{
    [Constructible]
    public LightningWand() : base(WandEffect.Lightning, 5, 20)
    {
    }

    public override void OnWandUse(Mobile from)
    {
        Cast(new LightningSpell(from, this));
    }
}
