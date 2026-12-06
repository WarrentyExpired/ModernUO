using System;
using System.Collections.Generic;
using ModernUO.Serialization;
using Server.Commands;
using Server.Engines.Craft;
using Server.Ethics;
using Server.Mobiles;
using Server.Multis;
using Server.Network;
using Server.Spells;
using Server.Systems.FeatureFlags;
using Server.Targeting;

namespace Server.Items;

public enum SpellbookType
{
    Invalid = -1,
    Regular
}

public enum BookQuality
{
    Regular,
    Exceptional
}

[SerializationGenerator(0, false)]
public partial class Spellbook : Item, ICraftable
{
    private static readonly Dictionary<Mobile, List<Spellbook>> _table = new();

    [InvalidateProperties]
    [SerializableField(0)]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private BookQuality _quality;

    [InvalidateProperties]
    [SerializableField(1)]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private string _engravedText;

    [InvalidateProperties]
    [SerializableField(2)]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private string _crafter;

    [InvalidateProperties]
    [SerializableField(3)]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private int _spellCount;

    [Constructible]
    public Spellbook(ulong content = 0, int itemID = 0xEFA) : base(itemID)
    {
        Layer = Layer.OneHanded;
        LootType = LootType.Blessed;

        // The setter is calculating the spell count
        Content = content;
    }

    public override double DefaultWeight => 3.0;

    public override bool DisplayWeight => false;

    public virtual SpellbookType SpellbookType => SpellbookType.Regular;
    public virtual int BookOffset => 0;
    public virtual int BookCount => 64;

