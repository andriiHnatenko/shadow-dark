using ShadowDark.Core.Domain.Models.Spells;
using ShadowDark.DataMigrator.DataDamps.Abstract;
using Range = ShadowDark.Core.Domain.Models.Range;
namespace ShadowDark.DataMigrator.DataDamps;

public class SpellsDataDamp : BaseDataDamp<Spell>
{
    public SpellsDataDamp() : base([
        //wizard
        Alarm, BurningHands, CharmPerson, DetectMagic, FeatherFall, FloatingDisk, HoldPortal, Light, MageArmor, MagicMissile, ProtectionFromEvil, Sleep,
        AcidArrow, AlterSelf, DetectThoughts, FixedObject, HoldPerson, Invisibility, Knock, Levitate, MirrorImage, MistyStep, Silence, Web,
        AnimateDead, DispelMagic, Fabricate, Fireball, Fly, GaseousForm, Illusion, LightningBolt, MagicCircle, ProtectionFromEnergy, Sending, SpeakWithDead,
        ArcaneEye, Cloudkill, Confusion, ControlWater, DimensionDoor, Divination, Passwall, Polymorph, ResilientSphere, Stoneskin, Telekinesis, WallOfForce,
        AntimagicShell, CreateUndead, Disintegrate, HoldMonster, PlaneShift, PowerWordKill, PrismaticOrb, Scrying, Shapechange, SummonExtraplanar, Teleport, Wish,

        //priest
        CureWounds, HolyWeapon, LightPriest, ProtectionFromEvilPriest, ShieldOfFaith, TurnUndead,
        Augury, Bless, BlindDeafen, CleansingWeapon, Smite, ZoneOfTruth,
        Command, LayToRest, MassCure, RebukeUnholy, Restoration, SpeakWithDeadPriest,
        Commune, ControlWaterPriest, FlameStrike, PillarOfSalt, Regenerate, Wrath,
        DivineVengeance, Dominion, Heal, Judgment, PlaneShiftPriest, Prophecy,

        //witch
        Cauldron, CharmPersonWitch, Eyebite, Fog, Hypnotize, OakAshThorn, Puppet, Shadowdance, Willowman, Witchlight,
        AlterSelfWith, AuguryWith, Bogboil, Cacklerot, CatsEye, FrogRain, InvisibilityWitch, Poison, Spidersilk, Toadstool,
        Broomstick, Coven, DivinationWitch, Howl, Mistletoe, PinDoll, SpeakWithDeadWitch, Swarm, VoidStare, Whisper,
        Beguile, CloakOfNight, Curse, DimensionDoorWitch, Glassbones, Moonbeam, Nightmare, PolymorphWitch,
        Anathema, Dreamwalk, Enfeeble, FingerOfDeath, MotherOfNight, ScryingWitch, ShapechangeWitch, SoulJar
        ])
    {
    }

    #region Wizard

