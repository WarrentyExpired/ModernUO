using Server.Engines.Craft.T2A;
using Server.Network;

namespace Server
{
    public static class ExpansionConfiguration
    {
        public static void Configure()
        {
            ObjectPropertyList.Enabled = ServerConfiguration.GetSetting("opl.enable", true);
            var visibleDamage = ServerConfiguration.GetSetting("visibleDamage", true);
            Mobile.VisibleDamageType = visibleDamage ? VisibleDamageType.Related : VisibleDamageType.None;
            Mobile.GuildClickMessage = ServerConfiguration.GetSetting("guildClickMessage", true);
            Mobile.AsciiClickMessage = ServerConfiguration.GetSetting("asciiClickMessage", true);
            T2ACraftSystem.Enabled = ServerConfiguration.GetSetting("t2aCraftMenus", !Core.UOTD);

            Mobile.ActionDelay = ServerConfiguration.GetSetting("actionDelay", 500);

            /*if (ObjectPropertyList.Enabled)
            {
                // single click for everything is overridden to check object property list
                IncomingEntityPackets.SingleClickProps = true;
            }*/
        }
    }
}
