using ModernUO.Serialization;
using Server.Collections;
using Server.ContextMenus;
using Server.Items;

namespace Server.Mobiles
{
    [SerializationGenerator(0, false)]
    public partial class TinkerGuildmaster : BaseGuildmaster
    {
        [Constructible]
        public TinkerGuildmaster() : base("tinker")
        {
            SetSkill(SkillName.Lockpicking, 65.0, 88.0);
            SetSkill(SkillName.Tinkering, 90.0, 100.0);
            SetSkill(SkillName.RemoveTrap, 85.0, 100.0);
        }

        public override NpcGuild NpcGuild => NpcGuild.TinkersGuild;

        public override void AddCustomContextEntries(Mobile from, ref PooledRefList<ContextMenuEntry> list)
        {
            base.AddCustomContextEntries(from, ref list);
        }

        private class RechargeEntry : ContextMenuEntry
        {
            public RechargeEntry() : base(6271, 6)
            {
            }

            public override void OnClick(Mobile from, IEntity target)
            {
            }
        }
    }
}
