namespace Server;

public static class AOS
{
    public static int Scale(int input, int percent) => input * percent / 100;

    public static int Damage(
        Mobile m, int damage, bool ignoreArmor, int phys, int fire, int cold, int pois, int nrgy,
        int chaos = 0, int direct = 0, bool keepAlive = false, bool archer = false, bool deathStrike = false
    ) => Damage(m, null, damage, ignoreArmor, phys, fire, cold, pois, nrgy, chaos, direct, keepAlive, archer, deathStrike);

    public static int Damage(Mobile m, int damage, int phys, int fire, int cold, int pois, int nrgy) =>
        Damage(m, null, damage, false, phys, fire, cold, pois, nrgy);

    public static int Damage(
        Mobile m, Mobile from, int damage, int phys, int fire, int cold, int pois, int nrgy,
        int chaos = 0, int direct = 0, bool keepAlive = false, bool archer = false, bool deathStrike = false
    ) => Damage(m, from, damage, false, phys, fire, cold, pois, nrgy, chaos, direct, keepAlive, archer, deathStrike);

    public static int Damage(
        Mobile m, Mobile from, int damage, bool ignoreArmor, int phys, int fire, int cold, int pois, int nrgy,
        int chaos = 0, int direct = 0, bool keepAlive = false, bool archer = false, bool deathStrike = false
    )
    {
        if (m == null || m.Deleted || !m.Alive || damage <= 0)
        {
            return 0;
        }

        if (keepAlive && damage >= m.Hits)
        {
            damage = m.Hits - 1;
        }

        if (damage <= 0)
        {
            return 0;
        }

        m.Damage(damage, from);
        return damage;
    }
}
