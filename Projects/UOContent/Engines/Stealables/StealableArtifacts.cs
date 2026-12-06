using System;
using System.Collections.Generic;
using Server.Items;
using Server.Logging;

namespace Server.Engines.Stealables;

public class StealableArtifacts : GenericPersistence
{
    private static readonly ILogger logger = LogFactory.GetLogger(typeof(StealableArtifacts));

    private static StealableArtifacts _stealableArtifactsPersistence;
    private static bool _enabled;
    private static Type[] _typesOfEntries;
    private static StealableInstance[] _artifacts;

    private static Timer _respawnTimer;
    private static Dictionary<Item, StealableInstance> _table;

    public static void Configure()
    {
        _stealableArtifactsPersistence = new StealableArtifacts();

        CommandSystem.Register("GenStealArties", AccessLevel.Developer, GenStealArties_OnCommand);
        CommandSystem.Register("RemoveStealArties", AccessLevel.Developer, RemoveStealArties_OnCommand);
    }

    public StealableArtifacts() : base("StealableArtifacts", 10)
    {
    }

    private static void RemoveStealableArtifacts()
    {
        _enabled = false;
        _respawnTimer?.Stop();
        _respawnTimer = null;

        if (_artifacts?.Length > 0)
        {
            foreach (var si in _artifacts)
            {
                var item = si.Item;
                if (item.Deleted == false && !item.Movable && item.Parent == null)
                {
                    item.Delete();
                }
            }
        }

        _artifacts = null;
    }

    private static void CreateStealableArtifacts()
    {
        _enabled = true;

        _artifacts = new StealableInstance[Entries.Length];
        _table ??= new Dictionary<Item, StealableInstance>(Entries.Length);

        for (var i = 0; i < Entries.Length; i++)
        {
            _artifacts[i] = new StealableInstance(Entries[i]);
        }

        _respawnTimer = Timer.DelayCall(TimeSpan.Zero, TimeSpan.FromMinutes(15.0), CheckRespawn);
    }

    public static StealableEntry[] Entries { get; } =
    {
        // Doom - Artifact rarity 1
        new(Map.Trammel, new Point3D(317, 56, -1), 72, 108, typeof(RockArtifact)),
    };

    public static Type[] TypesOfEntries
    {
        get
        {
            if (_typesOfEntries == null)
            {
                _typesOfEntries = new Type[Entries.Length];

                for (var i = 0; i < Entries.Length; i++)
                {
                    _typesOfEntries[i] = Entries[i].Type;
                }
            }

            return _typesOfEntries;
        }
    }

    private static int GetLampPostHue() =>
        Utility.RandomDouble() < 0.9 ? 0 : Utility.RandomList(0x455, 0x47E, 0x482, 0x486, 0x48F, 0x4F2, 0x58C, 0x66C);

    [Usage("GenStealArties"), Description("Generates the stealable artifacts spawner.")]
    private static void GenStealArties_OnCommand(CommandEventArgs args)
    {
        var from = args.Mobile;

        if (_enabled)
        {
            from.SendMessage("Stealable artifacts spawner already present.");
            return;
        }

        CreateStealableArtifacts();
        from.SendMessage("Stealable artifacts spawner generated.");
    }

    [Usage("RemoveStealArties")]
    [Description("Removes the stealable artifacts spawner and every not yet stolen stealable artifacts.")]
    private static void RemoveStealArties_OnCommand(CommandEventArgs args)
    {
        var from = args.Mobile;

        if (!_enabled)
        {
            from.SendMessage("Stealable artifacts spawner not present.");
            return;
        }

        RemoveStealableArtifacts();
        from.SendMessage("Stealable artifacts spawner removed.");
    }

    public static StealableInstance GetStealableInstance(Item item)
    {
        if (_enabled && _table.TryGetValue(item, out var value))
        {
            return value;
        }

        return null;
    }

    public static void CheckRespawn()
    {
        foreach (var si in _artifacts)
        {
            si.CheckRespawn();
        }
    }

    public override void Serialize(IGenericWriter writer)
    {
        writer.WriteEncodedInt(2); // version

        writer.Write(_enabled);

        if (_enabled)
        {
            writer.WriteEncodedInt(_artifacts.Length);

            for (var i = 0; i < _artifacts.Length; i++)
            {
                var si = _artifacts[i];

                writer.Write(si.Item);
                writer.WriteAnchoredTime(si.NextRespawn);
            }
        }
    }

