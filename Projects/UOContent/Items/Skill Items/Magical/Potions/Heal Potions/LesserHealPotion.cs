using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class LesserHealPotion : BaseHealPotion
{
    [Constructible]
    public LesserHealPotion() : base(PotionEffect.HealLesser)
    {
    }

    public override int MinHeal => 3;
    public override int MaxHeal => 10;
    public override double Delay => 10.0;
}
