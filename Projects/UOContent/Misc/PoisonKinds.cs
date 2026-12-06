namespace Server;

public static class PoisonKinds
{
    private static Poison _lesser;
    private static Poison _regular;
    private static Poison _greater;
    private static Poison _deadly;
    private static Poison _lethal;

    extension(Poison poison)
    {
        public static Poison Lesser => _lesser ??= Poison.GetPoison("Lesser");
        public static Poison Regular => _regular ??= Poison.GetPoison("Regular");
        public static Poison Greater => _greater ??= Poison.GetPoison("Greater");
        public static Poison Deadly => _deadly ??= Poison.GetPoison("Deadly");
        public static Poison Lethal => _lethal ??= Poison.GetPoison("Lethal");

        public static Poison GetPoison(int level)
        {
            for (var i = 0; i < Poison.Poisons.Count; ++i)
            {
                var p = Poison.Poisons[i];

                if (p.Family == PoisonFamily.Standard && p.Level == level)
                {
                    return p;
                }
            }

            return null;
        }

        public static Poison GetPoisonByFamilyAndLevel(PoisonFamily family, int level)
        {
            for (var i = 0; i < Poison.Poisons.Count; ++i)
            {
                var p = Poison.Poisons[i];

                if (p.Family == family && p.Level == level)
                {
                    return p;
                }
            }

            return null;
        }
    }

    [CallPriority(10)]
    public static void Configure()
    {
        Poison.Register(new PoisonImpl("Lesser", 0, 0, 4, 26, 2.5, 3.5, 3.0, 10, 2));
        Poison.Register(new PoisonImpl("Regular", 1, 1, 5, 26, 3.125, 3.5, 3.0, 10, 2));
        Poison.Register(new PoisonImpl("Greater", 2, 2, 6, 26, 6.25, 3.5, 3.0, 10, 2));
        Poison.Register(new PoisonImpl("Deadly", 3, 3, 7, 26, 12.5, 3.5, 4.0, 10, 2));
        Poison.Register(new PoisonImpl("Lethal", 4, 4, 9 , 26, 25.0, 3.5, 5.0, 10, 2));
    }
}