    [SerializableField(4, fieldChanged: nameof(OnContentChanged))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private ulong _content;

    private void OnContentChanged(ulong oldValue, ulong newValue)
    {
        // This assignment will mark it as dirty
        SpellCount = 0;
        while (newValue > 0)
        {
            _spellCount += (int)(newValue & 0x1);
            newValue >>= 1;
        }
    }

    public override bool DisplayLootType => false;

    public virtual int OnCraft(
        int quality, bool makersMark, Mobile from, CraftSystem craftSystem, Type typeRes,
        BaseTool tool, CraftItem craftItem, int resHue
    )
    {
        if (makersMark)
        {
            Crafter = from.RawName;
        }

        Quality = (BookQuality)(quality - 1);
        return quality;
    }

    public static void Configure()
    {
        CommandSystem.Register("AllSpells", AccessLevel.GameMaster, AllSpells_OnCommand);
    }

    [Usage("AllSpells"), Description("Completely fills a targeted spellbook with scrolls.")]
    private static void AllSpells_OnCommand(CommandEventArgs e)
    {
        e.Mobile.BeginTarget(-1, false, TargetFlags.None, AllSpells_OnTarget);
        e.Mobile.SendMessage("Target the spellbook to fill.");
    }

    private static void AllSpells_OnTarget(Mobile from, object obj)
    {
        if (obj is Spellbook book)
        {
            book.Content = book.BookCount == 64 ? ulong.MaxValue : (1ul << book.BookCount) - 1;

            from.SendMessage("The spellbook has been filled.");

            CommandLogging.WriteLine(
                from,
                $"{from.AccessLevel} {CommandLogging.Format(from)} filling spellbook {CommandLogging.Format(book)}"
            );
        }
        else
        {
            from.BeginTarget(-1, false, TargetFlags.None, AllSpells_OnTarget);
            from.SendMessage("That is not a spellbook. Try again.");
        }
    }

    public static void OpenSpellbookRequest(Mobile from, int typeID)
    {
        if (!DesignContext.Check(from) || typeID != 1)
        {
            return;
        }

        var book = Find(from, -1, SpellbookType.Regular);

        book?.DisplayTo(from);
    }

    public static void TargetedSpell(Mobile from, IEntity target, int spellId)
    {
        if (!DesignContext.Check(from))
        {
            return; // They are customizing
        }

        var book = Find(from, spellId);

        if (book?.HasSpell(spellId) != true)
        {
            from.SendLocalizedMessage(500015); // You do not have that spell!
            return;
        }

        SpellRegistry.NewSpell(spellId, from, null)?.Cast();
    }

    public static void CastSpellRequest(Mobile from, int spellID, Item item)
    {
        if (!DesignContext.Check(from))
        {
            return; // They are customizing
        }

        // Early rejection by spell ID before instantiation
        if (from is PlayerMobile { AccessLevel: < AccessLevel.Administrator }
            && FeatureFlagManager.IsSpellBlocked(spellID, out var reason))
        {
            from.SendMessage(0x22, reason);
            return;
        }

        var book = item as Spellbook;

        if (book?.HasSpell(spellID) != true)
        {
            book = Find(from, spellID);
        }

        if (book?.HasSpell(spellID) == true)
        {
            var spell = SpellRegistry.NewSpell(spellID, from, null);

            if (spell != null)
            {
                spell.Cast();
            }
            else
            {
                from.SendLocalizedMessage(502345); // This spell has been temporarily disabled.
            }
        }
        else
        {
            from.SendLocalizedMessage(500015); // You do not have that spell!
        }
    }

    public static SpellbookType GetTypeForSpell(int spellID) =>
        spellID >= 0 && spellID < 64 ? SpellbookType.Regular : SpellbookType.Invalid;

    public static Spellbook FindRegular(Mobile from) => Find(from, -1, SpellbookType.Regular);

    public static Spellbook Find(Mobile from, int spellID) => Find(from, spellID, GetTypeForSpell(spellID));

    public static Spellbook Find(Mobile from, int spellID, SpellbookType type)
    {
        if (from == null)
        {
            return null;
        }

        if (from.Deleted)
        {
            _table.Remove(from);
            return null;
        }

        var searchAgain = false;

        if (!_table.TryGetValue(from, out var list))
        {
            _table[from] = list = FindAllSpellbooks(from);
        }
        else
        {
            searchAgain = true;
        }

        var book = FindSpellbookInList(list, from, spellID, type);

        if (book == null && searchAgain)
        {
            _table[from] = list = FindAllSpellbooks(from);

            book = FindSpellbookInList(list, from, spellID, type);
        }

        return book;
    }

    public static Spellbook FindSpellbookInList(List<Spellbook> list, Mobile from, int spellID, SpellbookType type)
    {
        var pack = from.Backpack;

        for (var i = list.Count - 1; i >= 0; --i)
        {
            if (i >= list.Count)
            {
                continue;
            }

            var book = list[i];

            if (!book.Deleted && (book.Parent == from || pack != null && book.Parent == pack) &&
                ValidateSpellbook(book, spellID, type))
            {
                return book;
            }

            list.RemoveAt(i);
        }

        return null;
    }

    public static List<Spellbook> FindAllSpellbooks(Mobile from)
    {
        var list = new List<Spellbook>();

        var spellbook = FindEquippedSpellbook(from);

        if (spellbook != null)
        {
            list.Add(spellbook);
        }

        var pack = from.Backpack;

        for (var i = 0; i < pack?.Items.Count; ++i)
        {
            if (pack.Items[i] is Spellbook sp)
            {
                list.Add(sp);
            }
        }

        return list;
    }

    public static Spellbook FindEquippedSpellbook(Mobile from) => from.FindItemOnLayer<Spellbook>(Layer.OneHanded);

    public static bool ValidateSpellbook(Spellbook book, int spellID, SpellbookType type) =>
        book.SpellbookType == type && (spellID == -1 || book.HasSpell(spellID));

    public override bool AllowSecureTrade(Mobile from, Mobile to, Mobile newOwner, bool accepted) =>
        Ethic.CheckTrade(from, to, newOwner, this) && base.AllowSecureTrade(from, to, newOwner, accepted);

    public override bool CanEquip(Mobile from) =>
        Ethic.CheckEquip(from, this) && from.CanBeginAction<BaseWeapon>() && base.CanEquip(from);

    public override bool AllowEquippedCast(Mobile from) => true;

    public override bool OnDragDrop(Mobile from, Item dropped)
    {
        if (dropped is not SpellScroll scroll)
        {
            return false;
        }

        var type = GetTypeForSpell(scroll.SpellID);

        if (type != SpellbookType)
        {
            return false;
        }

        if (HasSpell(scroll.SpellID))
        {
            from.SendLocalizedMessage(500179); // That spell is already present in that spellbook.
            return false;
        }

        var val = scroll.SpellID - BookOffset;

        if (val >= 0 && val < BookCount)
        {
            _content |= (ulong)1 << val;
            ++SpellCount;

            InvalidateProperties();

            scroll.Consume();

            from.SendSound(0x249, GetWorldLocation());
            return scroll.Deleted;
        }

        return false;
    }

    public bool HasSpell(int spellID)
    {
        spellID -= BookOffset;

        return spellID >= 0 && spellID < BookCount && (_content & ((ulong)1 << spellID)) != 0;
    }

    public void DisplayTo(Mobile to)
    {
        // The client must know about the spellbook or it will crash!
        var ns = to.NetState;

        if (ns.CannotSendPackets())
        {
            return;
        }

        if (Parent == null)
        {
            SendWorldPacketTo(to.NetState);
        }
        else if (Parent is Item)
        {
            to.NetState.SendContainerContentUpdate(this);
        }
        else if (Parent is Mobile)
        {
            to.NetState.SendEquipUpdate(this);
        }

        to.NetState.SendDisplaySpellbook(Serial);
        to.NetState.SendSpellbookContent(Serial, ItemID, BookOffset + 1, _content);
    }

    public override void GetProperties(IPropertyList list)
    {
        base.GetProperties(list);

        if (_quality == BookQuality.Exceptional)
        {
            list.Add(1063341); // exceptional
        }

        if (_engravedText != null)
        {
            list.Add(1072305, _engravedText); // Engraved: ~1_INSCRIPTION~
        }

        if (_crafter != null)
        {
            list.Add(1050043, _crafter); // crafted by ~1_NAME~
        }

        list.Add(1042886, _spellCount); // ~1_NUMBERS_OF_SPELLS~ Spells
    }

    public override void OnDoubleClick(Mobile from)
    {
        var pack = from.Backpack;

        if (Parent == from || pack != null && Parent == pack)
        {
            DisplayTo(from);
        }
        else
        {
            from.SendLocalizedMessage(
                500207
            ); // The spellbook must be in your backpack (and not in a container within) to open.
        }
    }
}
