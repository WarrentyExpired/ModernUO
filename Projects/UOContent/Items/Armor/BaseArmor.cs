using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ModernUO.Serialization;
using Server.Engines.Craft;
using Server.Ethics;
using Server.Factions;
using Server.Network;
using Server.Text;
using AMA = Server.Items.ArmorMeditationAllowance;
using AMT = Server.Items.ArmorMaterialType;

namespace Server.Items
{
    [SerializationGenerator(0)]
    public abstract partial class BaseArmor
        : Item, IScissorable, IFactionItem, ICraftable, IWearableDurability, IIdentifiable
    {
        [InvalidateProperties]
        [SerializableField(0)]
        [SaveFlag(nameof(ShouldSerializeIdentified))]
        [SerializedCommandProperty(AccessLevel.GameMaster)]
        private bool _identified;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool ShouldSerializeIdentified() => _identified;

        [EncodedInt]
        [SerializableField(1)]
        [SaveFlag(nameof(ShouldSerializeMaxHitPoints))]
        [SerializedCommandProperty(AccessLevel.GameMaster)]
        private int _maxHitPoints;

        private bool ShouldSerializeMaxHitPoints() => _maxHitPoints != 0;

        [InvalidateProperties]
        [SerializableField(2)]
        [SaveFlag(nameof(ShouldSerializeCrafter))]
        [SerializedCommandProperty(AccessLevel.GameMaster)]
        private string _crafter;

        private bool ShouldSerializeCrafter() => !string.IsNullOrEmpty(_crafter);

        private bool ShouldSerializeResource() => _resource != DefaultResource;

        // Field 7
        private int _armorBase = -1;

        // Field 8
        private int _strBonus = -1;

        // Field 9
        private int _dexBonus = -1;

        // Field 10
        private int _intBonus = -1;

        // Field 11
        private int _strReq = -1;

        // Field 12
        private int _dexReq = -1;

        // Field 13
        private int _intReq = -1;

        // Field 14
        private AMA _meditate = (AMA)(-1);

        private FactionItem m_FactionState;

        public BaseArmor(int itemID) : base(itemID)
        {
            _crafter = null;

            _quality = ArmorQuality.Regular;
            _resource = DefaultResource;
            Hue = CraftResources.GetHue(_resource);

            _hitPoints = _maxHitPoints = Utility.RandomMinMax(InitMinHits, InitMaxHits);

            Layer = (Layer)ItemData.Quality;
        }

        public virtual bool AllowMaleWearer => true;
        public virtual bool AllowFemaleWearer => true;

        public abstract AMT MaterialType { get; }

        public virtual int RevertArmorBase => ArmorBase;
        public virtual int ArmorBase => 0;

        public virtual AMA DefMedAllowance => AMA.None;
        public virtual AMA AosMedAllowance => DefMedAllowance;
        public virtual AMA OldMedAllowance => DefMedAllowance;

        public virtual int AosStrBonus => 0;
        public virtual int AosDexBonus => 0;
        public virtual int AosIntBonus => 0;
        public virtual int AosStrReq => 0;
        public virtual int AosDexReq => 0;
        public virtual int AosIntReq => 0;

        public virtual int OldStrBonus => 0;
        public virtual int OldDexBonus => 0;
        public virtual int OldIntBonus => 0;
        public virtual int OldStrReq => 0;
        public virtual int OldDexReq => 0;
        public virtual int OldIntReq => 0;

        [SerializableProperty(3)]
        [SaveFlag(nameof(ShouldSerializeArmorQuality), nameof(QualityDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public ArmorQuality Quality
        {
            get => _quality;
            set
            {
                UnscaleDurability();
                _quality = value;
                this.MarkDirty();
                ScaleDurability();
            }
        }

        private bool ShouldSerializeArmorQuality() => _quality != ArmorQuality.Regular;

        private ArmorQuality QualityDefaultValue() => ArmorQuality.Regular;

        [SerializableProperty(4)]
        [SaveFlag(nameof(ShouldSerializeDurability))]
        [CommandProperty(AccessLevel.GameMaster)]
        public ArmorDurabilityLevel Durability
        {
            get => _durability;
            set
            {
                UnscaleDurability();
                _durability = value;
                this.MarkDirty();
                ScaleDurability();
            }
        }

        private bool ShouldSerializeDurability() => _durability != ArmorDurabilityLevel.Regular;

        [SerializableField(5, fieldChanged: nameof(OnProtectionLevelChanged))]
        [SaveFlag(nameof(ShouldSerializeProtectionLevel))]
        [SerializedCommandProperty(AccessLevel.GameMaster)]
        [InvalidateProperties]
        private ArmorProtectionLevel _protectionLevel;

        private void OnProtectionLevelChanged(ArmorProtectionLevel oldValue, ArmorProtectionLevel newValue)
        {
            Invalidate();
            (Parent as Mobile)?.UpdateResistances();
        }

        private bool ShouldSerializeProtectionLevel() => _protectionLevel != ArmorProtectionLevel.Regular;

        [SerializableProperty(6)]
        [SaveFlag(nameof(ShouldSerializeResource), nameof(ResourceDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public CraftResource Resource
        {
            get => _resource;
            set
            {
                if (_resource != value)
                {
                    UnscaleDurability();

                    _resource = value;
                    this.MarkDirty();

                    if (CraftItem.RetainsColor(GetType()))
                    {
                        Hue = CraftResources.GetHue(_resource);
                    }

                    Invalidate();
                    (Parent as Mobile)?.UpdateResistances();

                    ScaleDurability();
                }
            }
        }

        private CraftResource ResourceDefaultValue() => DefaultResource;

        [EncodedInt]
        [SerializableProperty(7, useField: nameof(_armorBase))]
        [SaveFlag(nameof(ShouldSerializeArmorBase), nameof(ArmorBaseDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int BaseArmorRating
        {
            get => _armorBase == -1 ? ArmorBase : _armorBase;
            set
            {
                _armorBase = value;
                Invalidate();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeArmorBase() => _armorBase != -1;

        private int ArmorBaseDefaultValue() => -1;

        public double BaseArmorRatingScaled => BaseArmorRating * ArmorScalar;

        public virtual double ArmorRating
        {
            get
            {
                var ar = BaseArmorRating;

                if (_protectionLevel != ArmorProtectionLevel.Regular)
                {
                    if (Core.UOR)
                    {
                        ar += 10;
                    }

                    ar += 5 * (int)_protectionLevel;
                }

                // Colored armor does not give a bonus until UOR+
                if (Core.UOR)
                {
                    ar += _resource switch
                    {
                        CraftResource.DullCopper    => 2,
                        CraftResource.ShadowIron    => 4,
                        CraftResource.Copper        => 6,
                        CraftResource.Bronze        => 8,
                        CraftResource.Gold          => 10,
                        CraftResource.Agapite       => 12,
                        CraftResource.Verite        => 14,
                        CraftResource.Valorite      => 16,
                        CraftResource.SpinedLeather => 10,
                        CraftResource.HornedLeather => 13,
                        CraftResource.BarbedLeather => 16,
                        _                           => 0
                    };
                }

                ar += 8 * (int)(_quality - 1);
                return ScaleArmorByDurability(ar);
            }
        }

        public double ArmorRatingScaled => ArmorRating * ArmorScalar;

        [EncodedInt]
        [SerializableProperty(8, useField: nameof(_strBonus))]
        [SaveFlag(nameof(ShouldSerializeStrBonus), nameof(StrBonusDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int StrBonus
        {
            get => _strBonus == -1 ? OldStrBonus : _strBonus;
            set
            {
                _strBonus = value;
                InvalidateProperties();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeStrBonus() => _strBonus != -1;

        private int StrBonusDefaultValue() => -1;

        [EncodedInt]
        [SerializableProperty(9, useField: nameof(_dexBonus))]
        [SaveFlag(nameof(ShouldSerializeDexBonus), nameof(DexBonusDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int DexBonus
        {
            get => _dexBonus == -1 ? OldDexBonus : _dexBonus;
            set
            {
                _dexBonus = value;
                InvalidateProperties();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeDexBonus() => _dexBonus != -1;

        private int DexBonusDefaultValue() => -1;

        [EncodedInt]
        [SerializableProperty(10, useField: nameof(_intBonus))]
        [SaveFlag(nameof(ShouldSerializeIntBonus), nameof(IntBonusDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int IntBonus
        {
            get => _intBonus == -1 ? OldIntBonus : _intBonus;
            set
            {
                _intBonus = value;
                InvalidateProperties();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeIntBonus() => _intBonus != -1;

        private int IntBonusDefaultValue() => -1;

        [EncodedInt]
        [SerializableProperty(11, useField: nameof(_strReq))]
        [SaveFlag(nameof(ShouldSerializeStrReq), nameof(StrReqDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int StrRequirement
        {
            get => _strReq == -1 ? OldStrReq : _strReq;
            set
            {
                _strReq = value;
                InvalidateProperties();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeStrReq() => _strReq != -1;

        private int StrReqDefaultValue() => -1;

        [EncodedInt]
        [SerializableProperty(12, useField: nameof(_dexReq))]
        [SaveFlag(nameof(ShouldSerializeDexReq), nameof(DexReqDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int DexRequirement
        {
            get => _dexReq == -1 ? OldDexReq : _dexReq;
            set
            {
                _dexReq = value;
                InvalidateProperties();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeDexReq() => _dexReq != -1;

        private int DexReqDefaultValue() => -1;

        [EncodedInt]
        [SerializableProperty(13, useField: nameof(_intReq))]
        [SaveFlag(nameof(ShouldSerializeIntReq), nameof(IntReqDefaultValue))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int IntRequirement
        {
            get => _intReq == -1 ? OldIntReq : _intReq;
            set
            {
                _intReq = value;
                InvalidateProperties();
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeIntReq() => _intReq != -1;

        private int IntReqDefaultValue() => -1;

        [SerializableProperty(14, useField: nameof(_meditate))]
        [SaveFlag(nameof(ShouldSerializeMeditationAllowance))]
        [CommandProperty(AccessLevel.GameMaster)]
        public AMA MeditationAllowance
        {
            get => _meditate < AMA.All ? OldMedAllowance : _meditate;
            set
            {
                _meditate = value;
                this.MarkDirty();
            }
        }

        private bool ShouldSerializeMeditationAllowance() => _meditate >= AMA.All;

        public virtual double ArmorScalar
        {
            get
            {
                var pos = (int)BodyPosition;

                if (pos >= 0 && pos < ArmorScalars.Length)
                {
                    return ArmorScalars[pos];
                }

                return 1.0;
            }
        }

        public virtual int ArtifactRarity => 0;

        public virtual int BasePhysicalResistance => 0;
        public virtual int BaseFireResistance => 0;
        public virtual int BaseColdResistance => 0;
        public virtual int BasePoisonResistance => 0;
        public virtual int BaseEnergyResistance => 0;

        [CommandProperty(AccessLevel.GameMaster)]
        public ArmorBodyType BodyPosition =>
            Layer switch
            {
                Layer.Neck       => ArmorBodyType.Gorget,
                Layer.TwoHanded  => ArmorBodyType.Shield,
                Layer.Gloves     => ArmorBodyType.Gloves,
                Layer.Helm       => ArmorBodyType.Helmet,
                Layer.Arms       => ArmorBodyType.Arms,
                Layer.InnerLegs  => ArmorBodyType.Legs,
                Layer.OuterLegs  => ArmorBodyType.Legs,
                Layer.Pants      => ArmorBodyType.Legs,
                Layer.InnerTorso => ArmorBodyType.Chest,
                Layer.OuterTorso => ArmorBodyType.Chest,
                Layer.Shirt      => ArmorBodyType.Chest,
                _                => ArmorBodyType.Gorget
            };

        public static double[] ArmorScalars { get; set; } = { 0.07, 0.07, 0.14, 0.15, 0.22, 0.35 };

        public virtual CraftResource DefaultResource => CraftResource.Iron;

        [Hue]
        [CommandProperty(AccessLevel.GameMaster)]
        public override int Hue
        {
            get => base.Hue;
            set
            {
                base.Hue = value;
                InvalidateProperties();
            }
        }

        public virtual int OnCraft(
            int quality, bool makersMark, Mobile from, CraftSystem craftSystem, Type typeRes, BaseTool tool,
            CraftItem craftItem, int resHue
        )
        {
            Quality = (ArmorQuality)quality;

            if (makersMark)
            {
                Crafter = from.RawName;
            }

            var resourceType = typeRes ?? craftItem.Resources[0].ItemType;

            Resource = CraftResources.GetFromType(resourceType);
            Identified = true;

            var context = craftSystem.GetContext(from);

            if (context?.DoNotColor == true)
            {
                Hue = 0;
            }

            return quality;
        }

        public FactionItem FactionItemState
        {
            get => m_FactionState;
            set
            {
                m_FactionState = value;

                if (m_FactionState == null)
                {
                    Hue = CraftResources.GetHue(Resource);
                }

                LootType = m_FactionState == null ? LootType.Regular : LootType.Blessed;
            }
        }

        public bool Scissor(Mobile from, Scissors scissors)
        {
            if (!IsChildOf(from.Backpack))
            {
                from.SendLocalizedMessage(502437); // Items you wish to cut must be in your backpack.
                return false;
            }

            if (Ethic.IsImbued(this))
            {
                from.SendLocalizedMessage(502440); // Scissors can not be used on that to produce anything.
                return false;
            }

            var system = DefTailoring.CraftSystem;

            var item = system.CraftItems.SearchFor(GetType());

            if (item?.Resources.Count == 1 && item.Resources[0].Amount >= 2)
            {
                try
                {
                    var res = CraftResources.GetInfo(_resource).ResourceTypes[0].CreateInstance<Item>();

                    ScissorHelper(from, res, PlayerConstructed ? item.Resources[0].Amount / 2 : 1);
                    return true;
                }
                catch
                {
                    // ignored
                }
            }

            from.SendLocalizedMessage(502440); // Scissors can not be used on that to produce anything.
            return false;
        }

        public virtual bool CanFortify => true;

        [EncodedInt]
        [SerializableProperty(15)]
        [SaveFlag(nameof(ShouldSerializeHitPoints))]
        [CommandProperty(AccessLevel.GameMaster)]
        public int HitPoints
        {
            get => _hitPoints;
            set
            {
                if (value != _hitPoints && MaxHitPoints > 0)
                {
                    _hitPoints = value;

                    if (_hitPoints < 0)
                    {
                        Delete();
                        return;
                    }

                    if (_hitPoints > MaxHitPoints)
                    {
                        _hitPoints = MaxHitPoints;
                    }

                    InvalidateProperties();
                    this.MarkDirty();
                }
            }
        }

        private bool ShouldSerializeHitPoints() => _hitPoints != 0;

        public virtual int InitMinHits => 0;
        public virtual int InitMaxHits => 0;

        public void UnscaleDurability()
        {
            var scale = 100 + GetDurabilityBonus();

            _maxHitPoints = (_maxHitPoints * 100 + (scale - 1)) / scale;
            _hitPoints = (_hitPoints * 100 + (scale - 1)) / scale;
            InvalidateProperties();
            this.MarkDirty();
        }

        public void ScaleDurability()
        {
            var scale = 100 + GetDurabilityBonus();

            _maxHitPoints = (_maxHitPoints * scale + 99) / 100;
            _hitPoints = (_hitPoints * scale + 99) / 100;
            InvalidateProperties();
            this.MarkDirty();
        }

        public virtual int OnHit(BaseWeapon weapon, int damageTaken)
        {
            var halfar = ArmorRating / 2.0;
            var absorbed = (int)(halfar + halfar * Utility.RandomDouble());

            damageTaken = Math.Max(0, damageTaken - absorbed);

            // 25% chance to lower durability
            if (Utility.Random(4) == 0)
            {
                var wear = weapon.Type == WeaponType.Bashing ? Math.Max(1, absorbed / 2) : Utility.Random(2);

                if (wear > 0 && _maxHitPoints > 0)
                {
                    if (_hitPoints >= wear)
                    {
                        HitPoints -= wear;
                        wear = 0;
                    }
                    else
                    {
                        wear -= HitPoints;
                        HitPoints = 0;
                    }

                    if (wear > 0)
                    {
                        if (_maxHitPoints > wear)
                        {
                            MaxHitPoints -= wear;

                            if (Parent is Mobile mobile)
                            {
                                // Your equipment is severely damaged.
                                mobile.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1061121);
                            }
                        }
                        else
                        {
                            Delete();
                        }
                    }
                }
            }

            return damageTaken;
        }

        public override void OnAfterDuped(Item newItem)
        {
            if (newItem is not BaseArmor armor)
            {
                return;
            }

            // Set hue again because of resource
            armor.Hue = Hue;
            // Set HP/Max again because of durability
            armor.HitPoints = HitPoints;
            armor.MaxHitPoints = MaxHitPoints;
        }

        public int ComputeStatReq(StatType type)
        {
            var v = type switch
            {
                StatType.Str => StrRequirement,
                StatType.Dex => DexRequirement,
                _            => IntRequirement
            };

            return AOS.Scale(v, 100 - GetLowerStatReq());
        }

        public int ComputeStatBonus(StatType type)
        {
            return type switch
            {
                StatType.Str => StrBonus,
                StatType.Dex => DexBonus,
                _            => IntBonus
            };
        }

        public CraftAttributeInfo GetResourceAttrs() =>
            CraftResources.GetInfo(_resource)?.AttributeInfo ?? CraftAttributeInfo.Blank;

        public int GetProtOffset()
        {
            return _protectionLevel switch
            {
                ArmorProtectionLevel.Guarding        => 1,
                ArmorProtectionLevel.Hardening       => 2,
                ArmorProtectionLevel.Fortification   => 3,
                ArmorProtectionLevel.Invulnerability => 4,
                _                                    => 0
            };
        }

        public int GetDurabilityBonus()
        {
            if (!Core.UOR)
            {
                return (int)_durability * 5 + ((int)_quality - 1) * 10;
            }

            var bonus = _durability switch
            {
                ArmorDurabilityLevel.Durable        => 20,
                ArmorDurabilityLevel.Substantial    => 50,
                ArmorDurabilityLevel.Massive        => 70,
                ArmorDurabilityLevel.Fortified      => 100,
                ArmorDurabilityLevel.Indestructible => 120,
                _                                   => 0
            };
            return _quality == ArmorQuality.Exceptional ? bonus + 20 : bonus;
        }

        public static void ValidateMobile(Mobile m)
        {
            for (var i = m.Items.Count - 1; i >= 0; --i)
            {
                if (i >= m.Items.Count)
                {
                    continue;
                }

                var item = m.Items[i];

                if (item is BaseArmor armor)
                {
                    if (!armor.CheckRace(m))
                    {
                        m.AddToBackpack(armor);
                    }
                    else if (!armor.AllowMaleWearer && !m.Female && m.AccessLevel < AccessLevel.GameMaster)
                    {
                        if (armor.AllowFemaleWearer)
                        {
                            m.SendLocalizedMessage(1010388); // Only females can wear this.
                        }
                        else
                        {
                            m.SendMessage("You may not wear this.");
                        }

                        m.AddToBackpack(armor);
                    }
                    else if (!armor.AllowFemaleWearer && m.Female && m.AccessLevel < AccessLevel.GameMaster)
                    {
                        if (armor.AllowMaleWearer)
                        {
                            m.SendLocalizedMessage(1063343); // Only males can wear this.
                        }
                        else
                        {
                            m.SendMessage("You may not wear this.");
                        }

                        m.AddToBackpack(armor);
                    }
                }
            }
        }

        public int GetLowerStatReq() => 0;

        public override void OnAdded(IEntity parent)
        {
            if (parent is Mobile from)
            {
                from.Delta(MobileDelta.Armor); // Tell them armor rating has changed
            }
        }

        public virtual double ScaleArmorByDurability(double armor)
        {
            var scale = 100;

            if (_maxHitPoints > 0 && _hitPoints < _maxHitPoints)
            {
                scale = 50 + 50 * _hitPoints / _maxHitPoints;
            }

            return armor * scale / 100;
        }

        protected void Invalidate()
        {
            (Parent as Mobile)?.Delta(MobileDelta.Armor); // Tell them armor rating has changed
        }

        [AfterDeserialization]
        private void AfterDeserialization()
        {
            var m = Parent as Mobile;
            if (_resource == CraftResource.None)
            {
                _resource = DefaultResource;
            }

            var strBonus = ComputeStatBonus(StatType.Str);
            var dexBonus = ComputeStatBonus(StatType.Dex);
            var intBonus = ComputeStatBonus(StatType.Int);

            if (m != null && (strBonus != 0 || dexBonus != 0 || intBonus != 0))
            {
                var serial = Serial;

                if (strBonus != 0)
                {
                    m.AddStatMod(new StatMod(StatType.Str, $"{serial}Str", strBonus, TimeSpan.Zero));
                }

                if (dexBonus != 0)
                {
                    m.AddStatMod(new StatMod(StatType.Dex, $"{serial}Dex", dexBonus, TimeSpan.Zero));
                }

                if (intBonus != 0)
                {
                    m.AddStatMod(new StatMod(StatType.Int, $"{serial}Int", intBonus, TimeSpan.Zero));
                }
            }

            m?.CheckStatTimers();
        }

        public override bool AllowSecureTrade(Mobile from, Mobile to, Mobile newOwner, bool accepted)
        {
            if (!Ethic.CheckTrade(from, to, newOwner, this))
            {
                return false;
            }

            return base.AllowSecureTrade(from, to, newOwner, accepted);
        }

        public override bool CanEquip(Mobile from)
        {
            if (!from.Player || from.AccessLevel >= AccessLevel.GameMaster)
            {
                return base.CanEquip(from);
            }

            if (!Ethic.CheckEquip(from, this))
            {
                return false;
            }

            if (!CheckRace(from))
            {
                return false;
            }

            if (!AllowMaleWearer && !from.Female)
            {
                if (AllowFemaleWearer)
                {
                    from.SendLocalizedMessage(1010388); // Only females can wear this.
                }
                else
                {
                    from.SendMessage("You may not wear this.");
                }

                return false;
            }

            if (!AllowFemaleWearer && from.Female)
            {
                if (AllowMaleWearer)
                {
                    from.SendLocalizedMessage(1063343); // Only males can wear this.
                }
                else
                {
                    from.SendMessage("You may not wear this.");
                }

                return false;
            }

            int strBonus = ComputeStatBonus(StatType.Str), strReq = ComputeStatReq(StatType.Str);
            int dexBonus = ComputeStatBonus(StatType.Dex), dexReq = ComputeStatReq(StatType.Dex);
            int intBonus = ComputeStatBonus(StatType.Int), intReq = ComputeStatReq(StatType.Int);

            if (from.Dex < dexReq || from.Dex + dexBonus < 1)
            {
                from.SendLocalizedMessage(502077); // You do not have enough dexterity to equip this item.
                return false;
            }

            if (from.Str < strReq || from.Str + strBonus < 1)
            {
                from.SendLocalizedMessage(500213); // You are not strong enough to equip that.
                return false;
            }

            if (from.Int < intReq || from.Int + intBonus < 1)
            {
                from.SendMessage("You are not smart enough to equip that.");
                return false;
            }

            return base.CanEquip(from);
        }

        public override bool CheckPropertyConflict(Mobile m)
        {
            if (base.CheckPropertyConflict(m))
            {
                return true;
            }

            return Layer switch
            {
                Layer.Pants => m.FindItemOnLayer(Layer.InnerLegs) != null,
                Layer.Shirt => m.FindItemOnLayer(Layer.InnerTorso) != null,
                _           => false
            };
        }

        public override bool OnEquip(Mobile from)
        {
            from.CheckStatTimers();

            var strBonus = ComputeStatBonus(StatType.Str);
            var dexBonus = ComputeStatBonus(StatType.Dex);
            var intBonus = ComputeStatBonus(StatType.Int);

            if (strBonus != 0 || dexBonus != 0 || intBonus != 0)
            {
                var serial = Serial;

                if (strBonus != 0)
                {
                    from.AddStatMod(new StatMod(StatType.Str, $"{serial}Str", strBonus, TimeSpan.Zero));
                }

                if (dexBonus != 0)
                {
                    from.AddStatMod(new StatMod(StatType.Dex, $"{serial}Dex", dexBonus, TimeSpan.Zero));
                }

                if (intBonus != 0)
                {
                    from.AddStatMod(new StatMod(StatType.Int, $"{serial}Int", intBonus, TimeSpan.Zero));
                }
            }

            return base.OnEquip(from);
        }

        public override void OnRemoved(IEntity parent)
        {
            if (parent is Mobile m)
            {
                var serial = Serial;

                m.RemoveStatMod($"{serial}Str");
                m.RemoveStatMod($"{serial}Dex");
                m.RemoveStatMod($"{serial}Int");
                m.Delta(MobileDelta.Armor); // Tell them armor rating has changed
                m.CheckStatTimers();
            }

            base.OnRemoved(parent);
        }

        public override void AddNameProperty(IPropertyList list)
        {
            var oreType = _resource switch
            {
                CraftResource.DullCopper    => 1053108,
                CraftResource.ShadowIron    => 1053107,
                CraftResource.Copper        => 1053106,
                CraftResource.Bronze        => 1053105,
                CraftResource.Gold          => 1053104,
                CraftResource.Agapite       => 1053103,
                CraftResource.Verite        => 1053102,
                CraftResource.Valorite      => 1053101,
                CraftResource.SpinedLeather => 1061118,
                CraftResource.HornedLeather => 1061117,
                CraftResource.BarbedLeather => 1061116,
                CraftResource.RedScales     => 1060814,
                CraftResource.YellowScales  => 1060818,
                CraftResource.BlackScales   => 1060820,
                CraftResource.GreenScales   => 1060819,
                CraftResource.WhiteScales   => 1060821,
                CraftResource.BlueScales    => 1060815,
                _                           => 0
            };

            var name = Name;

            if (oreType != 0)
            {
                var qualityNumber = _quality == ArmorQuality.Exceptional ? 1053100 : 1053099;

                if (name != null)
                {
                    list.Add(qualityNumber, $"{oreType:#}\t{Name}");
                }
                else
                {
                    list.Add(qualityNumber, $"{oreType:#}\t{LabelNumber:#}");
                }
            }
            else if (_quality == ArmorQuality.Exceptional)
            {
                if (name != null)
                {
                    list.Add(1050040, name); // exceptional ~1_ITEMNAME~
                }
                else
                {
                    list.AddLocalized(1050040, LabelNumber); // exceptional ~1_ITEMNAME~
                }
            }
            else if (name == null)
            {
                list.Add(LabelNumber);
            }
            else
            {
                list.Add(Name);
            }
        }

        public override bool AllowEquippedCast(Mobile from) => base.AllowEquippedCast(from);

        public override void GetProperties(IPropertyList list)
        {
            base.GetProperties(list);

            // Crafter
            if (_crafter != null)
            {
                list.Add(1050043, _crafter); // crafted by ~1_NAME~
            }

            // Quality
            if (_quality == ArmorQuality.Exceptional)
            {
                list.Add(1041350);
            }

            // Faction
            if (m_FactionState != null)
            {
                list.Add(1041350); // faction item
            }

if (_identified)
            {
                if (_durability != ArmorDurabilityLevel.Regular)
                {
                    var text = Localization.GetText(1038000 + (int)_durability);
                    list.Add(1042971, $"<BASEFONT COLOR=#75B8FF>{text}</BASEFONT>");
                }

                if (_protectionLevel != ArmorProtectionLevel.Regular)
                {
                    var text = Localization.GetText(1038005 + (int)_protectionLevel);
                    list.Add(1042971, $"<BASEFONT COLOR=#FFD24D>{text}</BASEFONT>");
                }
            }
            else if (_durability != ArmorDurabilityLevel.Regular || _protectionLevel != ArmorProtectionLevel.Regular)
            {
                list.Add(1042971, "<BASEFONT COLOR=#FF5555>Unidentified</BASEFONT>");
            }

            int prop;

            if ((prop = GetDurabilityBonus()) > 0)
            {
                list.Add(1060410, prop); // durability ~1_val~%
            }

            if ((prop = ComputeStatReq(StatType.Str)) > 0)
            {
                list.Add(1061170, prop); // strength requirement ~1_val~
            }

            if (_hitPoints >= 0 && _maxHitPoints > 0)
            {
                list.Add(1060639, $"{_hitPoints}\t{_maxHitPoints}"); // durability ~1_val~ / ~2_val~
            }
        }

        public override void OnSingleClick(Mobile from)
        {
            if (!Core.UOTD)
            {
                OnSingleClickPreUOTD(from);
                return;
            }

            var attrs = new List<EquipInfoAttribute>();

            if (DisplayLootType)
            {
                if (LootType == LootType.Blessed)
                {
                    attrs.Add(new EquipInfoAttribute(1038021)); // blessed
                }
                else if (LootType == LootType.Cursed)
                {
                    attrs.Add(new EquipInfoAttribute(1049643)); // cursed
                }
            }

            if (m_FactionState != null)
            {
                attrs.Add(new EquipInfoAttribute(1041350)); // faction item
            }

            if (_identified)
            {
                if (_durability != ArmorDurabilityLevel.Regular)
                {
                    attrs.Add(new EquipInfoAttribute(1038000 + (int)_durability));
                }

                if (_protectionLevel != ArmorProtectionLevel.Regular)
                {
                    attrs.Add(new EquipInfoAttribute(1038005 + (int)_protectionLevel));
                }
            }
            else if (_durability != ArmorDurabilityLevel.Regular || _protectionLevel != ArmorProtectionLevel.Regular)
            {
                attrs.Add(new EquipInfoAttribute(1038000)); // Unidentified
            }

            if (_quality == ArmorQuality.Exceptional)
            {
                attrs.Add(new EquipInfoAttribute(1018305 - (int)_quality));
            }

            int number;

            if (Name == null)
            {
                number = LabelNumber;
            }
            else
            {
                LabelTo(from, Name);
                number = 1041000;
            }

            if (attrs.Count == 0 && Crafter == null && Name != null)
            {
                return;
            }

            from.NetState.SendDisplayEquipmentInfo(Serial, number, _crafter, false, attrs);
        }

        public void OnSingleClickPreUOTD(Mobile from)
        {
            var isMagicItem = _durability != ArmorDurabilityLevel.Regular ||
                              _protectionLevel != ArmorProtectionLevel.Regular;

            if (isMagicItem && !_identified)
            {
                LabelTo(from, $"an unidentified {Name ?? Localization.GetText(LabelNumber).ToLowerInvariant()}");
                return;
            }

            var name = Name;
            var articleAnName = (TileData.ItemTable[ItemID].Flags & TileFlag.ArticleAn) != 0;

            if (isMagicItem)
            {
                var builder = new ValueStringBuilder(stackalloc char[128]);

                var durabilityText = DurabilityText(out var articleAnDurability);
                if (durabilityText != null)
                {
                    builder.AppendSpaceWithArticle(durabilityText, articleAnDurability);
                }

                if (name == null)
                {
                    builder.AppendSpaceWithArticle(Localization.GetText(LabelNumber).ToLowerInvariant(), articleAnName);
                }
                else if (builder.Length != 0)
                {
                    builder.Append($" {name}");
                }
                else
                {
                    builder.Append(name);
                }

                var protectionText = ProtectionText;
                if (protectionText != null)
                {
                    builder.Append($" of {protectionText}");
                }

                LabelTo(from, builder.ToString());
                builder.Dispose();
                return;
            }

            name ??= $"{(articleAnName ? "an" : "a")} {Localization.GetText(LabelNumber).ToLowerInvariant()}";

            if (Crafter == null)
            {
                LabelTo(from, Quality == ArmorQuality.Exceptional ? $"{name} of exceptional quality" : name);
                return;
            }

            LabelTo(
                from,
                Quality == ArmorQuality.Exceptional
                    ? $"{name} crafted with exceptional quality by {Crafter}"
                    : $"{name} crafted by {Crafter}"
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private string DurabilityText(out bool articleAn)
        {
            articleAn = _durability is ArmorDurabilityLevel.Indestructible;
            return _durability switch
            {
                ArmorDurabilityLevel.Durable        => "durable",
                ArmorDurabilityLevel.Substantial    => "substantial",
                ArmorDurabilityLevel.Massive        => "massive",
                ArmorDurabilityLevel.Fortified      => "fortified",
                ArmorDurabilityLevel.Indestructible => "indestructible",
                _                                   => null
            };
        }

        private string ProtectionText
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get =>
                _protectionLevel switch
                {
                    ArmorProtectionLevel.Defense         => "defense",
                    ArmorProtectionLevel.Guarding        => "guarding",
                    ArmorProtectionLevel.Hardening       => "hardening",
                    ArmorProtectionLevel.Fortification   => "fortification",
                    ArmorProtectionLevel.Invulnerability => "invulnerability",
                    _                                    => null
                };
        }
    }
}