    public override void Deserialize(IGenericReader reader)
    {
        var version = reader.ReadEncodedInt();

        _enabled = version > 0 && reader.ReadBool();

        if (_enabled)
        {
            _artifacts = new StealableInstance[Entries.Length];
            _table = new Dictionary<Item, StealableInstance>(Entries.Length);

            var length = reader.ReadEncodedInt();

            for (var i = 0; i < length; i++)
            {
                var item = reader.ReadEntity<Item>();
                var nextRespawn = version >= 2 ? reader.ReadAnchoredTime() : reader.ReadDeltaTime();

                if (i < _artifacts.Length)
                {
                    var si = new StealableInstance(Entries[i], item, nextRespawn);
                    _artifacts[i] = si;

                    if (si.Item != null)
                    {
                        _table[si.Item] = si;
                    }
                }
            }

            for (var i = length; i < Entries.Length; i++)
            {
                _artifacts[i] = new StealableInstance(Entries[i]);
            }

            _enabled = _artifacts.Length > 0;

            if (_enabled)
            {
                _respawnTimer = Timer.DelayCall(TimeSpan.Zero, TimeSpan.FromMinutes(15.0), CheckRespawn);
            }
            else
            {
                _artifacts = null;
            }
        }
    }

    public class StealableEntry
    {
        public StealableEntry(Map map, Point3D location, int minDelay, int maxDelay, Type type, int hue = 0)
        {
            Map = map;
            Location = location;
            MinDelay = minDelay;
            MaxDelay = maxDelay;
            Type = type;
            Hue = hue;
        }

        public Map Map { get; }

        public Point3D Location { get; }

        public int MinDelay { get; }

        public int MaxDelay { get; }

        public Type Type { get; }

        public int Hue { get; }

        public Item CreateInstance()
        {
            try
            {
                var item = Type.CreateInstance<Item>();

                if (Hue > 0)
                {
                    item.Hue = Hue;
                }

                item.Movable = false;
                item.MoveToWorld(Location, Map);

                return item;
            }
            catch (Exception e)
            {
                logger.Warning(e, $"Failed to construct stealable artifact: {Type.FullName}");
                return null;
            }
        }
    }

    public class StealableInstance
    {
        private Item m_Item;

        public StealableInstance(StealableEntry entry) : this(entry, null, Core.Now)
        {
        }

        public StealableInstance(StealableEntry entry, Item item, DateTime nextRespawn)
        {
            m_Item = item;
            NextRespawn = nextRespawn;
            Entry = entry;
        }

        public StealableEntry Entry { get; }

        public Item Item
        {
            get => m_Item;
            set
            {
                if (m_Item != null && value == null)
                {
                    var delay = Utility.RandomMinMax(Entry.MinDelay, Entry.MaxDelay);
                    NextRespawn = Core.Now + TimeSpan.FromMinutes(delay);
                }

                if (_enabled)
                {
                    if (m_Item != null)
                    {
                        _table.Remove(m_Item);
                    }

                    if (value != null)
                    {
                        _table[value] = this;
                    }
                }

                m_Item = value;
            }
        }

        public DateTime NextRespawn { get; set; }

        public void CheckRespawn()
        {
            if (Item != null && (Item.Deleted || Item.Movable || Item.Parent != null))
            {
                Item = null;
            }

            if (Item == null && Core.Now >= NextRespawn)
            {
                Item = Entry.CreateInstance();
            }
        }
    }

    [ManualDirtyChecking]
    [TypeAlias("Server.Items.StealableArtifactsSpawner")]
    [Obsolete("Deprecated in favor of the static system. Only used for legacy deserialization")]
    public class StealableArtifactsSpawner : Item
    {
        private StealableArtifactsSpawner()
        {
            Delete();
        }

        public StealableArtifactsSpawner(Serial serial) : base(serial)
        {
        }

        public override void Serialize(IGenericWriter writer)
        {
        }

        public override void Deserialize(IGenericReader reader)
        {
            base.Deserialize(reader);

            _stealableArtifactsPersistence.Deserialize(reader);

            Timer.DelayCall(Delete);
        }
    }
}
