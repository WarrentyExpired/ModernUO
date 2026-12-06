using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class GreaterHealPotion : BaseHealPotion
{
    [Constructible]
    public GreaterHealPotion() : base(PotionEffect.HealGreater)
    {
    }

    public override int MinHeal => 9;
    public override int MaxHeal => 30;
    public override double Delay => 10.0;
}