    #region Tier 1
    public static readonly Spell Alarm = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Alarm",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "1 day",
        Range = Range.CloseRange,
        Description = "You touch one object, such as a door threshold, setting a magical alarm on it. If any creature you do not designate while casting the spell touches or crosses past the object, a magical bell sounds in your head."
    };

    public static readonly Spell BurningHands = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Burning Hands",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "You spread your fingers with thumbs touching, unleashing a circle of flame that fills a close area around where you stand. Creatures within the area of effect take 1d6 damage. Unattended flammable objects ignite."
    };

    public static readonly Spell CharmPerson = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Charm Person",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "1d8 days",
        Range = Range.NearRange,
        Description = "You magically beguile one humanoid of LV 2 or less within near range, who regards you as a friend for the duration. The spell ends if you or your allies do anything harmful to the target. The target knows it was magically charmed after the spell ends."
    };

    public static readonly Spell DetectMagic = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Detect Magic",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You can sense the presence of magic within near range for the spell's duration. If you focus for two rounds, you discern its general properties. Full barriers block this spell."
    };

    public static readonly Spell FeatherFall = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Feather Fall",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You may make an attempt to cast this spell when you fall. Your rate of descent slows so that you land safely on your feet."
    };

    public static readonly Spell FloatingDisk = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Floating Disk",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.NearRange,
        Description = "You create a floating, circular disk of force with a concave center. It can carry up to 20 gear slots. It hovers at waist level and automatically stays within near of you. It can't cross over dropoffs or pits taller than a human."
    };

    public static readonly Spell HoldPortal = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Hold Portal",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.NearRange,
        Description = "You magically hold a portal closed for the duration. A creature must make a successful STR check vs. your spellcasting check to open the portal. The knock spell ends this spell."
    };

    public static readonly Spell Light = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Light",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "1 hour real time",
        Range = Range.CloseRange,
        Description = "One object you touch glows with bright, heatless light, illuminating out to a near distance for 1 hour of real time."
    };

    public static readonly Spell MageArmor = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Mage Armor",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.CloseRange,//TODO: self range
        Description = "An invisible layer of magical force protects your vitals. Your armor class becomes 14 (18 on a critical spellcasting check) for the spell's duration."
    };

    public static readonly Spell MagicMissile = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Magic Missile",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "You have advantage on your check to cast this spell. A glowing bolt of force streaks from your open hand, dealing 1d4 damage to one target."
    };

    public static readonly Spell ProtectionFromEvil = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Protection from Evil",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "For the spell's duration, chaotic beings have disadvantage on attack rolls and hostile spellcasting checks against the target. These beings also can't possess, compel, or beguile it. When cast on an already possessed target, the possessing entity makes a CHA check vs. the last spellcasting check. On a failure, the entity is expelled."
    };

    public static readonly Spell Sleep = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Sleep",
        Tier = SpellTier.First,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "You weave a lulling spell that fills a near-sized cube extending from you. Creatures in the area of effect fall into a deep sleep if they are LV 2 or less. Vigorous shaking or being injured wakes them."
    };

    #endregion

    #region Tier 2
    public static readonly Spell AcidArrow = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Acid Arrow",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You conjure a corrosive bolt that hits one foe, dealing 1d6 damage a round. The bolt remains in the target for as long as you focus."
    };

    public static readonly Spell AlterSelf = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Alter Self",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.CloseRange, //TODO: self
        Description = "You magically change your physical form, gaining one feature that modifies your existing anatomy. For example, you can grow functional gills on your neck or bear claws on your fingers. This spell can't grow wings or limbs."
    };

    public static readonly Spell DetectThoughts = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Detect Thoughts",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You peer into the mind of one creature you can see within range. Each round, you learn the target's immediate thoughts. On its turn, the target makes a Wisdom check vs. your last spellcasting check. If the target succeeds, it notices your presence in its mind and the spell ends."
    };

    public static readonly Spell FixedObject = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Fixed Object",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "An object you touch that weighs no more than 5 pounds becomes fixed in its current location. It can support up to 5,000 pounds of weight for the duration of the spell."
    };

    public static readonly Spell HoldPerson = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Hold Person",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You magically paralyze one humanoid creature of LV 4 or less you can see within range."
    };

    public static readonly Spell Invisibility = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Invisibility",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.CloseRange,
        Description = "A creature you touch becomes invisible for the spell's duration. The spell ends if the target attacks or casts a spell."
    };

    public static readonly Spell Knock = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Knock",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "A door, window, gate, chest, or portal you can see within range instantly opens, defeating all mundane locks and barriers. This spell creates a loud knock audible to all within earshot."
    };

    public static readonly Spell Levitate = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Levitate",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self
        Description = "You can float a near distance vertically per round on your turn. You can also push against solid objects to move horizontally."
    };

    public static readonly Spell MirrorImage = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Mirror Image",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.CloseRange, //TODO: self
        Description = "You create a number of illusory duplicates of yourself equal to half your level rounded down (minimum 1). The duplicates surround you and mimic you. Each time a creature attacks you, the attack misses and causes one of the duplicates to evaporate. If all of the illusions have disappeared, the spell ends."
    };

    public static readonly Spell MistyStep = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Misty Step",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self
        Description = "In a puff of smoke, you teleport a near distance to an area you can see."
    };

    public static readonly Spell Silence = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Silence",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You magically mute sound in a near cube within the spell's range. Creatures inside the area are deafened, and any sounds they create cannot be heard."
    };

    public static readonly Spell Web = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Web",
        Tier = SpellTier.Second,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.FarRange,
        Description = "You create a near-sized cube of sticky, dense spider web within the spell's range. A creature stuck in the web can't move and must succeed on a Strength check vs. your spellcasting check to free itself."
    };

    #endregion

    #region Tier 3
    public static readonly Spell AnimateDead = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Animate Dead",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "1 day",
        Range = Range.CloseRange,
        Description = "You touch one humanoid's remains, and it rises as a zombie or skeleton under your control. The remains must have at least three limbs and its head intact. The undead creature acts on your turn. After 1 day, the creature collapses into grave dust."
    };

    public static readonly Spell DispelMagic = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Dispel Magic",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "End one spell that affects one target you can see in range."
    };

    public static readonly Spell Fabricate = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Fabricate",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.NearRange,
        Description = "This spell can't target creatures. You turn a tree-sized collection of raw materials into a finished work. For example, you convert a pile of bricks or rocks into a bridge. The finished work converts back to raw materials when the spell ends."
    };

    public static readonly Spell Fireball = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Fireball",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "You hurl a small flame that erupts into a fiery blast. All creatures in a near-sized cube around where the flame lands take 4d6 damage."
    };

    public static readonly Spell Fly = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Fly",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.CloseRange, //TODO: self
        Description = "Your feet lift from the ground, and you take to the air like a hummingbird. You can fly near for the spell's duration and are able to hover in place."
    };

    public static readonly Spell GaseousForm = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Gaseous Form",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.CloseRange, //TODO: self
        Description = "You and your gear turn into a cloud of smoke for the spell's duration. You can fly and pass through any gap that smoke could. You can sense the terrain and any movement around you out to a near distance. You can't cast spells while in this form."
    };

    public static readonly Spell Illusion = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Illusion",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You create a convincing visible and audible illusion that fills up to a near-sized cube in range. The illusion cannot cause harm, but creatures who believe the illusion is real react to it as though it were. A creature who inspects the illusion from afar must pass a Wisdom check vs. your last spellcasting check to perceive the false nature of the illusion. Touching the illusion also reveals its false nature."
    };

    public static readonly Spell LightningBolt = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Lightning Bolt",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "You shoot a blue-white ray of lightning from your hands, hitting all creatures in a straight line out to a far distance. Creatures struck by the lightning take 3d6 damage."
    };

    public static readonly Spell MagicCircle = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Magic Circle",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You conjure a circle of runes out to near-sized cube centered on yourself and name a type of creature (for example, demons). For the spell's duration, creatures of the chosen type cannot attack or cast a hostile spell on anyone inside the circle. The chosen creatures also can't possess, compel, or beguile anyone inside the circle."
    };

    public static readonly Spell ProtectionFromEnergy = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Protection from Energy",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "One creature you touch becomes impervious to the wild fury of the elements. Choose fire, cold, or electricity. For the spell's duration, the target is immune to harm from energy of the chosen type."
    };

    public static readonly Spell Sending = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Sending",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.FarRange, //TODO: UnlimitedRange
        Description = "You send a brief, mental message to any creature with whom you are familiar who is on the same plane."
    };

    public static readonly Spell SpeakWithDead = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Speak with Dead",
        Tier = SpellTier.Third,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "A dead body you touch answers your questions in a distant, wheezing voice. You can ask the dead body up to three yes or no questions (one at a time). The GM truthfully answers 'yes' or 'no' to each. If you cast this spell more than once in 24 hours, treat a failed spellcasting check for it as a critical failure instead."
    };

    #endregion

    #region Tier 4
    public static readonly Spell ArcaneEye = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Arcane Eye",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You conjure an invisible, grape-sized eye within range. You can see through the eye. It can see in the dark out to near range, fly near on your turn, and squeeze through openings as narrow as a keyhole."
    };

    public static readonly Spell Cloudkill = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cloudkill",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.FarRange,
        Description = "A putrid cloud of yellow poison fills a near-sized cube within range. It spreads around corners. Creatures inside the cloud are blinded and take 2d6 damage at the beginning of their turns. A creature of level 9 or less that ends its turn fully inside the cloud dies."
    };

    public static readonly Spell Confusion = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Confusion",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You mesmerize one creature you can see in range. The target can't take actions, and it moves in a random direction on its turn. If the target is LV 9+, it may make a WIS check vs. your last spellcasting check at the start of its turn to end the spell."
    };

    public static readonly Spell ControlWater = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Control Water",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You move and shape water. You can cause a section of water up to 100 feet in width and depth to change shape, defy gravity, or flow in a different direction."
    };

    public static readonly Spell DimensionDoor = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Dimension Door",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range,
        Description = "You teleport yourself and up to one other willing creature to any point you can see."
    };

    public static readonly Spell Divination = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Divination",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You throw the divining bones or peer into the blackness between the stars, seeking a portent. You can ask the GM one yes or no question. The GM truthfully answers 'yes' or 'no'. If you cast this spell more than once in 24 hours, treat a failed spellcasting check for it as a critical failure instead."
    };

    public static readonly Spell Passwall = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Passwall",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "A tunnel of your height opens in a barrier you touch and lasts for the duration. The passage can be up to near distance in length and must be in a straight line."
    };

    public static readonly Spell Polymorph = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Polymorph",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.CloseRange,
        Description = "You transform a creature you touch into another natural creature you choose of equal or smaller size. Any gear the target carries melds into its new form. The target gains the creature's physical stats and features, but it retains its non-physical stats and features. If the target goes to 0 hit points, it reverts to its true form at half its prior hit points."
    };

    public static readonly Spell ResilientSphere = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Resilient Sphere",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "You conjure a weightless, glassy sphere around you that extends out to close range. For the spell's duration, nothing can pass through or crush the sphere. You can roll the sphere a near distance on your turn."
    };

    public static readonly Spell Stoneskin = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Stoneskin",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "10 rounds",
        Range = Range.CloseRange, //TODO: self range
        Description = "Your skin becomes like granite. For the spell's duration, your armor class becomes 17 (20 on a critical spellcasting check)."
    };

    public static readonly Spell Telekinesis = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Telekinesis",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You lift a creature or object with your mind. Choose a target that weighs 1,000 pounds or less. You can move it a near distance in any direction and hold it in place."
    };

    public static readonly Spell WallOfForce = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Wall of Force",
        Tier = SpellTier.Fourth,
        Type = SpellType.Wizard,
        Duration = "5 rounds",
        Range = Range.NearRange,
        Description = "You lift your hands, conjuring a transparent wall of force. The thin wall must be contiguous and can cover a near-sized area in width and length. You choose its shape. Nothing on the same plane can physically pass through the wall."
    };
    #endregion

    #region Tier 5
    public static readonly Spell AntimagicShell = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Antimagic Shell",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self rang
        Description = "An invisible, near-sized cube of null-magic appears centered on you. Within the cube, no spells can be cast. Magic items and spells have no effect in the zone, and no magic can enter. The cube moves with you. Spells such as dispel magic have no effect on it. Another antimagic shell does not affect this one."
    };

    public static readonly Spell CreateUndead = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Create Undead",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "1 day",
        Range = Range.CloseRange,
        Description = "You conjure a vengeful undead creature to do your bidding. When you cast this spell, you choose to summon either a wight or wraith. It appears next to you and is under your control. The undead creature acts on your turn. After 1 day, it melts away into smoke."
    };

    public static readonly Spell Disintegrate = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Disintegrate",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "A green ray shoots from your finger and turns a creature or object into ash. A target creature of LV 5 or less instantly dies. If it is LV 6+, it takes 3d8 damage instead. A non-magical object up to the size of a large tree is destroyed."
    };

    public static readonly Spell HoldMonster = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Hold Monster",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You paralyze one creature you can see within range. If the target is LV 9+, it may make a STR check vs. your last spellcasting check at the start of its turn to end the spell."
    };

    public static readonly Spell PlaneShift = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Plane Shift",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "You fold space and time, transporting yourself and all willing creatures within close range to a location on another plane of your choice. Unless you have been to your intended location before, you appear in a random place on the destination plane."
    };

    public static readonly Spell PowerWordKill = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Power Word Kill",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "You utter the Word of Doom. One creature you target of LV 9 or less dies if it hears you. Treat a failed spellcasting check for this spell as a critical failure, and roll the mishap with disadvantage."
    };

    public static readonly Spell PrismaticOrb = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Prismatic Orb",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "You send a strobing orb of energy streaking toward a target within range. Choose an energy type from fire, cold, or electricity. The orb deals 3d8 damage and delivers a concussive blast of the chosen energy type. If the energy type is anathema to the target's existence (for example, cold energy against a fire elemental), the orb deals double damage to it instead."
    };

    public static readonly Spell Scrying = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Scrying",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self rang
        Description = "You look into a crystal ball or reflecting pool, calling up images of a distant place. For the spell's duration, you can see and hear a creature or location you choose that is on the same plane. This spell is DC 18 to cast if you try to scry on a creature or location that is unfamiliar to you. Each round, creatures you view may make a Wisdom check vs. your last spellcasting check. On a success, they become aware of your magical observation."
    };

    public static readonly Spell Shapechange = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Shapechange",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self rang
        Description = "You transform yourself and any gear you carry into another natural creature you've seen of level 10 or less. You assume the creature's physical stats and features, but you retain your non-physical stats and features (including INT, WIS, and CHA). If you go to 0 HP while under the effects of this spell, you revert to your true form at 1 HP."
    };

    public static readonly Spell SummonExtraplanar = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Summon Extraplanar",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You reach into the outer planes, summoning forth a creature. You summon an elemental or outsider of LV 7 or less. The creature is under your control and acts on your turn. If you lose focus on this spell, you lose control of the creature and it becomes hostile toward you and your allies."
    };

    public static readonly Spell Teleport = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Teleport",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "You and any willing creatures you choose within close range teleport to a location you specify on your same plane. You can travel to a known teleportation sigil or to a location you've been before. Otherwise, you have a 50% chance of arriving off-target."
    };

    public static readonly Spell Wish = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Wish",
        Tier = SpellTier.Fifth,
        Type = SpellType.Wizard,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "Make a single wish, stating it as exactly as possible. Your wish occurs, as interpreted by the GM. Treat a failed spellcasting check for this spell as a critical failure, and roll the mishap with disadvantage."
    };
    #endregion
    #endregion

    #region Priest
    #region Tier 1
    public static readonly Spell CureWounds = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cure Wounds",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "Your touch restores ebbing life. Roll a number of d6s equal to 1 + half your level (rounded down). One target you touch regains that many hit points."
    };

    public static readonly Spell HolyWeapon = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Holy Weapon",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "One weapon you touch is imbued with a sacred blessing. The weapon becomes magical and has +1 to attack and damage rolls for the duration."
    };

    public static readonly Spell LightPriest = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Light",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "1 hour real time",
        Range = Range.CloseRange,
        Description = "One object you touch glows with bright, heatless light, illuminating out to a near distance for 1 hour of real time."
    };

    public static readonly Spell ProtectionFromEvilPriest = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Protection from Evil",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "For the spell's duration, chaotic beings have disadvantage on attack rolls and hostile spellcasting checks against the target. These beings also can't possess, compel, or beguile it. When cast on an already possessed target, the possessing entity makes a CHA check vs. the last spellcasting check. On a failure, the entity is expelled."
    };

    public static readonly Spell ShieldOfFaith = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Shield of Faith",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "5 rounds",
        Range = Range.CloseRange, //TODO: self range
        Description = "A protective force wrought of your holy conviction surrounds you. You gain a +2 bonus to your armor class for the duration."
    };

    public static readonly Spell TurnUndead = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Turn Undead",
        Tier = SpellTier.First,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "You rebuke undead creatures, forcing them to flee. You must present a holy symbol to cast this spell. Undead creatures within near of you must make a CHA check opposed by your spellcasting check. If a creature fails by 10+ points and is equal to or less than your level, it is destroyed. Otherwise, on a fail, it flees from you for 5 rounds."
    };
    #endregion

    #region Tier 2
    public static readonly Spell Augury = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Augury",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self
        Description = "You interpret the meaning of supernatural portents and omens. Ask the GM one question about a specific course of action. The GM says whether the action will lead to 'weal' or 'woe.'"
    };

    public static readonly Spell Bless = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Bless",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "One creature you touch gains a luck token."
    };

    public static readonly Spell BlindDeafen = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Blind/Deafen",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You utter a divine censure, blinding or deafening one creature you can see in range. The creature has disadvantage on tasks requiring the lost sense."
    };

    public static readonly Spell CleansingWeapon = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cleansing Weapon",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "One weapon you touch is wreathed in purifying flames. It deals an additional 1d4 damage (1d6 vs. undead) for the duration."
    };

    public static readonly Spell Smite = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Smite",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "You call down punishing flames on a creature you can see within range. It takes 1d6 damage."
    };

    public static readonly Spell ZoneOfTruth = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Zone of Truth",
        Tier = SpellTier.Second,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You compel a creature you can see to speak truth. It can't utter a deliberate lie while within range."
    };


    #endregion

    #region Tier 3
    public static readonly Spell Command = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Command",
        Tier = SpellTier.Third,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You issue a verbal command to one creature in range who can understand you. The command must be one word, such as 'kneel.' The target obeys the command for as long as you focus. If your command is ever directly harmful to the creature, it may make a Charisma check vs. your last spellcasting check. On a success, the spell ends."
    };

    public static readonly Spell LayToRest = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Lay to Rest",
        Tier = SpellTier.Third,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "An undead creature you touch, whose level is equal to or less than yours, is instantly sent to its final afterlife, reducing it to grave dust."
    };

    public static readonly Spell MassCure = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Mass Cure",
        Tier = SpellTier.Third,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "All allies within near range of you regain 2d6 hit points."
    };

    public static readonly Spell RebukeUnholy = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Rebuke Unholy",
        Tier = SpellTier.Third,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "You rebuke creatures who oppose your alignment, forcing them to flee. You must present a holy symbol to cast this spell. If you are lawful or neutral, this spell affects demons, devils, and outsiders. If you are chaotic, this spell affects angels and natural creatures of the wild. Affected creatures within near of you must make a CHA check vs. your spellcasting check. If a creature fails by 10+ points and is equal to or less than your level, it is destroyed. Otherwise, on a fail, it flees from you for 5 rounds."
    };

    public static readonly Spell Restoration = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Restoration",
        Tier = SpellTier.Third,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "With the touch of your hands, you expunge curses and illnesses. One curse, illness, or affliction of your choice affecting the target creature ends."
    };

    public static readonly Spell SpeakWithDeadPriest = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Speak with Dead",
        Tier = SpellTier.Third,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "A dead body you touch answers your questions in a distant, wheezing voice. You can ask the dead body up to three yes or no questions (one at a time). The GM truthfully answers 'yes' or 'no' to each. If you cast this spell more than once in 24 hours, treat a failed spellcasting check for it as a critical failure instead."
    };
    #endregion

    #region Tier 4
    public static readonly Spell Commune = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Commune",
        Tier = SpellTier.Fourth,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You seek your god's counsel. Ask the GM up to three yes or no questions. The GM truthfully answers 'yes' or 'no' to each. If you cast this spell more than once in 24 hours, treat a failed spellcasting check for it as a critical failure instead."
    };

    public static readonly Spell ControlWaterPriest = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Control Water",
        Tier = SpellTier.Fourth,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "You move and shape water. You can cause a section of water up to 100 feet in width and depth to change shape, defy gravity, or flow in a different direction."
    };

    public static readonly Spell FlameStrike = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Flame Strike",
        Tier = SpellTier.Fourth,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "You call down a holy pillar of fire, immolating one creature you can see within range. The target takes 2d6 damage."
    };

    public static readonly Spell PillarOfSalt = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Pillar of Salt",
        Tier = SpellTier.Fourth,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "A creature you target turns into a statue made of hardened salt. You can target a creature you can see of LV 5 or less. If you successfully focus on this spell for 3 rounds in a row, the transformation becomes permanent."
    };

    public static readonly Spell Regenerate = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Regenerate",
        Tier = SpellTier.Fourth,
        Type = SpellType.Priest,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "A creature you touch regains 1d4 hit points on your turn for the duration. This spell also regrows lost body parts."
    };

    public static readonly Spell Wrath = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Wrath",
        Tier = SpellTier.Fourth,
        Type = SpellType.Priest,
        Duration = "10 rounds",
        Range = Range.CloseRange, //TODO: self range
        Description = "Your weapons become magical +2 and deal an additional d8 damage for the spell's duration."
    };


    #endregion

    #region Tier 5
    public static readonly Spell DivineVengeance = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Divine Vengeance",
        Tier = SpellTier.Fifth,
        Type = SpellType.Priest,
        Duration = "10 rounds",
        Range = Range.CloseRange,  //TODO: self range
        Description = "You become the divine avatar of your god's wrath, wreathed in holy flames or a black aura of smoldering corruption. For the spell's duration, you can fly a near distance, your weapons are magical, and you have a +4 bonus to your weapon attacks and damage."
    };

    public static readonly Spell Dominion = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Dominion",
        Tier = SpellTier.Fifth,
        Type = SpellType.Priest,
        Duration = "10 rounds",
        Range = Range.NearRange,
        Description = "Mighty beings come to your aid. The beings must have a combined total of 16 levels or less. Chaotic PCs summon demons/devils, and lawful or neutral PCs summon angels. The beings act of free will to aid you on your turn. After 10 rounds, they return to their realms. You cannot cast this spell again until you complete penance."
    };

    public static readonly Spell Heal = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Heal",
        Tier = SpellTier.Fifth,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "One creature you touch is healed to full hit points. You cannot cast this spell again until you complete a rest."
    };

    public static readonly Spell Judgment = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Judgment",
        Tier = SpellTier.Fifth,
        Type = SpellType.Priest,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "You instantly banish a creature you touch, sending it and all possessions it carries to face the judgment of your god. You can banish an intelligent creature of LV 10 or less. When the creature returns in 5 rounds, it has been healed to full hit points if its deeds pleased your god. It has been reduced to 1 hit point if its deeds angered your god. If your god can't judge its actions, it is unchanged."
    };

    public static readonly Spell PlaneShiftPriest = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Plane Shift",
        Tier = SpellTier.Fifth,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "You fold space and time, transporting yourself and all willing creatures within close range to a location on another plane of your choice. Unless you have been to your intended location before, you appear in a random place on the destination plane."
    };

    public static readonly Spell Prophecy = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Prophecy",
        Tier = SpellTier.Fifth,
        Type = SpellType.Priest,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You commune directly with your god for guidance. Ask the GM one question. The GM answers the question truthfully using the knowledge your god possesses. Deities are mighty, but not omniscient. You cannot cast this spell again until you complete penance."
    };
    #endregion
    #endregion

    #region Witch

    #region Tier 1
    public static readonly Spell Cauldron = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cauldron",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "1 round",
        Range = Range.CloseRange,
        Description = "You conjure a bubbling cauldron next to you. It can produce one of the following effects: • Any broken mundane item placed inside the cauldron is repaired. • A fat, croaking toad leaps out and follows your instructions for the next 3 rounds. • You can place up to 3 item slots of items inside the cauldron. The cauldron expels these items the next time you cast this spell (expelling items counts as the cauldron's single effect)."
    };

    public static readonly Spell CharmPersonWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Charm Person",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "1d8 days",
        Range = Range.NearRange,
        Description = "You magically beguile one humanoid of LV 2 or less within near range, who regards you as a friend for the duration. The spell ends if you or your allies do anything harmful to the target. The target knows it was magically charmed after the spell ends."
    };

    public static readonly Spell Eyebite = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Eyebite",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "One creature you target takes 1d4 damage, and it can't see you until the end of its next turn."
    };

    public static readonly Spell Fog = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Fog",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "A thick cloud of fog blooms in a close area around you, making you hard to see. The cloud moves with you. Attacks against creatures in the cloud have disadvantage."
    };

    public static readonly Spell Hypnotize = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Hypnotize",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "One creature of LV 3 or less that can see you is rendered stupefied. Breaking the creature's line of sight to you allows it to make a DC 15 Charisma check. On a success, the spell ends."
    };

    public static readonly Spell OakAshThorn = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Oak, Ash, Thorn",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self range
        Description = "For the spell's duration, faeries, demons, and devils can't attack you. These beings also can't possess, compel, or beguile you."
    };

    public static readonly Spell Puppet = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Puppet",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "One humanoid creature of LV 2 or less you touch becomes ensnared by your movements. On your turn, the creature mimics all your movements. If mimicking you would cause the creature to directly harm itself or an ally, it can make a DC 15 Charisma check. On a success, it resists mimicking you."
    };

    public static readonly Spell Shadowdance = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Shadowdance",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "3 rounds",
        Range = Range.NearRange,
        Description = "You spin shadowstuff into a convincing visible and audible illusion at a point within near. The illusion can be as big as a person and can move within a near range of where it appeared. The illusion can't affect physical objects. Touching the illusion reveals its false nature."
    };

    public static readonly Spell Willowman = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Willowman",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "You call upon the Willowman to appear in one creature's mind, filling it with supernatural terror. Choose one creature of LV 2 or less within range. That creature must immediately make a morale check. Even creatures that are not normally subject to morale checks (such as undead) must do so."
    };

    public static readonly Spell Witchlight = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Witchlight",
        Tier = SpellTier.First,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You summon a floating marsh light that bobs in the air and casts light out to a close radius around it. The light can change colors and take on vague shapes. It can float up to a near distance on your turn."
    };
    #endregion

    #region Tier 2
    public static readonly Spell AlterSelfWith = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Alter Self",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "5 rounds",
        Range = Range.CloseRange, //TODO: self range
        Description = "You magically change your physical form, gaining one feature that modifies your existing anatomy. For example, you can grow functional gills on your neck or bear claws on your fingers. This spell can't grow wings or limbs."
    };

    public static readonly Spell AuguryWith = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Augury",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You interpret the meaning of supernatural portents and omens. Ask the GM one question about a specific course of action. The GM says whether the action will lead to 'weal' or 'woe.'"
    };

    public static readonly Spell Bogboil = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Bogboil",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "5 rounds",
        Range = Range.FarRange,
        Description = "You turn a near-sized cube of ground within range into a muddy, boiling bog of quicksand. A creature stuck in the bog can't move and must succeed on a Dexterity check vs. your spellcasting check to free itself."
    };

    public static readonly Spell Cacklerot = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cacklerot",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "One target you touch of LV 4 or less collapses helplessly with disturbing, pained laughter for the spell's duration."
    };

    public static readonly Spell CatsEye = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cat's Eye",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self range
        Description = "Your irises grow to fill your eyes and your pupils turn into black, vertical slits. You can see invisible creatures and secret doors for the spell's duration."
    };

    public static readonly Spell FrogRain = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Frog Rain",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "A rain of indignant frogs pelts a near-sized cube around a point you can see within range. All creatures within the frog rain take 1d6 damage. Any surviving frogs hop away and disappear."
    };

    public static readonly Spell InvisibilityWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Invisibility",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "10 rounds",
        Range = Range.CloseRange,
        Description = "A creature you touch becomes invisible for the spell's duration. The spell ends if the target attacks or casts a spell."
    };

    public static readonly Spell Poison = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Poison",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "5 rounds",
        Range = Range.CloseRange,
        Description = "One worn or carried object you touch becomes toxic for the spell's duration. Any creature in contact with the object at the start of its turn takes 1d6 damage."
    };

    public static readonly Spell Spidersilk = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Spidersilk",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self range
        Description = "Sticky spidersilk covers your hands and feet. For the spell's duration, you can walk on vertical surfaces as easily as if it were flat ground."
    };

    public static readonly Spell Toadstool = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Toadstool",
        Tier = SpellTier.Second,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You conjure a plump, speckled toadstool in your hand. It disappears at the end of your next turn. A creature that eats the toadstool regains 1d6 hit points."
    };
    #endregion

    #region Tier 3
    public static readonly Spell Broomstick = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Broomstick",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: Self range
        Description = "You conjure a flying broomstick in your hand. The broomstick's rider can fly a near distance each round and can hover in place."
    };

    public static readonly Spell Coven = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Coven",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: Self range
        Description = "You call upon the magic you share with your fellow witches. You regain the use of one tier 3 spell or lower that you can no longer cast for the day. After successfully casting this spell, you can't do so again until you complete a rest."
    };

    public static readonly Spell DivinationWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Divination",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: Self range
        Description = "You throw the divining bones or peer into the blackness between the stars, seeking a portent. You can ask the GM one yes or no question. The GM truthfully answers 'yes' or 'no'. If you cast this spell more than once in 24 hours, treat a failed spellcasting check for it as a critical failure instead."
    };

    public static readonly Spell Howl = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Howl",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.NearRange,
        Description = "All enemies within near range of you must immediately make a morale check. This spell does not affect creatures that are immune to morale checks."
    };

    public static readonly Spell Mistletoe = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Mistletoe",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "1d8 days",
        Range = Range.NearRange,
        Description = "Two creatures you can see within near of you become enchanted with each other for 1d8 days. Each time one of the affected creatures takes damage, it may make a DC 15 Charisma check. On a success, the spell ends."
    };

    public static readonly Spell PinDoll = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Pin Doll",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.FarRange, //TODO SamePlaneRange
        Description = "You pin a piece of hair or flesh taken from one creature to a small, burlap doll the spell conjures. On your turn while focusing on this spell, you can push a pin into the doll. Each time you do this, the creature who the hair or flesh belonged to takes 2d6 damage. After this spell ends, the piece of hair or flesh burns to ash."
    };

    public static readonly Spell SpeakWithDeadWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Speak with Dead",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "A dead body you touch answers your questions in a distant, wheezing voice. You can ask the dead body up to three yes or no questions (one at a time). The GM truthfully answers 'yes' or 'no' to each. If you cast this spell more than once in 24 hours, treat a failed spellcasting check for it as a critical failure instead."
    };

    public static readonly Spell Swarm = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Swarm",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "A dense swarm of biting bats, rats, or locusts appears in a near-sized cube around a point you can see within range. All creatures that start their turn within the swarm take 2d6 damage and are blinded."
    };

    public static readonly Spell VoidStare = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Void Stare",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.FarRange,
        Description = "Your eyes turn black as you look into the dark between the stars. One creature of LV 6 or less you can see falls under your control. You decide its actions during its turn."
    };

    public static readonly Spell Whisper = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Whisper",
        Tier = SpellTier.Third,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "You whisper into another creature's ear, planting a false memory in its mind. You describe one brief, false memory that the target believes is true going forward. If you fail this spellcasting check, the GM chooses a short, false memory to plant in your mind instead."
    };
    #endregion

    #region Tier 4
    public static readonly Spell Beguile = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Beguile",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.NearRange,
        Description = "You conjure a convincing visible and audible illusion within range. Creatures who perceive the illusion react to it as though it were real, although it can't cause actual harm. Touching the illusion instantly reveals its false nature. You may force a creature who interacts with the illusion to make a DC 15 Wisdom check. If the creature fails, it is enchanted by the illusion for the spell's duration and seeks to protect it."
    };

    public static readonly Spell CloakOfNight = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Cloak of Night",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "8 rounds",
        Range = Range.CloseRange, //TODO: self range
        Description = "You wrap yourself in a swirling cloak of shadows. For the spell's duration, your armor class becomes 17 (20 on a critical spellcasting check). You have advantage on Dexterity checks to sneak and hide for the spell's duration."
    };

    public static readonly Spell Curse = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Curse",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "Permanent",
        Range = Range.CloseRange,
        Description = "A creature you touch is afflicted by one of the following curses: • Hideous boils and warts • All food tastes of ash • Voice becomes shrill • Disturbing nightmares • Always lose at gambling • An ally turns into an enemy • Fear of something ordinary."
    };

    public static readonly Spell DimensionDoorWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Dimension Door",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self range
        Description = "You teleport yourself and up to one other willing creature to any point you can see."
    };

    public static readonly Spell Glassbones = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Glassbones",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange,
        Description = "A creature you touch becomes fragile. It takes double damage for the spell's duration."
    };

    public static readonly Spell Moonbeam = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Moonbeam",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.FarRange,
        Description = "A wavering ray of silvery moonlight strikes one creature within far range. It takes 3d6 damage."
    };

    public static readonly Spell Nightmare = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Nightmare",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.FarRange, //TODO OnSamePlane
        Description = "You visit the dreams of one sleeping creature, sending it heart-stopping nightmares. You can target a creature whose level is less than or equal to half your level rounded down (minimum 1). The target must be sleeping, and you must have seen it before in person. If you successfully focus on this spell for 3 rounds in a row, the creature dies of fright."
    };

    public static readonly Spell PolymorphWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Polymorph",
        Tier = SpellTier.Fourth,
        Type = SpellType.Witch,
        Duration = "10 rounds",
        Range = Range.CloseRange,
        Description = "You transform a creature you touch into another natural creature you choose of equal or smaller size. Any gear the target carries melds into its new form. The target gains the creature's physical stats and features, but it retains its non-physical stats and features. If the target goes to 0 hit points, it reverts to its true form at half its prior hit points."
    };
    #endregion

    #region Tier 5
    public static readonly Spell Anathema = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Anathema",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "All allies revile and abandon the creature you touch for 1 day. Each time you or your allies harm the target, its former allies may pass a DC 15 Wisdom check to end the effects of the spell."
    };

    public static readonly Spell Dreamwalk = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Dreamwalk",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "You and any willing creatures you choose within close range step into the dream of a sleeping creature you name that is on your same plane. You and anyone traveling with you can step out of the creature, appearing next to it as if having teleported there."
    };

    public static readonly Spell Enfeeble = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Enfeeble",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "A creature you touch has a random stat reduced to 3 (-4) for one week. Roll a d6 to determine which stat: 1. Strength, 2. Dexterity, 3. Constitution, 4. Intelligence, 5. Wisdom, 6. Charisma. If you fail the spellcasting check, you have a random stat reduced to 3 for a week instead."
    };

    public static readonly Spell FingerOfDeath = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Finger of Death",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange,
        Description = "One creature you touch of LV 9 or less dies. Treat a failed spellcasting check for this spell as a critical failure, and roll the mishap with disadvantage."
    };

    public static readonly Spell MotherOfNight = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Mother of Night",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Instant",
        Range = Range.CloseRange, //TODO: self
        Description = "You beseech the Mother of Night to lend you power. Make a single wish, stating it as exactly as possible. Your wish occurs, as interpreted by the GM. If you fail this spellcasting check, the Mother of Night pulls you into The Nightfall for judgment. You can't cast this spell again until you appease her demands."
    };

    public static readonly Spell ScryingWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Scrying",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self
        Description = "You look into a crystal ball or reflecting pool, calling up images of a distant place. For the spell's duration, you can see and hear a creature or location you choose that is on the same plane. This spell is DC 18 to cast if you try to scry on a creature or location that is unfamiliar to you."
    };

    public static readonly Spell ShapechangeWitch = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Shapechange",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Focus",
        Range = Range.CloseRange, //TODO: self
        Description = "You transform yourself and any gear you carry into another natural creature you've seen of level 10 or less. You assume the creature's physical stats and features, but you retain your non-physical stats and features."
    };

    public static readonly Spell SoulJar = new Spell
    {
        Id = Guid.NewGuid(),
        Name = "Soul Jar",
        Tier = SpellTier.Fifth,
        Type = SpellType.Witch,
        Duration = "Permanent",
        Range = Range.CloseRange,
        Description = "You transfer the soul of one creature you touch of LV 9 or less into a vessel, such as a jar. The creature's body becomes comatose, but it doesn't die. If the vessel opens or breaks, the creature's soul returns to its body. You can possess the empty body with your own spirit, taking control of it."
    };

    #endregion
    #endregion
}
