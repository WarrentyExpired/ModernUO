using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class CurePotion : BaseCurePotion
{
    private static readonly CureLevelInfo[] _oldLevelInfo =
    {
        new(Poison.Lesser, 1.00),  // 100% chance to cure lesser poison
        new(Poison.Regular, 0.75), //  75% chance to cure regular poison
        new(Poison.Greater, 0.50), //  50% chance to cure greater poison
        new(Poison.Deadly, 0.15)   //  15% chance to cure deadly poison
    };

    [Constructible]
    public CurePotion() : base(PotionEffect.Cure)
    {
    }

    public override CureLevelInfo[] LevelInfo => _oldLevelInfo;
}
