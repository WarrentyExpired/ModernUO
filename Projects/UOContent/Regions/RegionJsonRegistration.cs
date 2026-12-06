namespace Server.Regions;

public static class RegionJsonRegistration
{
    public static void Configure()
    {
        RegionJsonSerializer.Register<BaseRegion>();
        RegionJsonSerializer.Register<TownRegion>();
        RegionJsonSerializer.Register<DungeonRegion>();
        RegionJsonSerializer.Register<GuardedRegion>();

        // Travel registricted regions
        RegionJsonSerializer.Register<GreenAcresRegion>();
        RegionJsonSerializer.Register<JailRegion>();
        RegionJsonSerializer.Register<NoHousingRegion>();
        RegionJsonSerializer.Register<NoHousingGuardedRegion>();
        RegionJsonSerializer.Register<NoTravelSpellsAllowedRegion>();
    }
}
