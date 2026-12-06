using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(0, false)]
    public partial class GlacialStaff : BlackStaff
    {
        [Constructible]
        public GlacialStaff()
        {
            Hue = 0x480;
        }

        // TODO: Pre-AoS stuff
        public override int LabelNumber => 1017413; // Glacial Staff
    }
}
