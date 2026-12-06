using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ModernUO.Serialization;
using Server.Collections;
using Server.Engines.Craft;
using Server.Engines.Virtues;
using Server.Ethics;
using Server.Factions;
using Server.Mobiles;
using Server.Network;
using Server.SkillHandlers;
using Server.Spells;
using Server.Spells.Sixth;
using Server.Text;

namespace Server.Items;

public interface ISlayer
{
    SlayerName Slayer { get; set; }
    SlayerName Slayer2 { get; set; }
}

[SerializationGenerator(0)]
public abstract partial class BaseWeapon
    : Item, IWeapon, IFactionItem, ICraftable, ISlayer, IDurability, IIdentifiable
{
    private static bool _enableInstaHit;

    public static void Configure()
    {
        _enableInstaHit = ServerConfiguration.GetSetting("melee.enableInstaHit", !Core.UOR);
    }

    /* Weapon internals work differently now (Mar 13 2003)
     *
     * The attributes defined below default to -1.
     * If the value is -1, the corresponding virtual 'Aos/Old' property is used.
     * If not, the attribute value itself is used. Here's the list:
     *  - MinDamage
     *  - MaxDamage
     *  - Speed
     *  - HitSound
     *  - MissSound
     *  - StrRequirement, DexRequirement, IntRequirement
     *  - WeaponType
     *  - WeaponAnimation
     *  - MaxRange
     */

    [InvalidateProperties]
    [SerializableField(0)]
    [SaveFlag(nameof(ShouldSerializeDamageLevel))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private WeaponDamageLevel _damageLevel;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeDamageLevel() => _damageLevel != WeaponDamageLevel.Regular;

    [InvalidateProperties]
    [SerializableField(1)]
    [SaveFlag(nameof(ShouldSerializeMaxHitPoints))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private int _maxHitPoints;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeMaxHitPoints() => _maxHitPoints != 0;

    [InvalidateProperties]
    [SerializableField(2)]
    [SaveFlag(nameof(ShouldSerializeSlayer))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private SlayerName _slayer;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeSlayer() => _slayer != SlayerName.None;

    [InvalidateProperties]
    [SerializableField(3)]
    [SaveFlag(nameof(ShouldSerializePoison))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private Poison _poison;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializePoison() => _poison != null;

    [InvalidateProperties]
    [SerializableField(4)]
    [SaveFlag(nameof(ShouldSerializePoisonCharges))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private int _poisonCharges;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializePoisonCharges() => _poisonCharges > 0;

    [InvalidateProperties]
    [SerializableField(5)]
    [SaveFlag(nameof(ShouldSerializeCrafter))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private string _crafter;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeCrafter() => !string.IsNullOrEmpty(_crafter);

    [InvalidateProperties]
    [SerializableField(6)]
    [SaveFlag(nameof(ShouldSerializeIdentified))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private bool _identified;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeIdentified() => _identified;

    [InvalidateProperties]
    [SerializableField(7)]
    [SaveFlag(nameof(ShouldSerializeSlayer2))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private SlayerName _slayer2;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeSlayer2() => _slayer2 != SlayerName.None;

    [InvalidateProperties]
    [SerializableField(8)]
    [SaveFlag(nameof(ShouldSerializeEngravedText))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private string _engravedText;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool ShouldSerializeEngravedText() => !string.IsNullOrEmpty(_engravedText);

    [SerializableProperty(9)]
    [SaveFlag(nameof(ShouldSerializeCraftDamageBonus))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int CraftDamageBonus
    {
        get => _craftDamageBonus;
        set
        {
            _craftDamageBonus = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeCraftDamageBonus() => _craftDamageBonus != 0;

    public virtual int VirtualDamageBonus => _craftDamageBonus;

    private FactionItem m_FactionState;
    private SkillMod m_SkillMod, m_MageMod;

    public BaseWeapon(int itemID) : base(itemID)
    {
        Layer = (Layer)ItemData.Quality;

        _quality = WeaponQuality.Regular;
        _strRequirement = -1;
        _dexRequirement = -1;
        _intRequirement = -1;
        _minDamage = -1;
        _maxDamage = -1;
        _hitSound = -1;
        _missSound = -1;
        _speed = -1;
        _maxRange = -1;
        _skill = (SkillName)(-1);
        _type = (WeaponType)(-1);
        _animation = (WeaponAnimation)(-1);

        _hitPoints = _maxHitPoints = Utility.RandomMinMax(InitMinHits, InitMaxHits);

        _resource = CraftResource.Iron;
    }

    public virtual bool UseSkillMod => true;

    public static bool InDoubleStrike { get; set; }

    //public virtual int VirtualDamageBonus => 0;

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

    public virtual int ArtifactRarity => 0;

    public virtual int DefMaxRange => 1;
    public virtual int DefHitSound => 0;
    public virtual int DefMissSound => 0;
    public virtual SkillName DefSkill => SkillName.Swords;
    public virtual WeaponType DefType => WeaponType.Slashing;
    public virtual WeaponAnimation DefAnimation => WeaponAnimation.Slash1H;

    public virtual int AosStrengthReq => 0;
    public virtual int AosDexterityReq => 0;
    public virtual int AosIntelligenceReq => 0;
    public virtual int AosMinDamage => 0;
    public virtual int AosMaxDamage => 0;
    public virtual int AosSpeed => 0;
    public virtual float MlSpeed => 0.0f;
    public virtual int AosMaxRange => DefMaxRange;
    public virtual int AosHitSound => DefHitSound;
    public virtual int AosMissSound => DefMissSound;
    public virtual SkillName AosSkill => DefSkill;
    public virtual WeaponType AosType => DefType;
    public virtual WeaponAnimation AosAnimation => DefAnimation;

    public virtual int OldStrengthReq => 0;
    public virtual int OldDexterityReq => 0;
    public virtual int OldIntelligenceReq => 0;
    public virtual int OldMinDamage => 0;
    public virtual int OldMaxDamage => 0;
    public virtual int OldSpeed => 0;
    public virtual int OldMaxRange => DefMaxRange;
    public virtual int OldHitSound => DefHitSound;
    public virtual int OldMissSound => DefMissSound;
    public virtual SkillName OldSkill => DefSkill;
    public virtual WeaponType OldType => DefType;
    public virtual WeaponAnimation OldAnimation => DefAnimation;

    public virtual SkillName AccuracySkill => SkillName.Tactics;

    [CommandProperty(AccessLevel.GameMaster)]
    public bool Cursed { get; set; }

    [CommandProperty(AccessLevel.GameMaster)]
    public bool Consecrated { get; set; }

    [SerializableProperty(10)]
    [SaveFlag(nameof(ShouldSerializeWeaponAccuracy))]
    [CommandProperty(AccessLevel.GameMaster)]
    public WeaponAccuracyLevel AccuracyLevel
    {
        get => _accuracyLevel;
        set
        {
            if (_accuracyLevel != value)
            {
                _accuracyLevel = value;

                if (UseSkillMod)
                {
                    if (_accuracyLevel == WeaponAccuracyLevel.Regular)
                    {
                        m_SkillMod?.Remove();

                        m_SkillMod = null;
                    }
                    else if (m_SkillMod == null && Parent is Mobile mobile)
                    {
                        m_SkillMod = new DefaultSkillMod(AccuracySkill, "WeaponAccuracy", true, (int)_accuracyLevel * 5);
                        mobile.AddSkillMod(m_SkillMod);
                    }
                    else if (m_SkillMod != null)
                    {
                        m_SkillMod.Value = (int)_accuracyLevel * 5;
                    }
                }

                InvalidateProperties();
                this.MarkDirty();
            }
        }
    }

    private bool ShouldSerializeWeaponAccuracy() => _accuracyLevel != WeaponAccuracyLevel.Regular;

    [SerializableProperty(11)]
    [SaveFlag(nameof(ShouldSerializeDurabilityLevel))]
    [CommandProperty(AccessLevel.GameMaster)]
    public WeaponDurabilityLevel DurabilityLevel
    {
        get => _durabilityLevel;
        set
        {
            UnscaleDurability();
            _durabilityLevel = value;
            InvalidateProperties();
            ScaleDurability();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeDurabilityLevel() => _durabilityLevel != WeaponDurabilityLevel.Regular;

    [SerializableProperty(12)]
    [SaveFlag(nameof(ShouldSerializeQuality), nameof(QualityDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public WeaponQuality Quality
    {
        get => _quality;
        set
        {
            UnscaleDurability();
            _quality = value;
            ScaleDurability();
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeQuality() => _quality != WeaponQuality.Regular;

    private WeaponQuality QualityDefaultValue() => WeaponQuality.Regular;

    [SerializableProperty(13)]
    [SaveFlag(nameof(ShouldSerializeHitPoints))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int HitPoints
    {
        get => _hitPoints;
        set
        {
            if (_hitPoints == value)
            {
                return;
            }

            if (value > _maxHitPoints)
            {
                value = _maxHitPoints;
            }

            _hitPoints = value;

            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeHitPoints() => _hitPoints > 0;

    [SerializableProperty(14)]
    [SaveFlag(nameof(ShouldSerializeStrReq), nameof(StrReqDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int StrRequirement
    {
        get => _strRequirement == -1 ? OldStrengthReq : _strRequirement;
        set
        {
            _strRequirement = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeStrReq() => _strRequirement != -1;

    private int StrReqDefaultValue() => -1;

    [SerializableProperty(15)]
    [SaveFlag(nameof(ShouldSerializeDexReq), nameof(DexReqDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int DexRequirement
    {
        get => _dexRequirement == -1 ? OldDexterityReq : _dexRequirement;
        set
        {
            _dexRequirement = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeDexReq() => _dexRequirement != -1;

    private int DexReqDefaultValue() => -1;

    [SerializableProperty(16)]
    [SaveFlag(nameof(ShouldSerializeIntReq), nameof(IntReqDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int IntRequirement
    {
        get => _intRequirement == -1 ? OldIntelligenceReq : _intRequirement;
        set
        {
            _intRequirement = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeIntReq() => _intRequirement != -1;

    private int IntReqDefaultValue() => -1;

    [SerializableProperty(17)]
    [SaveFlag(nameof(ShouldSerializeMinDamage), nameof(MinDamageDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int MinDamage
    {
        get => _minDamage == -1 ? OldMinDamage : _minDamage;
        set
        {
            _minDamage = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeMinDamage() => _minDamage != -1;

    private int MinDamageDefaultValue() => -1;

    [SerializableProperty(18)]
    [SaveFlag(nameof(ShouldSerializeMaxDamage), nameof(MaxDamageDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int MaxDamage
    {
        get => _maxDamage == -1 ? OldMaxDamage : _maxDamage;
        set
        {
            _maxDamage = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeMaxDamage() => _maxDamage != -1;

    private int MaxDamageDefaultValue() => -1;

    [SerializableProperty(19)]
    [SaveFlag(nameof(ShouldSerializeHitSound), nameof(HitSoundDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int HitSound
    {
        get => _hitSound == -1 ? OldHitSound : _hitSound;
        set
        {
            _hitSound = value;
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeHitSound() => _hitSound != -1;

    private int HitSoundDefaultValue() => -1;

    [SerializableProperty(20)]
    [SaveFlag(nameof(ShouldSerializeMissSound), nameof(MissSoundDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int MissSound
    {
        get => _missSound == -1 ? OldMissSound : _missSound;
        set
        {
            _missSound = value;
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeMissSound() => _missSound != -1;

    private int MissSoundDefaultValue() => -1;

    [SerializableProperty(21)]
    [SaveFlag(nameof(ShouldSerializeSpeed), nameof(SpeedDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public float Speed
    {
        get
        {
            if (_speed != -1)
            {
                return _speed;
            }

            return OldSpeed;
        }
        set
        {
            _speed = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeSpeed() => _speed != -1;

    private float SpeedDefaultValue() => -1;

    [SerializableProperty(22)]
    [SaveFlag(nameof(ShouldSerializeMaxRange), nameof(MaxRangeDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public int MaxRange
    {
        get => _maxRange == -1 ? OldMaxRange : _maxRange;
        set
        {
            _maxRange = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeMaxRange() => _maxRange != -1;

    private int MaxRangeDefaultValue() => -1;

    [SerializableProperty(23)]
    [SaveFlag(nameof(ShouldSerializeSkill), nameof(SkillNameDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public SkillName Skill
    {
        get => _skill == (SkillName)(-1) ? OldSkill : _skill;
        set
        {
            _skill = value;
            InvalidateProperties();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeSkill() => _skill != (SkillName)(-1);

    private SkillName SkillNameDefaultValue() => (SkillName)(-1);

    [SerializableProperty(24)]
    [SaveFlag(nameof(ShouldSerializeType), nameof(TypeDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public WeaponType Type
    {
        get => _type == (WeaponType)(-1) ? OldType : _type;
        set
        {
            _type = value;
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeType() => _type != (WeaponType)(-1);

    private WeaponType TypeDefaultValue() => (WeaponType)(-1);

    [SerializableProperty(25)]
    [SaveFlag(nameof(ShouldSerializeAnimation), nameof(AnimationDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public WeaponAnimation Animation
    {
        get => _animation == (WeaponAnimation)(-1) ? OldAnimation : _animation;
        set
        {
            _animation = value;
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeAnimation() => _animation != (WeaponAnimation)(-1);

    private WeaponAnimation AnimationDefaultValue() => (WeaponAnimation)(-1);

    [SerializableProperty(26)]
    [SaveFlag(nameof(ShouldSerializeResource), nameof(ResourceDefaultValue))]
    [CommandProperty(AccessLevel.GameMaster)]
    public CraftResource Resource
    {
        get => _resource;
        set
        {
            UnscaleDurability();
            _resource = value;
            Hue = CraftResources.GetHue(_resource);
            InvalidateProperties();
            ScaleDurability();
            this.MarkDirty();
        }
    }

    private bool ShouldSerializeResource() => _resource != CraftResource.Iron;

    private CraftResource ResourceDefaultValue() => CraftResource.Iron;

    public virtual int OnCraft(
        int quality, bool makersMark, Mobile from, CraftSystem craftSystem, Type typeRes, BaseTool tool,
        CraftItem craftItem, int resHue
    )
    {
        Quality = (WeaponQuality)quality;

        if (makersMark)
        {
            Crafter = from.RawName;
        }

        Identified = true;

        var resourceType = typeRes ?? craftItem.Resources[0].ItemType;

        if (tool is BaseRunicTool runicTool)
        {
            var thisResource = CraftResources.GetFromType(resourceType);

            if (thisResource == runicTool.Resource)
            {
                Resource = thisResource;

                var context = craftSystem.GetContext(from);

                if (context?.DoNotColor == true)
                {
                    Hue = 0;
                }

                switch (thisResource)
                {
                    case CraftResource.DullCopper:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Durable;
                            AccuracyLevel = WeaponAccuracyLevel.Accurate;
                            break;
                        }
                    case CraftResource.ShadowIron:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Durable;
                            DamageLevel = WeaponDamageLevel.Ruin;
                            break;
                        }
                    case CraftResource.Copper:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Fortified;
                            DamageLevel = WeaponDamageLevel.Ruin;
                            AccuracyLevel = WeaponAccuracyLevel.Surpassingly;
                            break;
                        }
                    case CraftResource.Bronze:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Fortified;
                            DamageLevel = WeaponDamageLevel.Might;
                            AccuracyLevel = WeaponAccuracyLevel.Surpassingly;
                            break;
                        }
                    case CraftResource.Gold:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Indestructible;
                            DamageLevel = WeaponDamageLevel.Force;
                            AccuracyLevel = WeaponAccuracyLevel.Eminently;
                            break;
                        }
                    case CraftResource.Agapite:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Indestructible;
                            DamageLevel = WeaponDamageLevel.Power;
                            AccuracyLevel = WeaponAccuracyLevel.Eminently;
                            break;
                        }
                    case CraftResource.Verite:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Indestructible;
                            DamageLevel = WeaponDamageLevel.Power;
                            AccuracyLevel = WeaponAccuracyLevel.Exceedingly;
                            break;
                        }
                    case CraftResource.Valorite:
                        {
                            DurabilityLevel = WeaponDurabilityLevel.Indestructible;
                            DamageLevel = WeaponDamageLevel.Vanq;
                            AccuracyLevel = WeaponAccuracyLevel.Supremely;
                            break;
                        }
                }
            }
        }

        return quality;
    }

    public virtual void UnscaleDurability()
    {
        var scale = 100 + GetDurabilityBonus();

        _hitPoints = (_hitPoints * 100 + (scale - 1)) / scale;
        _maxHitPoints = (_maxHitPoints * 100 + (scale - 1)) / scale;
        InvalidateProperties();
    }

    public virtual void ScaleDurability()
    {
        var scale = 100 + GetDurabilityBonus();

        _hitPoints = (_hitPoints * scale + 99) / 100;
        _maxHitPoints = (_maxHitPoints * scale + 99) / 100;
        InvalidateProperties();
    }

    public virtual int InitMinHits => 0;
    public virtual int InitMaxHits => 0;

    public virtual bool CanFortify => true;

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

    public virtual void OnBeforeSwing(Mobile attacker, Mobile defender)
    {
    }

    public virtual void GetStatusDamage(Mobile from, out int min, out int max)
    {
        GetBaseDamageRange(from, out var baseMin, out var baseMax);
        min = Math.Max((int)ScaleDamageOld(from, baseMin, false), 1);
        max = Math.Max((int)ScaleDamageOld(from, baseMax, false), 1);
    }

    public virtual TimeSpan OnSwing(Mobile attacker, Mobile defender, double damageBonus = 1.0)
    {
        var canSwing = true;

        if ((attacker as PlayerMobile)?.DuelContext?.CheckItemEquip(attacker, this) == false)
        {
            canSwing = false;
        }

        if (canSwing && attacker.HarmfulCheck(defender))
        {
            attacker.DisruptiveAction();

            attacker.NetState?.SendSwing(attacker.Serial, defender.Serial);

        if (attacker is BaseCreature bc)
            {
                if (bc.TriggerAbility(MonsterAbilityTrigger.CombatAction, defender))
                {
                    return GetDelay(attacker);
                }

                // Only change direction if they are not a player.
                attacker.Direction = attacker.GetDirectionTo(defender);
            }

            if (CheckHit(attacker, defender))
            {
                OnHit(attacker, defender, damageBonus);
            }
            else
            {
                OnMiss(attacker, defender);
            }
        }

        return GetDelay(attacker);
    }

    public override void OnAfterDuped(Item newItem)
    {
        if (newItem is not BaseWeapon weap)
        {
            return;
        }

        // Set hue again because of resource
        weap.Hue = Hue;
        // Set HP/Max again because of durability
        weap.HitPoints = HitPoints;
        weap.MaxHitPoints = MaxHitPoints;
    }

    public int GetDurabilityBonus()
    {
        if (!Core.UOR)
        {
            return (int)_durabilityLevel * 5 + ((int)_quality - 1) * 10;
        }

        var bonus = _durabilityLevel switch
        {
            WeaponDurabilityLevel.Durable        => 20,
            WeaponDurabilityLevel.Substantial    => 50,
            WeaponDurabilityLevel.Massive        => 70,
            WeaponDurabilityLevel.Fortified      => 100,
            WeaponDurabilityLevel.Indestructible => 120,
            _                                    => 0
        };

        return _quality == WeaponQuality.Exceptional ? bonus + 20 : bonus;
    }

    // Do I need this?
    public int GetLowerStatReq() => 0;

    public static void BlockEquip(Mobile m, TimeSpan duration)
    {
        if (m.BeginAction<BaseWeapon>())
        {
            new ResetEquipTimer(m, duration).Start();
        }
    }

    public override bool CheckConflictingLayer(Mobile m, Item item, Layer layer)
    {
        if (base.CheckConflictingLayer(m, item, layer))
        {
            return true;
        }

        if (Layer == Layer.TwoHanded && layer == Layer.OneHanded)
        {
            m.SendLocalizedMessage(500214); // You already have something in both hands.
            return true;
        }

        if (Layer == Layer.OneHanded && layer == Layer.TwoHanded && item is not BaseShield &&
            item is not BaseEquipableLight)
        {
            m.SendLocalizedMessage(500215); // You can only wield one weapon at a time.
            return true;
        }

        return false;
    }

    public override bool AllowSecureTrade(Mobile from, Mobile to, Mobile newOwner, bool accepted) =>
        Ethic.CheckTrade(from, to, newOwner, this) &&
        base.AllowSecureTrade(from, to, newOwner, accepted);

    public override bool CanEquip(Mobile from)
    {
        if (!from.Player || from.AccessLevel >= AccessLevel.GameMaster)
        {
            return from.CanBeginAction<BaseWeapon>() && base.CanEquip(from);
        }

        if (!Ethic.CheckEquip(from, this))
        {
            return false;
        }

        if (!CheckRace(from))
        {
            return false;
        }

        if (from.Dex < DexRequirement)
        {
            from.SendMessage("You are not nimble enough to equip that.");
            return false;
        }

        if (from.Str < AOS.Scale(StrRequirement, 100 - GetLowerStatReq()))
        {
            from.SendLocalizedMessage(500213); // You are not strong enough to equip that.
            return false;
        }

        if (from.Int < IntRequirement)
        {
            from.SendMessage("You are not smart enough to equip that.");
            return false;
        }

        return from.CanBeginAction<BaseWeapon>() && base.CanEquip(from);
    }

    public override bool OnEquip(Mobile from)
    {
        if (!_enableInstaHit)
        {
            from.NextCombatTime = Core.TickCount + (int)GetDelay(from).TotalMilliseconds;
        }

        if (UseSkillMod && _accuracyLevel != WeaponAccuracyLevel.Regular)
        {
            m_SkillMod?.Remove();

            m_SkillMod = new DefaultSkillMod(AccuracySkill, "WeaponAccuracy", true, (int)_accuracyLevel * 5);
            from.AddSkillMod(m_SkillMod);
        }

        return true;
    }

    public override void OnAdded(IEntity parent)
    {
        base.OnAdded(parent);

        if (parent is Mobile from)
        {
            from.CheckStatTimers();
            from.Delta(MobileDelta.WeaponDamage);
        }
    }

    public override void OnRemoved(IEntity parent)
    {
        if (parent is not Mobile m)
        {
            return;
        }

        var serial = Serial;

        m.RemoveStatMod($"{serial}Str");
        m.RemoveStatMod($"{serial}Dex");
        m.RemoveStatMod($"{serial}Int");

        if (!_enableInstaHit && m.Weapon is BaseWeapon weapon)
        {
            m.NextCombatTime = Core.TickCount + (long)weapon.GetDelay(m).TotalMilliseconds;
        }

        if (UseSkillMod && m_SkillMod != null)
        {
            m_SkillMod.Remove();
            m_SkillMod = null;
        }

        if (m_MageMod != null)
        {
            m_MageMod.Remove();
            m_MageMod = null;
        }

        m.CheckStatTimers();

        m.Delta(MobileDelta.WeaponDamage);
    }

    public virtual SkillName GetUsedSkill(Mobile m, bool checkSkillAttrs)
    {
        SkillName sk;

        sk = Skill;

        if (sk != SkillName.Wrestling && !m.Player && !m.Body.IsHuman &&
            m.Skills.Wrestling.Value > m.Skills[sk].Value)
        {
            sk = SkillName.Wrestling;
        }
        return sk;
    }

    public virtual double GetAttackSkillValue(Mobile attacker, Mobile defender) =>
        attacker.Skills[GetUsedSkill(attacker, true)].Value;

    public virtual double GetDefendSkillValue(Mobile attacker, Mobile defender) =>
        defender.Skills[GetUsedSkill(defender, true)].Value;

    public virtual bool CheckHit(Mobile attacker, Mobile defender)
    {
        var atkWeapon = attacker.Weapon as BaseWeapon;
        var defWeapon = defender.Weapon as BaseWeapon;

        var atkSkill = attacker.Skills[atkWeapon?.Skill ?? SkillName.Wrestling];

        var atkValue = atkWeapon?.GetAttackSkillValue(attacker, defender) ?? 0.0;
        var defValue = defWeapon?.GetDefendSkillValue(attacker, defender) ?? 0.0;

        double ourValue, theirValue;

        var bonus = GetHitChanceBonus();

        ourValue = Math.Max(0.1, atkValue + 50.0);
        theirValue = Math.Max(0.1, defValue + 50.0);

        var chance = ourValue / (theirValue * 2.0) * 1.0 + (double)bonus / 100;

        chance = ModifyHitChance(attacker, defender, chance);

        return attacker.CheckSkill(atkSkill.SkillName, chance);
    }

    /// <summary>
    ///     Allows subclasses to modify the final hit chance before the dice roll.
    ///     Called after all standard AOS bonuses are applied but before the 2% floor.
    ///     Supports both additive adjustments (chance -= 0.12) and multiplicative ones (chance *= scalar).
    /// </summary>
    protected virtual double ModifyHitChance(Mobile attacker, Mobile defender, double chance) => chance;

    /// <summary>
    ///     Allows subclasses to modify the final post-bonus damage (e.g. range-based penalties)
    ///     before defender mitigation is applied. Mirrors <see cref="ModifyHitChance" />.
    /// </summary>
    protected virtual int ModifyDamage(Mobile attacker, Mobile defender, int damage) => damage;

    public virtual TimeSpan GetDelay(Mobile m)
    {
        double speed = Speed;

        if (speed == 0)
        {
            return TimeSpan.FromHours(1.0);
        }

        double delayInSeconds;

         var v = (m.Stam + 100) * (int)speed;

        if (v <= 0)
        {
            v = 1;
        }

        delayInSeconds = 15000.0 / v;

        return TimeSpan.FromSeconds(delayInSeconds);
    }

    public static bool CheckParry(Mobile defender)
    {
        if (defender == null)
        {
            return false;
        }

        var shield = defender.FindItemOnLayer<BaseShield>(Layer.TwoHanded);

        if (shield != null)
        {
            var chance = (defender.Skills.Parry.Value - shield.ArmorRating * 2.0) / 100.0;

            return defender.CheckSkill(SkillName.Parry, chance);
        }

        return false;
    }


    // Do I need this?
    public virtual int AbsorbDamageAOS(Mobile attacker, Mobile defender, int damage)
    {
        var blocked = false;

        if (defender.Player || defender.Body.IsHuman)
        {
            blocked = CheckParry(defender);

            if (blocked)
            {
                defender.FixedEffect(0x37B9, 10, 16);
                damage = 0;

                var shield = defender.FindItemOnLayer<BaseShield>(Layer.TwoHanded);

                shield?.OnHit(this, damage);
            }
        }

        if (!blocked)
        {
            var positionChance = Utility.RandomDouble();

            var armorItem = positionChance switch
            {
                < 0.07 => defender.NeckArmor,
                < 0.14 => defender.HandArmor,
                < 0.28 => defender.ArmsArmor,
                < 0.43 => defender.HeadArmor,
                < 0.65 => defender.LegsArmor,
                _      => defender.ChestArmor
            };

            if (armorItem is IWearableDurability armor)
            {
                armor.OnHit(this, damage); // call OnHit to lose durability
            }
        }

        return damage;
    }

    public virtual int AbsorbDamage(Mobile attacker, Mobile defender, int damage)
    {
        if (defender.FindItemOnLayer(Layer.TwoHanded) is BaseShield shield)
        {
            damage = shield.OnHit(this, damage);
        }

        var chance = Utility.RandomDouble();

        var armorItem = chance switch
        {
            < 0.07 => defender.NeckArmor,
            < 0.14 => defender.HandArmor,
            < 0.28 => defender.ArmsArmor,
            < 0.43 => defender.HeadArmor,
            < 0.65 => defender.LegsArmor,
            _      => defender.ChestArmor
        };

        if (armorItem is IWearableDurability armor)
        {
            damage = armor.OnHit(this, damage);
        }

        var virtualArmor = defender.VirtualArmor + defender.VirtualArmorMod;

        if (virtualArmor > 0)
        {
            var scalar = chance switch
            {
                < 0.14 => 0.07,
                < 0.28 => 0.14,
                < 0.43 => 0.15,
                < 0.65 => 0.22,
                _      => 0.35
            };

            var from = (int)(virtualArmor * scalar) / 2;
            var to = (int)(virtualArmor * scalar);

            damage -= Utility.Random(from, to - from + 1);
        }

        return damage;
    }

    public virtual int GetPackInstinctBonus(Mobile attacker, Mobile defender)
    {
        if (attacker.Player || defender.Player)
        {
            return 0;
        }

        if (attacker is not BaseCreature bc || bc.PackInstinct == PackInstinct.None)
        {
            return 0;
        }

        var master = bc.GetMaster();

        if (master == null)
        {
            return 0;
        }

        var inPack = 1;
        foreach (var m in defender.GetMobilesInRange<BaseCreature>(1))
        {
            if (m != attacker && (m.PackInstinct & bc.PackInstinct) != 0 && master == m.GetMaster() && m.Combatant == defender)
            {
                inPack++;
            }
        }

        return inPack switch
        {
            >= 5 => 100,
            4    => 75,
            3    => 50,
            2    => 25,
            _    => 0
        };
    }

    public virtual void OnHit(Mobile attacker, Mobile defender, double damageBonus = 1.0)
    {
        PlaySwingAnimation(attacker);
        PlayHurtAnimation(defender);

        attacker.PlaySound(GetHitAttackSound(attacker, defender));
        defender.PlaySound(GetHitDefendSound(attacker, defender));

        var damage = ComputeDamage(attacker, defender);

        /*
         * The following damage bonuses multiply damage by a factor.
         * Capped at x3 (300%).
         */
        var percentageBonus = 0;

        percentageBonus += (int)(damageBonus * 100) - 100;

        var cs = CheckSlayers(attacker, defender);

        if (cs != CheckSlayerResult.None)
        {
            if (cs == CheckSlayerResult.Slayer)
            {
                defender.FixedEffect(0x37B9, 10, 5);
            }

            percentageBonus += 100;
        }

        percentageBonus = Math.Min(percentageBonus, 300);

        damage = AOS.Scale(damage, 100 + percentageBonus);
        damage = ModifyDamage(attacker, defender, damage);

        var bcAtt = attacker as BaseCreature;
        var bcDef = defender as BaseCreature;

        bcAtt?.AlterMeleeDamageTo(defender, ref damage);
        bcDef?.AlterMeleeDamageFrom(attacker, ref damage);

        damage = AbsorbDamage(attacker, defender, damage);

        if (damage < 1)
        {
            damage = 1;
        }

        AddBlood(attacker, defender, damage);

        GetDamageTypes(
            attacker,
            out var phys,
            out var fire,
            out var cold,
            out var pois,
            out var nrgy,
            out var chaos,
            out var direct
        );

        var damageGiven = AOS.Damage(
            defender,
            attacker,
            damage,
            false,
            phys,
            fire,
            cold,
            pois,
            nrgy,
            chaos,
            direct,
            false,
            this is BaseRanged
        );

        if (damageGiven > 0)
        {
            var isAcidMonster =
                _maxHitPoints > 0 && MaxRange <= 1 &&
                defender is Slime or AcidElemental;

            // Stratics says 50% chance, seems more like 4%..
            if (isAcidMonster || Utility.Random(25) == 0)
            {
                if (isAcidMonster)
                {
                    attacker.LocalOverheadMessage(MessageType.Regular, 0x3B2, 500263); // *Acid blood scars your weapon!*
                }

                if (_hitPoints > 0)
                {
                    --HitPoints;
                }
                else if (_maxHitPoints > 1)
                {
                    --MaxHitPoints;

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

        bcAtt?.OnGaveMeleeAttack(defender, damage);
        bcDef?.OnGotMeleeAttack(attacker, damage);
    }

    public virtual CheckSlayerResult CheckSlayers(Mobile attacker, Mobile defender)
    {
        var atkWeapon = attacker.Weapon as BaseWeapon;
        var atkSlayer = SlayerGroup.GetEntryByName(atkWeapon?.Slayer ?? SlayerName.None);
        var atkSlayer2 = SlayerGroup.GetEntryByName(atkWeapon?.Slayer2 ?? SlayerName.None);

        if (atkSlayer?.Slays(defender) == true || atkSlayer2?.Slays(defender) == true)
        {
            return CheckSlayerResult.Slayer;
        }

        return CheckSlayerResult.None;
    }

    public virtual void AddBlood(Mobile attacker, Mobile defender, int damage)
    {
        if (damage <= 0)
        {
            return;
        }

        new Blood().MoveToWorld(defender.Location, defender.Map);

        var extraBlood = Utility.RandomMinMax(3, 4);

        for (var i = 0; i < extraBlood; i++)
        {
            new Blood().MoveToWorld(
                new Point3D(
                    defender.X + Utility.RandomMinMax(-1, 1),
                    defender.Y + Utility.RandomMinMax(-1, 1),
                    defender.Z
                ),
                defender.Map
            );
        }
    }

    public virtual void GetDamageTypes(
        Mobile wielder, out int phys, out int fire, out int cold, out int pois,
        out int nrgy, out int chaos, out int direct
    )
    {
        phys = 100;
        fire = 0;
        cold = 0;
        pois = 0;
        nrgy = 0;
        chaos = 0;
        direct = 0;
    }

    public virtual void OnMiss(Mobile attacker, Mobile defender)
    {
        PlaySwingAnimation(attacker);
        attacker.PlaySound(GetMissAttackSound(attacker, defender));
        defender.PlaySound(GetMissDefendSound(attacker, defender));
    }

    public virtual void GetBaseDamageRange(Mobile attacker, out int min, out int max)
    {
        if (attacker is BaseCreature c)
        {
            if (c.DamageMin >= 0)
            {
                min = c.DamageMin;
                max = c.DamageMax;
                return;
            }

            if (this is Fists && !c.Body.IsHuman)
            {
                min = c.Str / 28;
                max = c.Str / 28;
                return;
            }
        }

        min = MinDamage;
        max = MaxDamage;
    }

    public virtual double GetBaseDamage(Mobile attacker)
    {
        GetBaseDamageRange(attacker, out var min, out var max);

        var damage = Utility.RandomMinMax(min, max);

        /* Apply damage level offset
         * : Regular : 0
         * : Ruin    : 1
         * : Might   : 3
         * : Force   : 5
         * : Power   : 7
         * : Vanq    : 9
         */
        if (_damageLevel != WeaponDamageLevel.Regular)
        {
            // Toward the end of T2A, calculations were changed
            if (!Core.T2A)
            {
                damage += (int)_damageLevel;
            }
            else
            {
                damage += 2 * (int)_damageLevel - 1;
            }
        }

        return damage;
    }

    public virtual double GetBonus(double value, double scalar, double threshold, double offset)
    {
        var bonus = value * scalar;

        if (value >= threshold)
        {
            bonus += offset;
        }

        return bonus / 100;
    }

    public virtual int GetHitChanceBonus() => 0;

    public virtual int GetDamageBonus() => VirtualDamageBonus;

    public virtual double ScaleDamageOld(Mobile attacker, double damage, bool checkSkills)
    {
        if (checkSkills)
        {
            // Passively check tactics for gain
            attacker.CheckSkill(SkillName.Tactics, 0.0, attacker.Skills.Tactics.Cap);

            // Passively check Anatomy for gain
            attacker.CheckSkill(SkillName.Anatomy, 0.0, attacker.Skills.Anatomy.Cap);

            if (Type == WeaponType.Axe)
            {
                // Passively check Lumberjacking for gain
                attacker.CheckSkill(SkillName.Lumberjacking, 0.0, 100.0);
            }
        }

        /* Compute tactics modifier
         * :   0.0 = 50% loss
         * :  50.0 = unchanged
         * : 100.0 = 50% bonus
         */
        damage += damage * ((attacker.Skills.Tactics.Value - 50.0) / 100.0);

        /* Compute strength modifier
         * : 1% bonus for every 5 strength
         */
        var modifiers = attacker.Str / 5.0 / 100.0;

        /* Compute anatomy modifier
         * : 1% bonus for every 5 points of anatomy
         * : +10% bonus at Grandmaster or higher
         */
        var anatomyValue = attacker.Skills.Anatomy.Value;
        modifiers += anatomyValue / 5.0 / 100.0;

        if (anatomyValue >= 100.0)
        {
            modifiers += 0.1;
        }

        /* Compute lumberjacking bonus
         * : 1% bonus for every 5 points of lumberjacking
         * : +10% bonus at Grandmaster or higher
         */
        if (Type == WeaponType.Axe)
        {
            var lumberValue = attacker.Skills.Lumberjacking.Value;

            modifiers += lumberValue / 5.0 / 100.0;

            if (lumberValue >= 100.0)
            {
                modifiers += 0.1;
            }
        }

        // Quality bonus:
        if (_quality != WeaponQuality.Regular)
        {
            modifiers += ((int)_quality - 1) * 0.2;
        }

        // Virtual damage bonus:
        if (VirtualDamageBonus != 0)
        {
            modifiers += VirtualDamageBonus / 100.0;
        }

        // Apply bonuses
        damage += damage * modifiers;

        return ScaleDamageByDurability((int)damage);
    }

    public virtual int ScaleDamageByDurability(int damage)
    {
        var scale = 100;

        if (_maxHitPoints > 0)
        {
            if (_hitPoints >= _maxHitPoints * 0.90)
            {
                scale = 110;
            }
            else
            {
            scale = 50 + 50 * _hitPoints / _maxHitPoints;
            }
        }

        return AOS.Scale(damage, scale);
    }

    public virtual int ComputeDamage(Mobile attacker, Mobile defender)
    {
        var damage = (int)ScaleDamageOld(attacker, GetBaseDamage(attacker), true);

        // pre-AOS, halve damage if the defender is a player or the attacker is not a player
        if (defender is PlayerMobile || attacker is not PlayerMobile)
        {
            damage /= 2;
        }

        return damage;
    }

    public virtual void PlayHurtAnimation(Mobile from)
    {
        if (from.Mounted)
        {
            return;
        }

        int action;
        int frames;

        switch (from.Body.Type)
        {
            case BodyType.Sea:
            case BodyType.Animal:
                {
                    action = 7;
                    frames = 5;
                    break;
                }
            case BodyType.Monster:
                {
                    action = 10;
                    frames = 4;
                    break;
                }
            case BodyType.Human:
                {
                    action = 20;
                    frames = 5;
                    break;
                }
            default:
                {
                    return;
                }
        }

        from.Animate(action, frames, 1, true, false, 0);
    }

    public virtual void PlaySwingAnimation(Mobile from)
    {
        int action;

        switch (from.Body.Type)
        {
            case BodyType.Sea:
            case BodyType.Animal:
                {
                    action = Utility.Random(5, 2);
                    break;
                }
            case BodyType.Monster:
                {
                    switch (Animation)
                    {
                        default:
                            {
                                action = Utility.Random(4, 3);
                                break;
                            }
                        case WeaponAnimation.ShootBow:
                            {
                                return; // 7
                            }
                        case WeaponAnimation.ShootXBow:
                            {
                                return; // 8
                            }
                    }

                    break;
                }
            case BodyType.Human:
                {
                    if (!from.Mounted)
                    {
                        action = (int)Animation;
                    }
                    else
                    {
                        action = Animation switch
                        {
                            WeaponAnimation.Wrestle   => 26,
                            WeaponAnimation.Bash1H    => 26,
                            WeaponAnimation.Pierce1H  => 26,
                            WeaponAnimation.Slash1H   => 26,
                            WeaponAnimation.Bash2H    => 29,
                            WeaponAnimation.Pierce2H  => 29,
                            WeaponAnimation.Slash2H   => 29,
                            WeaponAnimation.ShootBow  => 27,
                            WeaponAnimation.ShootXBow => 28,
                            _                         => 26
                        };
                    }

                    break;
                }
            default:
                {
                    return;
                }
        }

        from.Animate(action, 7, 1, true, false, 0);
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
            if (name != null)
            {
                list.Add(1053099, $"{oreType:#}\t{name}"); // ~1_oretype~ ~2_armortype~
            }
            else
            {
                list.Add(1053099, $"{oreType:#}\t{LabelNumber:#}"); // ~1_oretype~ ~2_armortype~
            }
        }
        else if (name == null)
        {
            list.Add(LabelNumber);
        }
        else
        {
            list.Add(name);
        }

        if (!string.IsNullOrEmpty(_engravedText))
        {
            list.Add(1062613, _engravedText);
        }
    }

    // Do I need this?
    public virtual int GetLuckBonus() => CraftResources.GetInfo(_resource)?.AttributeInfo?.WeaponLuck ?? 0;

    public override void GetProperties(IPropertyList list)
    {
        base.GetProperties(list);

        // Crafter
        if (_crafter != null)
        {
            list.Add(1050043, _crafter); // crafted by ~1_NAME~
        }

        // Qaulity
        if (_quality == WeaponQuality.Exceptional)
        {
            list.Add(1060636); // exceptional
        }

        //Faction
        if (m_FactionState != null)
        {
            list.Add(1041350); // faction item
        }

        // Uses
        if (this is IUsesRemaining usesRemaining && usesRemaining.ShowUsesRemaining)
        {
            list.Add(1060584, usesRemaining.UsesRemaining); // uses remaining: ~1_val~
        }

        // Poison charges
        if (_poison != null && _poisonCharges > 0)
        {
            list.Add(1062412 + _poison.Level, _poisonCharges);
        }

        if (_identified)
        {
            if (_slayer != SlayerName.None)
            {
                var entry = SlayerGroup.GetEntryByName(_slayer);
                if (entry != null)
                {
                    list.Add(1042971, $"<BASEFONT COLOR=#C87DFF>{Localization.GetText(entry.Title)}</BASEFONT>");
                }
            }

            if (_slayer2 != SlayerName.None)
            {
                var entry = SlayerGroup.GetEntryByName(_slayer2);
                if (entry != null)
                {
                    list.Add(1042971, $"<BASEFONT COLOR=#C87DFF>{Localization.GetText(entry.Title)}</BASEFONT>");
                }
            }

            if (_durabilityLevel != WeaponDurabilityLevel.Regular)
            {
                var text = Localization.GetText(1038000 + (int)_durabilityLevel);
                list.Add(1042971, $"<BASEFONT COLOR=#75B8FF>{text}</BASEFONT>");
            }

            if (_damageLevel != WeaponDamageLevel.Regular)
            {
                var text = Localization.GetText(1038015 + (int)_damageLevel);
                list.Add(1042971, $"<BASEFONT COLOR=#FFD24D>{text}</BASEFONT>");
            }

            if (_accuracyLevel != WeaponAccuracyLevel.Regular)
            {
                var text = Localization.GetText(1038010 + (int)_accuracyLevel);
                list.Add(1042971, $"<BASEFONT COLOR=#66E085>{text}</BASEFONT>");
            }
        }
        else if (_slayer != SlayerName.None || _slayer2 != SlayerName.None ||
                 _durabilityLevel != WeaponDurabilityLevel.Regular || _damageLevel != WeaponDamageLevel.Regular ||
                 _accuracyLevel != WeaponAccuracyLevel.Regular)
        {
            list.Add(1042971, "<BASEFONT COLOR=#FF5555>Unidentified</BASEFONT>");
        }

        list.Add(1061168, $"{MinDamage}\t{MaxDamage}"); // weapon damage ~1_val~ - ~2_val~

        list.Add(1061167, $"{Speed}");

        if (MaxRange > 1)
        {
            list.Add(1061169, MaxRange); // range ~1_val~
        }

        if (StrRequirement > 0)
        {
            list.Add(1061170, StrRequirement); // strength requirement ~1_val~
        }

        if (Layer == Layer.TwoHanded)
        {
            list.Add(1061171); // two-handed weapon
        }
        else
        {
            list.Add(1061824); // one-handed weapon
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

        if (_quality == WeaponQuality.Exceptional)
        {
            attrs.Add(new EquipInfoAttribute(1018305 - (int)_quality));
        }

        if (_identified)
        {
            if (_slayer != SlayerName.None)
            {
                var entry = SlayerGroup.GetEntryByName(_slayer);
                if (entry != null)
                {
                    attrs.Add(new EquipInfoAttribute(entry.Title));
                }
            }

            if (_slayer2 != SlayerName.None)
            {
                var entry = SlayerGroup.GetEntryByName(_slayer2);
                if (entry != null)
                {
                    attrs.Add(new EquipInfoAttribute(entry.Title));
                }
            }

            if (_durabilityLevel != WeaponDurabilityLevel.Regular)
            {
                attrs.Add(new EquipInfoAttribute(1038000 + (int)_durabilityLevel));
            }

            if (_damageLevel != WeaponDamageLevel.Regular)
            {
                attrs.Add(new EquipInfoAttribute(1038015 + (int)_damageLevel));
            }

            if (_accuracyLevel != WeaponAccuracyLevel.Regular)
            {
                attrs.Add(new EquipInfoAttribute(1038010 + (int)_accuracyLevel));
            }
        }
        else if (_slayer != SlayerName.None || _slayer2 != SlayerName.None ||
                 _durabilityLevel != WeaponDurabilityLevel.Regular || _damageLevel != WeaponDamageLevel.Regular ||
                 _accuracyLevel != WeaponAccuracyLevel.Regular)
        {
            attrs.Add(new EquipInfoAttribute(1038000)); // Unidentified
        }

        if (_poison != null && _poisonCharges > 0)
        {
            attrs.Add(new EquipInfoAttribute(1017383, _poisonCharges));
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

    public virtual void OnSingleClickPreUOTD(Mobile from)
    {
        var isMagicItem = _durabilityLevel > WeaponDurabilityLevel.Regular ||
                          _accuracyLevel > WeaponAccuracyLevel.Regular ||
                          _damageLevel > WeaponDamageLevel.Regular ||
                          _slayer != SlayerName.None;

        // 1. Display the main item name
        if (isMagicItem && !_identified)
        {
            LabelTo(from, $"an unidentified {Name ?? Localization.GetText(LabelNumber).ToLowerInvariant()}");
        }
        else
        {
            var name = Name;
            var articleAnName = (TileData.ItemTable[ItemID].Flags & TileFlag.ArticleAn) != 0;

            if (isMagicItem)
            {
                var builder = new ValueStringBuilder(stackalloc char[160]);

                var durabilityText = DurabilityText(out var articleAnDurability);
                if (durabilityText != null)
                {
                    builder.AppendSpaceWithArticle(durabilityText, articleAnDurability);
                }

                var accuracyText = AccuracyText(out var articleAnAccuracy);
                if (accuracyText != null)
                {
                    builder.AppendSpaceWithArticle(accuracyText, articleAnAccuracy);
                }

                var slayerEntry = SlayerGroup.GetEntryByName(_slayer);
                if (slayerEntry != null)
                {
                    builder.AppendSpaceWithArticle(slayerEntry.SlayerText(out var articleAnSlayer), articleAnSlayer);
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

                var weaponDamageText = WeaponDamageText;
                if (weaponDamageText != null)
                {
                    builder.Append($" of {weaponDamageText}");
                }

                // TODO: Spells (of Ghoul's Touch)

                LabelTo(from, builder.ToString());
                builder.Dispose();
            }
            else
            {
                // Handles regular, non-magic, or crafted weapons
                name ??= $"{(articleAnName ? "an" : "a")} {Localization.GetText(LabelNumber).ToLowerInvariant()}";

                if (Crafter == null)
                {
                    LabelTo(from, Quality == WeaponQuality.Exceptional ? $"{name} of exceptional quality" : name);
                }
                else
                {
                    LabelTo(
                        from,
                        Quality == WeaponQuality.Exceptional
                            ? $"{name} crafted with exceptional quality by {Crafter}"
                            : $"{name} crafted by {Crafter}"
                    );
                }
            }
        }

        // --- Custom UOR Stat Display ---
        // Hidden if Identified
        if (!isMagicItem || _identified)
        {
            // Show Damage (including Crafted Damage Bonus & Magic Damage Level)
            int displayMin = MinDamage;
            int displayMax = MaxDamage;

            if (_damageLevel != WeaponDamageLevel.Regular)
            {
                int magicOffset = !Core.T2A ? (int)_damageLevel : 2 * (int)_damageLevel - 1;
                displayMin += magicOffset;
                displayMax += magicOffset;
            }

            if (_craftDamageBonus > 0)
            {
                displayMin = (int)Math.Round(displayMin * (1.0 + _craftDamageBonus / 100.0));
                displayMax = (int)Math.Round(displayMax * (1.0 + _craftDamageBonus / 100.0));
            }
            else if (_quality == WeaponQuality.Low)
            {
                displayMin = (int)Math.Round(displayMin * 0.8);
                displayMax = (int)Math.Round(displayMax * 0.8);
            }

            if (_craftDamageBonus > 0)
            {
                LabelTo(from, $"Crafted Damage Bonus: +{_craftDamageBonus}%");
            }

            LabelTo(from, $"Damage: {displayMin} to {displayMax}");

            // Show Weapon Speed
            LabelTo(from, $"Speed: {Speed}");

            // Show Strength Requirement
            int strReq = StrRequirement; // Usually named StrRequirement or DefStrReq depending on the emulator version
            if (strReq > 0)
            {
                LabelTo(from, $"Strength Requirement: {strReq}");
            }

            // Show Durability
            if (MaxHitPoints > 0)
            {
                LabelTo(from, $"Durability: {HitPoints} / {MaxHitPoints}");
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string DurabilityText(out bool articleAn)
    {
        articleAn = _durabilityLevel is WeaponDurabilityLevel.Indestructible;
        return _durabilityLevel switch
        {
            WeaponDurabilityLevel.Durable        => "durable",
            WeaponDurabilityLevel.Substantial    => "substantial",
            WeaponDurabilityLevel.Massive        => "massive",
            WeaponDurabilityLevel.Fortified      => "fortified",
            WeaponDurabilityLevel.Indestructible => "indestructible",
            _                                    => null
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string AccuracyText(out bool articleAn)
    {
        articleAn = _accuracyLevel is WeaponAccuracyLevel.Accurate or WeaponAccuracyLevel.Eminently;
        return _accuracyLevel switch
        {
            WeaponAccuracyLevel.Accurate     => "accurate",
            WeaponAccuracyLevel.Surpassingly => "surpassingly accurate",
            WeaponAccuracyLevel.Eminently    => "eminently accurate",
            WeaponAccuracyLevel.Exceedingly  => "exceedingly accurate",
            WeaponAccuracyLevel.Supremely    => "supremely accurate",
            _                                => null
        };
    }

    private string WeaponDamageText
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _damageLevel switch
        {
            WeaponDamageLevel.Ruin  => "ruin",
            WeaponDamageLevel.Might => "might",
            WeaponDamageLevel.Force => "force",
            WeaponDamageLevel.Power => "power",
            WeaponDamageLevel.Vanq  => "vanquishing",
            _                       => null
        };
    }

    public virtual int GetHitAttackSound(Mobile attacker, Mobile defender)
    {
        var sound = attacker.GetAttackSound();
        return sound == -1 ? HitSound : sound;
    }

    public virtual int GetHitDefendSound(Mobile attacker, Mobile defender) => defender.GetHurtSound();

    public virtual int GetMissAttackSound(Mobile attacker, Mobile defender) =>
        attacker.GetAttackSound() == -1 ? MissSound : -1;

    public virtual int GetMissDefendSound(Mobile attacker, Mobile defender) => -1;

    public virtual void DoLowerAttack(Mobile from, Mobile defender)
    {
        if (HitLower.ApplyAttack(defender))
        {
            defender.PlaySound(0x28E);
            Effects.SendTargetEffect(defender, 0x37BE, 1, 4, 0xA, 3);
        }
    }

    public virtual void DoLowerDefense(Mobile from, Mobile defender)
    {
        if (HitLower.ApplyDefense(defender))
        {
            defender.PlaySound(0x28E);
            Effects.SendTargetEffect(defender, 0x37BE, 1, 4, 0x23, 3);
        }
    }

    [AfterDeserialization]
    private void AfterDeserialization()
    {
        var parentMobile = Parent as Mobile;

        if (UseSkillMod && _accuracyLevel != WeaponAccuracyLevel.Regular && parentMobile != null)
        {
            m_SkillMod = new DefaultSkillMod(AccuracySkill, "WeaponAccuracy", true, (int)_accuracyLevel * 5);
            parentMobile.AddSkillMod(m_SkillMod);
        }

        parentMobile?.CheckStatTimers();

        if (_hitPoints <= 0 && _maxHitPoints <= 0)
        {
            _hitPoints = _maxHitPoints = Utility.RandomMinMax(InitMinHits, InitMaxHits);
        }
    }

    private class ResetEquipTimer : Timer
    {
        private readonly Mobile m_Mobile;

        public ResetEquipTimer(Mobile m, TimeSpan duration) : base(duration) => m_Mobile = m;

        protected override void OnTick()
        {
            m_Mobile.EndAction<BaseWeapon>();
        }
    }

}

public enum CheckSlayerResult
{
    None,
    Slayer,
    Opposition
}
