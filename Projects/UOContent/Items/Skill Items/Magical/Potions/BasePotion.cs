using System;
using ModernUO.Serialization;
using Server.Engines.ConPVP;
using Server.Engines.Craft;

namespace Server.Items;

public enum PotionEffect
{
    Nightsight,
    CureLesser,
    Cure,
    CureGreater,
    Agility,
    AgilityGreater,
    Strength,
    StrengthGreater,
    PoisonLesser,
    Poison,
    PoisonGreater,
    PoisonDeadly,
    Refresh,
    RefreshTotal,
    HealLesser,
    Heal,
    HealGreater,
    ExplosionLesser,
    Explosion,
    ExplosionGreater
}

[SerializationGenerator(2, false)]
public abstract partial class BasePotion : Item, ICraftable, ICommodity
{
    [InvalidateProperties]
    [SerializableField(0)]
    private PotionEffect _potionEffect;

    public BasePotion(int itemID, PotionEffect effect) : base(itemID)
    {
        _potionEffect = effect;

        Stackable = false;
    }

    public override double DefaultWeight => 1.0;

    public override int LabelNumber => 1041314 + (int)_potionEffect;

    public virtual bool RequireFreeHand => true;

    public virtual bool IsThrowablePotion => false;

    int ICommodity.DescriptionNumber => LabelNumber;
    bool ICommodity.IsDeedable => false;

    public int OnCraft(
        int quality,
        bool makersMark,
        Mobile from,
        CraftSystem craftSystem,
        Type typeRes,
        BaseTool tool,
        CraftItem craftItem,
        int resHue
    )
    {
        if (craftSystem is DefAlchemy)
        {
            var pack = from.Backpack;

            if (pack != null)
            {
                using var queue = pack.EnumerateItemsByType<PotionKeg>();
                foreach (var keg in queue)
                {
                    if (keg.Held is <= 0 or >= 100)
                    {
                        continue;
                    }

                    if (keg.Type != PotionEffect)
                    {
                        continue;
                    }

                    ++keg.Held;

                    Consume();
                    from.AddToBackpack(new Bottle());

                    return -1; // signal placed in keg
                }
            }
        }

        return 1;
    }

    public static bool HasFreeHand(Mobile m)
    {
        var handOne = m.FindItemOnLayer(Layer.OneHanded);
        var handTwo = m.FindItemOnLayer(Layer.TwoHanded);

        if (handTwo is BaseWeapon)
        {
            handOne = handTwo;
        }

        return handOne == null || handTwo == null;
    }

    public override void OnDoubleClick(Mobile from)
    {
        if (!CanDrink(from))
        {
            return;
        }

        var pot = this;

        if (IsThrowablePotion && Amount > 1)
        {
            pot = GetType().CreateInstance<BasePotion>();

            Amount--;

            if (from.Backpack?.Deleted == false)
            {
                from.Backpack.DropItem(pot);
            }
            else
            {
                pot.MoveToWorld(from.Location, from.Map);
            }
        }

        pot.Drink(from);
    }

    private void Deserialize(IGenericReader reader, int version)
    {
        _potionEffect = (PotionEffect)reader.ReadInt();
    }

    public virtual bool CanDrink(Mobile from)
    {
        if (!Movable)
        {
            return false;
        }

        if (!from.InRange(GetWorldLocation(), 1))
        {
            from.SendLocalizedMessage(502138); // That is too far away for you to use
            return false;
        }

        if (RequireFreeHand && !HasFreeHand(from))
        {
            from.SendLocalizedMessage(502172); // You must have a free hand to drink a potion.
            return false;
        }

        return true;
    }

    public abstract void Drink(Mobile from);

    public void PlayDrinkEffect(Mobile m)
    {
        m.RevealingAction();
        m.PlaySound(0x2D6);

        if (!DuelContext.IsFreeConsume(m))
        {
            Consume();
            m.AddToBackpack(new Bottle());
        }

        if (m.Body.IsHuman && !m.Mounted)
        {
            m.Animate(34, 5, 1, true, false, 0);
        }
    }

    public static TimeSpan Scale(Mobile m, TimeSpan v) => v;

    public static double Scale(Mobile m, double v) => v;

    public static int Scale(Mobile m, int v) => v;

    public override bool StackWith(Mobile from, Item dropped, bool playSound) =>
        dropped is BasePotion potion && potion._potionEffect == _potionEffect &&
        base.StackWith(from, potion, playSound);
}
