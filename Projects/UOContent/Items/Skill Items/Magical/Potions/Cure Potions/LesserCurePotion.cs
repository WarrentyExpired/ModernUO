using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class LesserCurePotion : BaseCurePotion
{
    private static readonly CureLevelInfo[] _oldLevelInfo =
    {
        new(Poison.Lesser, 0.75),  // 75% chance to cure lesser poison
        new(Poison.Regular, 0.50), // 50% chance to cure regular poison
        new(Poison.Greater, 0.15)  // 15% chance to cure greater poison
    };

    [Constructible]
    public LesserCurePotion() : base(PotionEffect.CureLesser)
    {
    }

    public override CureLevelInfo[] LevelInfo => _oldLevelInfo;
}
