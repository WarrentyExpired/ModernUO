namespace Server
{
	public static class SettingOverrides
	{
		public static void Configure()
		{
			// Example:
			// Settings.S_SaveOnCharacterLogout = true;
            // Settings.S_LineOfSight = false;
            Settings.S_MonsterMeleeDamageScalar = 1.35;
		}
	}
}
