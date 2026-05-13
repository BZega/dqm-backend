using DQM.Api.Models;

namespace DQM.Api.Business.Repository
{
    public class DWM2DataStore
    {
        public readonly List<DWM2Monster> Monsters;
        public readonly List<DWM2Skills> Skills;

        public DWM2DataStore()
        {
            Monsters =
            [
                // SLIME
                new DWM2Monster
                {
                    Name = "Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds = [],
                    UsedIn = [],
                    Skills = ["Firebal", "MegaMagic", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "Metaly",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "MetalDrak", OffspringMonster = "Metaly" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "IceBolt", "Beat"]
                },
                new DWM2Monster
                {
                    Name = "Babble",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "ZOMBIE", OffspringMonster = "Babble" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "GiantMoth", OffspringMonster = "Babble" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Poisongon", OffspringMonster = "Babble" },
                    ],
                    UsedIn = [],
                    Skills = ["Surround", "PoisonHit", "EerieLite"]
                },
                new DWM2Monster
                {
                    Name = "Metabble",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Metaly", MateMonster = "Metaly", OffspringMonster = "Metabble" },
                        new BreedingPair { BaseMonster = "Metaly", MateMonster = "WonderEgg", OffspringMonster = "Metabble" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Bang", "Sacrifice"]
                },
                new DWM2Monster
                {
                    Name = "Healer",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Copycat", OffspringMonster = "Healer" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "MadPlant", OffspringMonster = "Healer" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "FunkyBird", OffspringMonster = "Healer" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "PillowRat", OffspringMonster = "Healer" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "HealUs", "Upper"]
                },
                new DWM2Monster
                {
                    Name = "Snaily",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "BUG", OffspringMonster = "Snaily" },
                    ],
                    UsedIn = [],
                    Skills = ["IceBolt", "NumbOff", "CallHelp"]
                },
                new DWM2Monster
                {
                    Name = "KingSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Slime", MateMonster = "Slime", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "BOSS", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "BattleRex", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "BossTroll", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "Centasaur", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "DeadNoble", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "Divinegon", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "Gigantes", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "GreatDrak", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "KingLeo", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "MadCondor", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "Unicorn", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "WhipBird", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "WhiteKing", OffspringMonster = "KingSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "ZapBird", OffspringMonster = "KingSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["MPass", "Barrier", "Vivify"]
                },
                new DWM2Monster
                {
                    Name = "MetalKing",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "MetalDrak", OffspringMonster = "MetalKing" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "MetalDrak", OffspringMonster = "MetalKing" },
                        new BreedingPair { BaseMonster = "Metabble", MateMonster = "Metabble", OffspringMonster = "MetalKing" },
                        new BreedingPair { BaseMonster = "WonderEgg", MateMonster = "Metabble", OffspringMonster = "MetalKing" },
                    ],
                    UsedIn = [],
                    Skills = ["Bolt", "Ironize", "Hellblast"]
                },
                new DWM2Monster
                {
                    Name = "SlimeNite",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "DEVIL", OffspringMonster = "SlimeNite" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "Upper", "BeastCut"]
                },
                new DWM2Monster
                {
                    Name = "SpotSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "BEAST", OffspringMonster = "SpotSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "LushLicks", "Imitate"]
                },
                new DWM2Monster
                {
                    Name = "SpotKing",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "BattleRex", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "BattleRex", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "BossTroll", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "BossTroll", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "Centasaur", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "Centasaur", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "DeadNoble", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "DeadNoble", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "Divinegon", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "Divinegon", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "Gigantes", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "Gigantes", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "GreatDrak", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "GreatDrak", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "KingLeo", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "KingLeo", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "MadCondor", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "MadCondor", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "Unicorn", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "Unicorn", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "WhipBird", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "WhipBird", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "WhiteKing", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "WhiteKing", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "ZapBird", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "ZapBird", OffspringMonster = "SpotKing" },
                        new BreedingPair { BaseMonster = "SpotSlime", MateMonster = "SpotSlime", OffspringMonster = "SpotKing" },
                    ],
                    UsedIn = [],
                    Skills = ["CleanCut", "NapAttack", "MouthShut"]
                },
                new DWM2Monster
                {
                    Name = "GoldSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "KingSlime", MateMonster = "GoldGolem", OffspringMonster = "GoldSlime" },
                        new BreedingPair { BaseMonster = "SpotKing", MateMonster = "GoldGolem", OffspringMonster = "GoldSlime" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "GoldGolem", OffspringMonster = "GoldSlime" },
                        new BreedingPair { BaseMonster = "MetalKing", MateMonster = "MetalKing", OffspringMonster = "GoldSlime" },
                        new BreedingPair { BaseMonster = "WonderEgg", MateMonster = "MetalKing", OffspringMonster = "GoldSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["Chance", "BigBang", "Surge"]
                },
                new DWM2Monster
                {
                    Name = "DrakSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "DRAGON", OffspringMonster = "DrakSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["BeDragon", "FireAir", "SuckAir"]
                },
                new DWM2Monster
                {
                    Name = "RockSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "BombCrag", OffspringMonster = "RockSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "StoneMan", OffspringMonster = "RockSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Golem", OffspringMonster = "RockSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "DeadNite", OffspringMonster = "RockSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["HighJump", "Ramming", "StrongD"]
                },
                new DWM2Monster
                {
                    Name = "Slabbit",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Skullroo", OffspringMonster = "Slabbit" },
                    ],
                    UsedIn = [],
                    Skills = ["SideStep", "LegSweep", "Whistle"]
                },
                new DWM2Monster
                {
                    Name = "TreeSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "PLANT", OffspringMonster = "TreeSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "Paralyze", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "WingSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "BIRD", OffspringMonster = "WingSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["WindBeast", "SquallHit", "TailWind"]
                },
                new DWM2Monster
                {
                    Name = "BoxSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "MATERIAL", OffspringMonster = "BoxSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "Upper", "Ramming"]
                },
                new DWM2Monster
                {
                    Name = "SlimeBorg",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Roboster1", OffspringMonster = "SlimeBorg" },
                        new BreedingPair { BaseMonster = "DrakSlime", MateMonster = "Swordgon", OffspringMonster = "SlimeBorg" },
                        new BreedingPair { BaseMonster = "Metabble", MateMonster = "BattleRex", OffspringMonster = "SlimeBorg" },
                        new BreedingPair { BaseMonster = "Metabble", MateMonster = "SkyDragon", OffspringMonster = "SlimeBorg" },
                        new BreedingPair { BaseMonster = "RockSlime", MateMonster = "GreatDrak", OffspringMonster = "SlimeBorg" },
                        new BreedingPair { BaseMonster = "SlimeNite", MateMonster = "Spikerous", OffspringMonster = "SlimeBorg" },
                    ],
                    UsedIn = [],
                    Skills = ["Lightning", "RainSlash", "BladeD"]
                },
                new DWM2Monster
                {
                    Name = "FangSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Almiraj", OffspringMonster = "FangSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "DarkHorn", OffspringMonster = "FangSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "GulpBeast", OffspringMonster = "FangSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "KingLeo", OffspringMonster = "FangSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "MadCat", OffspringMonster = "FangSlime" },
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "Trumpeter", OffspringMonster = "FangSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "ChargeUp", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "WonderEgg",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Slime", MateMonster = "BigRoost", OffspringMonster = "WonderEgg" },
                    ],
                    UsedIn = [],
                    Skills = ["Sacrifice", "Ironize", "Chance"]
                },
                new DWM2Monster
                {
                    Name = "HaloSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MimeSlime", MateMonster = "ZOMBIE", OffspringMonster = "HaloSlime" },
                        new BreedingPair { BaseMonster = "MimeSlime", MateMonster = "Pixy", OffspringMonster = "HaloSlime" },
                        new BreedingPair { BaseMonster = "MimeSlime", MateMonster = "StubBird", OffspringMonster = "HaloSlime" },
                        new BreedingPair { BaseMonster = "Slime", MateMonster = "Copycat", OffspringMonster = "HaloSlime" },
                        new BreedingPair { BaseMonster = "WonderEgg", MateMonster = "BIRD", OffspringMonster = "HaloSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "SealPray", "LifeSong"]
                },
                new DWM2Monster
                {
                    Name = "MimeSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Healer", MateMonster = "1EyeClown", OffspringMonster = "MimeSlime" },
                        new BreedingPair { BaseMonster = "Healer", MateMonster = "TreeBoy", OffspringMonster = "MimeSlime" },
                        new BreedingPair { BaseMonster = "Healer", MateMonster = "EvilWand", OffspringMonster = "MimeSlime" },
                        new BreedingPair { BaseMonster = "WonderEgg", MateMonster = "DEVIL", OffspringMonster = "MimeSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["PanicAll", "Ahhh", "LoveRain"]
                },
                new DWM2Monster
                {
                    Name = "PearlGel",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SLIME", MateMonster = "WATER", OffspringMonster = "PearlGel" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "ChargeUp", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "TropicGel",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Slime", MateMonster = "Mommonja", OffspringMonster = "TropicGel" },
                        new BreedingPair { BaseMonster = "Slime", MateMonster = "PillowRat", OffspringMonster = "TropicGel" },
                        new BreedingPair { BaseMonster = "TreeSlime", MateMonster = "BEAST", OffspringMonster = "TropicGel" },
                        new BreedingPair { BaseMonster = "WonderEgg", MateMonster = "PLANT", OffspringMonster = "TropicGel" },
                    ],
                    UsedIn = [],
                    Skills = ["MPass", "SleepAir", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "GranSlime",
                    Type = Models.Enum.MonsterType.SLIME,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "GoldSlime", MateMonster = "DarkMate", OffspringMonster = "GranSlime" },
                        new BreedingPair { BaseMonster = "GoldSlime", MateMonster = "GoldSlime", OffspringMonster = "GranSlime" },
                        new BreedingPair { BaseMonster = "GoldSlime", MateMonster = "DeathMore1", OffspringMonster = "GranSlime" },
                        new BreedingPair { BaseMonster = "WonderEgg", MateMonster = "GoldSlime", OffspringMonster = "GranSlime" },
                    ],
                    UsedIn = [],
                    Skills = ["Farewell", "Focus", "Informer"]
                },

                // DRAGON
                new DWM2Monster
                {
                    Name = "Coatol",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WingSnake", MateMonster = "WingSnake", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "Copycat", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "DarkHorn", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "MadKnight", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "Copycat", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "DarkHorn", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "MadKnight", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "Copycat", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "DarkHorn", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "MadKnight", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Pteranod", MateMonster = "StoneMan", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Pteranod", MateMonster = "WhipBird", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "StoneMan", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "WhipBird", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Vampirus", MateMonster = "StoneMan", OffspringMonster = "Coatol" },
                        new BreedingPair { BaseMonster = "Vampirus", MateMonster = "WhipBird", OffspringMonster = "Coatol" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "BoltSlash", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "Chamelgon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Voodoll", OffspringMonster = "Chamelgon" },
                    ],
                    UsedIn = [],
                    Skills = ["PanicAll", "Paralyze", "PalsyAir"]
                },
                new DWM2Monster
                {
                    Name = "Orligon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Divinegon", MateMonster = "GigaDraco", OffspringMonster = "Orligon" },
                        new BreedingPair { BaseMonster = "Divinegon", MateMonster = "GoldGolem", OffspringMonster = "Orligon" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinHits", "Berserker", "StrongD"]
                },
                new DWM2Monster
                {
                    Name = "Spikerous",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "ArmyCrab", OffspringMonster = "Spikerous" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Digster", OffspringMonster = "Spikerous" },
                    ],
                    UsedIn = [],
                    Skills = ["RockThrow", "Berserker", "Kamikaze"]
                },
                new DWM2Monster
                {
                    Name = "DragonKid",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "SLIME", OffspringMonster = "DragonKid" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "SleepAir", "Dodge"]
                },
                new DWM2Monster
                {
                    Name = "BattleRex",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "KingLeo", OffspringMonster = "BattleRex" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "MadKnight", OffspringMonster = "BattleRex" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "EvilArmor", OffspringMonster = "BattleRex" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Lionex", OffspringMonster = "BattleRex" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Ogre", OffspringMonster = "BattleRex" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "MetalCut", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "Poisongon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "ZOMBIE", OffspringMonster = "Poisongon" },
                    ],
                    UsedIn = [],
                    Skills = ["PoisonHit", "PoisonGas", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "Pteranod",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "BIRD", OffspringMonster = "Pteranod" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "WindBeast", "TailWind"]
                },
                new DWM2Monster
                {
                    Name = "Rayburn",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "MadCondor", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "FaceTree", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "GateGuard", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "Gigantes", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "GoatHorn", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "Lionex", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "MadCat", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "Trumpeter", OffspringMonster = "Rayburn" },
                        new BreedingPair { BaseMonster = "LizardMan", MateMonster = "WingSlime", OffspringMonster = "Rayburn" },
                    ],
                    UsedIn = [],
                    Skills = ["VacuSlash", "DevilCut", "PoisonHit"]
                },
                new DWM2Monster
                {
                    Name = "Drygon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "WATER", OffspringMonster = "Drygon" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "Ramming", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "LizardFly",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "GoHopper", OffspringMonster = "LizardFly" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Sap", "FireAir"]
                },
                new DWM2Monster
                {
                    Name = "GreatDrak",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "BattleRex", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Gigantes", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "MetalKing", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Unicorn", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "ZapBird", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Centasaur", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "KingSlime", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "SpotKing", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "WhipBird", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "Dragon", MateMonster = "Dragon", OffspringMonster = "GreatDrak" },
                        new BreedingPair { BaseMonster = "DragonKid", MateMonster = "DragonKid", OffspringMonster = "GreatDrak" },
                    ],
                    UsedIn = [],
                    Skills = ["FrigidAir", "IceSlash", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "SkyDragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Phoenix", OffspringMonster = "SkyDragon" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "MultiCut", "SuckAir"]
                },
                new DWM2Monster
                {
                    Name = "Gasgon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "PLANT", OffspringMonster = "Gasgon" },
                    ],
                    UsedIn = [],
                    Skills = ["Sacrifice", "Farewell", "Berserker"]
                },
                new DWM2Monster
                {
                    Name = "Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DragonKid", MateMonster = "DragonKid", OffspringMonster = "Dragon" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "FireSlash", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "Andreal",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Gulpple", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "Akubar", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "ArcDemon", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "DeadNoble", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "Akubar", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "ArcDemon", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "DeadNoble", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "MadDragon", MateMonster = "Akubar", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "MadDragon", MateMonster = "ArcDemon", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "MadDragon", MateMonster = "DeadNoble", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "FunkyBird", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "GoatHorn", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Goategon", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Golem", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Lionex", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "MadCondor", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Ogre", OffspringMonster = "Andreal" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Trumpeter", OffspringMonster = "Andreal" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "Surround", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "Crestpent",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "BigRoost", OffspringMonster = "Crestpent" },
                    ],
                    UsedIn = [],
                    Skills = ["StopSpell", "BeDragon", "PoisonHit"]
                },
                new DWM2Monster
                {
                    Name = "Serpentia",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "Lionex", OffspringMonster = "Serpentia" },
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "Skeletor", OffspringMonster = "Serpentia" },
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "Octoraid", OffspringMonster = "Serpentia" },
                    ],
                    UsedIn = [],
                    Skills = ["SlimeBlow", "DevilCut", "RainSlash"]
                },
                new DWM2Monster
                {
                    Name = "FairyDrak",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "BUG", OffspringMonster = "FairyDrak" },
                    ],
                    UsedIn = [],
                    Skills = ["Surround", "SleepAir", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "MiniDrak",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Picky", OffspringMonster = "MiniDrak" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "Ramming", "SandStorm"]
                },
                new DWM2Monster
                {
                    Name = "KingCobra",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Babble", OffspringMonster = "KingCobra" },
                    ],
                    UsedIn = [],
                    Skills = ["PoisonHit", "Curse", "K.O.Dance"]
                },
                new DWM2Monster
                {
                    Name = "WingSnake",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Crestpent", MateMonster = "Crestpent", OffspringMonster = "WingSnake" },
                    ],
                    UsedIn = [],
                    Skills = ["SquallHit", "HighJump", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "SnakeBat",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Catfly", OffspringMonster = "SnakeBat" },
                        new BreedingPair { BaseMonster = "KingCobra", MateMonster = "Dracky", OffspringMonster = "SnakeBat" },
                    ],
                    UsedIn = [],
                    Skills = ["RockThrow", "LushLicks", "Errand"]
                },
                new DWM2Monster
                {
                    Name = "Divinegon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Orochi", OffspringMonster = "Divinegon" },
                        new BreedingPair { BaseMonster = "SkyDragon", MateMonster = "Serpentia", OffspringMonster = "Divinegon" },
                    ],
                    UsedIn = [],
                    Skills = ["BigBang", "FrigidAir", "Meditate"]
                },
                new DWM2Monster
                {
                    Name = "Orochi",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "BOSS", OffspringMonster = "Orochi" },
                        new BreedingPair { BaseMonster = "Andreal", MateMonster = "MedusaEye", OffspringMonster = "Orochi" },
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "MedusaEye", OffspringMonster = "Orochi" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "FireSlash", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "LizardMan",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "DEVIL", OffspringMonster = "LizardMan" },
                    ],
                    UsedIn = [],
                    Skills = ["AquaCut", "GigaSlash", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "GigaDraco",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Andreal", MateMonster = "BossTroll", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "Andreal", MateMonster = "Gigantes", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "Andreal", MateMonster = "SkyDragon", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "BossTroll", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "Gigantes", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "BattleRex", MateMonster = "SkyDragon", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "BossTroll", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "Gigantes", OffspringMonster = "GigaDraco" },
                        new BreedingPair { BaseMonster = "GreatDrak", MateMonster = "SkyDragon", OffspringMonster = "GigaDraco" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "RockThrow", "Massacre"]
                },
                new DWM2Monster
                {
                    Name = "MadDragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "GulpBeast", OffspringMonster = "MadDragon" },
                        new BreedingPair { BaseMonster = "Gasgon", MateMonster = "BEAST", OffspringMonster = "MadDragon" },
                    ],
                    UsedIn = [],
                    Skills = ["EvilSlash", "Massacre", "LureDance"]
                },
                new DWM2Monster
                {
                    Name = "Tortragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "BEAST", OffspringMonster = "Tortragon" },
                    ],
                    UsedIn = [],
                    Skills = ["Ironize", "MagicBack", "Lightning"]
                },
                new DWM2Monster
                {
                    Name = "Vampirus",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "MadGoose", OffspringMonster = "Vampirus" },
                        new BreedingPair { BaseMonster = "Pteranod", MateMonster = "Pteranod", OffspringMonster = "Vampirus" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "CallHelp", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "Swordgon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "MATERIAL", OffspringMonster = "Swordgon" },
                    ],
                    UsedIn = [],
                    Skills = ["CleanCut", "RainSlash", "BladeD"]
                },

                // BEAST
                new DWM2Monster
                {
                    Name = "GulpBeast",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Digster", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Skullgon", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "DeadNoble", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "WhiteKing", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Skeletor", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "Digster", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "Skullgon", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "DeadNoble", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "Digster", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "Skullgon", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "DeadNoble", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Yeti", MateMonster = "Digster", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Yeti", MateMonster = "Skullgon", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Yeti", MateMonster = "DeadNoble", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Unicorn", MateMonster = "Digster", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Unicorn", MateMonster = "Skullgon", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Unicorn", MateMonster = "DeadNoble", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "WhiteKing", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "Skeletor", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "MetalDrak", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "WhiteKing", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "Skeletor", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "MetalDrak", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "Roboster1", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "LavaMan", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "IceMan", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "Golem", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "Roboster1", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "LavaMan", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "IceMan", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "Golem", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "StoneMan", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "StoneMan", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "DRAGON", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Yeti", MateMonster = "DRAGON", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "DRAGON", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "BigEye", MateMonster = "DRAGON", OffspringMonster = "GulpBeast" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "DEVIL", OffspringMonster = "GulpBeast" },
                    ],
                    UsedIn = [],
                    Skills = ["Massacre", "Ramming", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "IronTurt",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Tortragon", OffspringMonster = "IronTurt" },
                    ],
                    UsedIn = [],
                    Skills = ["MagicWall", "StrongD", "Cover"]
                },
                new DWM2Monster
                {
                    Name = "NoctoKing",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ArrowDog", MateMonster = "Dracky", OffspringMonster = "NoctoKing" },
                        new BreedingPair { BaseMonster = "ArrowDog", MateMonster = "Shadow", OffspringMonster = "NoctoKing" },
                    ],
                    UsedIn = [],
                    Skills = ["Surround", "SleepAir", "ThickFog"]
                },
                new DWM2Monster
                {
                    Name = "WildApe",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Almiraj", MateMonster = "DRAGON", OffspringMonster = "WildApe" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "MadPecker", OffspringMonster = "WildApe" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinSlash", "SideStep", "Errand"]
                },
                new DWM2Monster
                {
                    Name = "Tonguella",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "SLIME", OffspringMonster = "Tonguella" },
                    ],
                    UsedIn = [],
                    Skills = ["NapAttack", "SleepAir", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "Skullroo",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "ZOMBIE", OffspringMonster = "Skullroo" },
                    ],
                    UsedIn = [],
                    Skills = ["ChargeUp", "PaniDance", "EagleEye"]
                },
                new DWM2Monster
                {
                    Name = "Dumbira",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "NoctoKing", MateMonster = "Gigantes", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "BeastNite", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "LizardMan", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "Orc", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "WalrusMan", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "Bubblemon", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "MerTiger", OffspringMonster = "Dumbira" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "SabreMan", OffspringMonster = "Dumbira" },
                    ],
                    UsedIn = [],
                    Skills = ["MetalCut", "RainSlash", "TwinSlash"]
                },
                new DWM2Monster
                {
                    Name = "Mommonja",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "DuckKite", OffspringMonster = "Mommonja" },
                    ],
                    UsedIn = [],
                    Skills = ["LureDance", "MouthShut", "EagleEye"]
                },
                new DWM2Monster
                {
                    Name = "Catfly",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "BIRD", OffspringMonster = "Catfly" },
                    ],
                    UsedIn = [],
                    Skills = ["Slow", "StopSpell", "OddDance"]
                },
                new DWM2Monster
                {
                    Name = "BeastNite",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "EvilArmor", OffspringMonster = "BeastNite" },
                        new BreedingPair { BaseMonster = "CatMage", MateMonster = "DEVIL", OffspringMonster = "BeastNite" },
                        new BreedingPair { BaseMonster = "MadGopher", MateMonster = "Dumbira", OffspringMonster = "BeastNite" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "RainSlash", "GigaSlash"]
                },
                new DWM2Monster
                {
                    Name = "Beavern",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "WATER", OffspringMonster = "Beavern" },
                    ],
                    UsedIn = [],
                    Skills = ["IceBolt", "ChargeUp", "Geyser"]
                },
                new DWM2Monster
                {
                    Name = "Trumpeter",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "LandOwl", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "MadCondor", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "ZapBird", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "LandOwl", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "MadCondor", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "ZapBird", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "LandOwl", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "MadCondor", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "ZapBird", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "Yeti", MateMonster = "WhipBird", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "MetalDrak", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Balzak", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "LavaMan", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "IceMan", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Golem", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "StoneMan", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Roboster1", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "WildApe", OffspringMonster = "Trumpeter" },
                        new BreedingPair { BaseMonster = "SuperTen", MateMonster = "DRAGON", OffspringMonster = "Trumpeter" },
                    ],
                    UsedIn = [],
                    Skills = ["Berserker", "SandStorm", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "Grizzly",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "DEVIL", OffspringMonster = "Grizzly" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "MetalDrak", OffspringMonster = "Grizzly" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Roboster1", OffspringMonster = "Grizzly" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "LavaMan", OffspringMonster = "Grizzly" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "IceMan", OffspringMonster = "Grizzly" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Golem", OffspringMonster = "Grizzly" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "StoneMan", OffspringMonster = "Grizzly" },
                    ],
                    UsedIn = [],
                    Skills = ["SquallHit", "BiAttack", "LegSweep"]
                },
                new DWM2Monster
                {
                    Name = "CatMage",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "MimeSlime", OffspringMonster = "CatMage" },
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "CatMage", OffspringMonster = "CatMage" },
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "TreeBoy", OffspringMonster = "CatMage" },
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "Sickler", OffspringMonster = "CatMage" },
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "1EyeClown", OffspringMonster = "CatMage" },
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "Reaper", OffspringMonster = "CatMage" },
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "EvilWand", OffspringMonster = "CatMage" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "Surround", "Transform"]
                },
                new DWM2Monster
                {
                    Name = "FairyRat",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "LizardFly", OffspringMonster = "FairyRat" },
                    ],
                    UsedIn = [],
                    Skills = ["Slow", "Surround", "SlimeBlow"]
                },
                new DWM2Monster
                {
                    Name = "Almiraj",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "DRAGON", OffspringMonster = "Almiraj" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "ChargeUp", "Berserker"]
                },
                new DWM2Monster
                {
                    Name = "DarkHorn",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "BOSS", OffspringMonster = "DarkHorn" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "StopSpell", "PsycheUp"]
                },
                new DWM2Monster
                {
                    Name = "WindBeast",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Catfly", MateMonster = "BIRD", OffspringMonster = "WindBeast" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "MATERIAL", OffspringMonster = "WindBeast" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "IceBolt", "VacuSlash"]
                },
                new DWM2Monster
                {
                    Name = "PillowRat",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "PLANT", OffspringMonster = "PillowRat" },
                    ],
                    UsedIn = [],
                    Skills = ["Slow", "Ramming", "SideStep"]
                },
                new DWM2Monster
                {
                    Name = "HammerMan",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "StubSuck", OffspringMonster = "HammerMan" },
                    ],
                    UsedIn = [],
                    Skills = ["ChargeUp", "EvilSlash", "Kamikaze"]
                },
                new DWM2Monster
                {
                    Name = "Antbear",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Saccer", MateMonster = "DRAGON", OffspringMonster = "Antbear" },
                    ],
                    UsedIn = [],
                    Skills = ["MetalCut", "SquallHit", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "MadGopher",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "SabreMan", OffspringMonster = "MadGopher" },
                    ],
                    UsedIn = [],
                    Skills = ["BirdBlow", "ZombieCut", "Informer"]
                },
                new DWM2Monster
                {
                    Name = "Yeti",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "IronTurt", MateMonster = "Pteranod", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "IronTurt", MateMonster = "Gasgon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "IronTurt", MateMonster = "Swordgon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "Goategon", MateMonster = "Pteranod", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "Goategon", MateMonster = "Gasgon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "Goategon", MateMonster = "Swordgon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "Pteranod", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "Gasgon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "WildApe", MateMonster = "Swordgon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "MadCat", MateMonster = "MadDragon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "MadCat", MateMonster = "BattleRex", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "MadCat", MateMonster = "SkyDragon", OffspringMonster = "Yeti" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Orc", OffspringMonster = "Yeti" },
                    ],
                    UsedIn = [],
                    Skills = ["IceBolt", "IceSlash", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "KingLeo",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "Trumpeter", OffspringMonster = "KingLeo" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "MetalDrak", OffspringMonster = "KingLeo" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "Balzak", OffspringMonster = "KingLeo" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "GoldGolem", OffspringMonster = "KingLeo" },
                        new BreedingPair { BaseMonster = "Trumpeter", MateMonster = "BossTroll", OffspringMonster = "KingLeo" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "FrigidAir", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "Unicorn",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "SLIME", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "SLIME", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "SLIME", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Yeti", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Goategon", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "WildApe", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Trumpeter", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Yeti", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Goategon", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "WildApe", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Trumpeter", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "Yeti", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "Goategon", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "WildApe", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "Grizzly", MateMonster = "Trumpeter", OffspringMonster = "Unicorn" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "FangSlime", OffspringMonster = "Unicorn" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "Vivify", "Errand"]
                },
                new DWM2Monster
                {
                    Name = "Gorago",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DarkHorn", MateMonster = "BOSS", OffspringMonster = "Gorago" },
                        new BreedingPair { BaseMonster = "DarkHorn", MateMonster = "Orochi", OffspringMonster = "Gorago" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "Massacre", "EerieLite"]
                },
                new DWM2Monster
                {
                    Name = "MadCat",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Dragon", OffspringMonster = "MadCat" },
                        new BreedingPair { BaseMonster = "CatMage", MateMonster = "Goategon", OffspringMonster = "MadCat" },
                        new BreedingPair { BaseMonster = "CatMage", MateMonster = "Unicorn", OffspringMonster = "MadCat" },
                    ],
                    UsedIn = [],
                    Skills = ["VacuSlash", "SquallHit", "LegSweep"]
                },
                new DWM2Monster
                {
                    Name = "Saccer",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "BUG", OffspringMonster = "Saccer" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "PsycheUp", "PalsyAir"]
                },
                new DWM2Monster
                {
                    Name = "SuperTen",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "TreeSlime", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "FangSlime", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "MadDragon", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "TreeSlime", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "FangSlime", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "MadDragon", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "FunkyBird", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "MadPlant", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "FaceTree", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "FunkyBird", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "MadPlant", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "FaceTree", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Lipsy", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Demonite", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Gremlin", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Copycat", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Lipsy", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Demonite", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Gremlin", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Copycat", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "JewelBag", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "JewelBag", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Tonguella", MateMonster = "Mimic", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "GulpBeast", MateMonster = "Mimic", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Mudron", OffspringMonster = "SuperTen" },
                        new BreedingPair { BaseMonster = "Dumbira", MateMonster = "SLIME", OffspringMonster = "SuperTen" },
                    ],
                    UsedIn = [],
                    Skills = ["K.O.Dance", "Hustle", "Imitate"]
                },
                new DWM2Monster
                {
                    Name = "ArrowDog",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Putrepup", OffspringMonster = "ArrowDog" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "CallHelp", "MouthShut"]
                },
                new DWM2Monster
                {
                    Name = "Goategon",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "DrakSlime", OffspringMonster = "Goategon" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "LizardMan", OffspringMonster = "Goategon" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Slow", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "BigEye",
                    Type = Models.Enum.MonsterType.BEAST,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "EyeBall", OffspringMonster = "BigEye" },
                        new BreedingPair { BaseMonster = "BEAST", MateMonster = "Drygon", OffspringMonster = "BigEye" },
                    ],
                    UsedIn = [],
                    Skills = ["IceBolt", "FrigidAir", "LoveRain"]
                },

                // BIRD
                new DWM2Monster
                {
                    Name = "Azurile",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "RainHawk", MateMonster = "BOSS", OffspringMonster = "Azurile" },
                        new BreedingPair { BaseMonster = "RainHawk", MateMonster = "GoldGolem", OffspringMonster = "Azurile" },
                        new BreedingPair { BaseMonster = "Shantak", MateMonster = "BOSS", OffspringMonster = "Azurile" },
                        new BreedingPair { BaseMonster = "Shantak", MateMonster = "GoldGolem", OffspringMonster = "Azurile" },
                    ],
                    UsedIn = [],
                    Skills = ["Hellblast", "Meditate", "LifeSong"]
                },
                new DWM2Monster
                {
                    Name = "BullBird",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "BEAST", OffspringMonster = "BullBird" },
                    ],
                    UsedIn = [],
                    Skills = ["Shears", "ChargeUp", "Ramming"]
                },
                new DWM2Monster
                {
                    Name = "Wyvern",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "DRAGON", OffspringMonster = "Wyvern" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "Sleep", "FrigidAir"]
                },
                new DWM2Monster
                {
                    Name = "AquaHawk",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "WATER", OffspringMonster = "AquaHawk" },
                    ],
                    UsedIn = [],
                    Skills = ["CurseOff", "SquallHit", "AquaWall"]
                },
                new DWM2Monster
                {
                    Name = "MadGoose",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Wyvern", MateMonster = "DRAGON", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "Wyvern", MateMonster = "ZOMBIE", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "DRAGON", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "ZOMBIE", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "DRAGON", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "ZOMBIE", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "Wyvern", MateMonster = "Phoenix", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "Phoenix", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "Phoenix", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "CragDevil", MateMonster = "DuckKite", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "CragDevil", MateMonster = "MadRaven", OffspringMonster = "MadGoose" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Droll", OffspringMonster = "MadGoose" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "WindBeast", "LureDance"]
                },
                new DWM2Monster
                {
                    Name = "Garudian",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "Lionex", OffspringMonster = "Garudian" },
                        new BreedingPair { BaseMonster = "Phoenix", MateMonster = "Lionex", OffspringMonster = "Garudian" },
                        new BreedingPair { BaseMonster = "ZapBird", MateMonster = "Lionex", OffspringMonster = "Garudian" },
                        new BreedingPair { BaseMonster = "FunkyBird", MateMonster = "Jamirus", OffspringMonster = "Garudian" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "WindBeast", "AquaCut"]
                },
                new DWM2Monster
                {
                    Name = "CragDevil",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BigRoost", MateMonster = "BEAST", OffspringMonster = "CragDevil" },
                        new BreedingPair { BaseMonster = "Emyu", MateMonster = "BEAST", OffspringMonster = "CragDevil" },
                        new BreedingPair { BaseMonster = "MadGoose", MateMonster = "BEAST", OffspringMonster = "CragDevil" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "PanicAll", "EagleEye"]
                },
                new DWM2Monster
                {
                    Name = "FloraJay",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "PLANT", OffspringMonster = "FloraJay" },
                    ],
                    UsedIn = [],
                    Skills = ["Speed", "BeastCut", "LifeSong"]
                },
                new DWM2Monster
                {
                    Name = "Dracky",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Picky", MateMonster = "SLIME", OffspringMonster = "Dracky" },
                    ],
                    UsedIn = [],
                    Skills = ["Antidote", "Sleep", "RobMagic"]
                },
                new DWM2Monster
                {
                    Name = "MadCondor",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "DEVIL", OffspringMonster = "MadCondor" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "CoilBird", OffspringMonster = "MadCondor" },
                        new BreedingPair { BaseMonster = "KiteHawk", MateMonster = "BigRoost", OffspringMonster = "MadCondor" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "HealUs", "MultiCut"]
                },
                new DWM2Monster
                {
                    Name = "WhipBird",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "RockSlime", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "SlimeBorg", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "LandOwl", MateMonster = "Digster", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "MadGoose", MateMonster = "RockSlime", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "MadGoose", MateMonster = "SlimeBorg", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "MadGoose", MateMonster = "Digster", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "RockSlime", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "SlimeBorg", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "Digster", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "MetalDrak", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "Golem", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "StoneMan", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "Merman", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "ZapBird", MateMonster = "MetalDrak", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "ZapBird", MateMonster = "Golem", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "ZapBird", MateMonster = "StoneMan", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "ZapBird", MateMonster = "Merman", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Rayburn", OffspringMonster = "WhipBird" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "SnakeBat", OffspringMonster = "WhipBird" },
                    ],
                    UsedIn = [],
                    Skills = ["Ironize", "ThickFog", "TatsuCall"]
                },
                new DWM2Monster
                {
                    Name = "DuckKite",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "BUG", OffspringMonster = "DuckKite" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "PanicAll", "Curse"]
                },
                new DWM2Monster
                {
                    Name = "KiteHawk",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Facer", OffspringMonster = "KiteHawk" },
                        new BreedingPair { BaseMonster = "DuckKite", MateMonster = "MATERIAL", OffspringMonster = "KiteHawk" },
                    ],
                    UsedIn = [],
                    Skills = ["MagicWall", "Curse", "TailWind"]
                },
                new DWM2Monster
                {
                    Name = "Emyu",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "KiteHawk", MateMonster = "BEAST", OffspringMonster = "Emyu" },
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "MadPecker", OffspringMonster = "Emyu" },
                        new BreedingPair { BaseMonster = "MadPecker", MateMonster = "BigEye", OffspringMonster = "Emyu" },
                        new BreedingPair { BaseMonster = "MadPecker", MateMonster = "DarkEye", OffspringMonster = "Emyu" },
                    ],
                    UsedIn = [],
                    Skills = ["WindBeast", "Hustle", "Errand"]
                },
                new DWM2Monster
                {
                    Name = "FunkyBird",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "DanceVegi", OffspringMonster = "FunkyBird" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "TropicGel", OffspringMonster = "FunkyBird" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Brushead", OffspringMonster = "FunkyBird" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Pyuro", OffspringMonster = "FunkyBird" },
                        new BreedingPair { BaseMonster = "CragDevil", MateMonster = "CragDevil", OffspringMonster = "FunkyBird" },
                    ],
                    UsedIn = [],
                    Skills = ["PaniDance", "LifeDance", "Hustle"]
                },
                new DWM2Monster
                {
                    Name = "MadPecker",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "DEVIL", OffspringMonster = "MadPecker" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "Sap", "VacuSlash"]
                },
                new DWM2Monster
                {
                    Name = "BigRoost",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds = [],
                    UsedIn = [],
                    Skills = ["VacuSlash", "SandStorm", "Dodge"]
                },
                new DWM2Monster
                {
                    Name = "Blizzardy",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Metaly", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Metabble", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "SuperTen", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Yeti", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Goategon", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Trumpeter", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Skullgon", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "DeadNoble", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "WhiteKing", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Skeletor", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Servant", OffspringMonster = "Blizzardy" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "IceMan", OffspringMonster = "Blizzardy" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "FrigidAir", "IceSlash"]
                },
                new DWM2Monster
                {
                    Name = "RainHawk",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "Phoenix", OffspringMonster = "RainHawk" },
                        new BreedingPair { BaseMonster = "Blizzardy", MateMonster = "Vampirus", OffspringMonster = "RainHawk" },
                    ],
                    UsedIn = [],
                    Skills = ["MegaMagic", "Surge", "StrongD"]
                },
                new DWM2Monster
                {
                    Name = "MistyWing",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "MATERIAL", OffspringMonster = "MistyWing" },
                    ],
                    UsedIn = [],
                    Skills = ["Barrier", "EerieLite", "Informer"]
                },
                new DWM2Monster
                {
                    Name = "Picky",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "SLIME", OffspringMonster = "Picky" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "Surround", "BugBlow"]
                },
                new DWM2Monster
                {
                    Name = "LandOwl",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BullBird", MateMonster = "BEAST", OffspringMonster = "LandOwl" },
                        new BreedingPair { BaseMonster = "Garudian", MateMonster = "SLIME", OffspringMonster = "LandOwl" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "BoltSlash", "SideStep"]
                },
                new DWM2Monster
                {
                    Name = "MadRaven",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "ZOMBIE", OffspringMonster = "MadRaven" },
                    ],
                    UsedIn = [],
                    Skills = ["HighJump", "TailWind", "EagleEye"]
                },
                new DWM2Monster
                {
                    Name = "ZapBird",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MadCondor", MateMonster = "Gismo", OffspringMonster = "ZapBird" },
                        new BreedingPair { BaseMonster = "Phoenix", MateMonster = "Gismo", OffspringMonster = "ZapBird" },
                        new BreedingPair { BaseMonster = "WhipBird", MateMonster = "Gismo", OffspringMonster = "ZapBird" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "BOSS", OffspringMonster = "ZapBird" },
                    ],
                    UsedIn = [],
                    Skills = ["Hellblast", "Lightning", "BoltSlash"]
                },
                new DWM2Monster
                {
                    Name = "StubBird",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "RockSlime", OffspringMonster = "StubBird" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinHits", "BugBlow", "RainSlash"]
                },
                new DWM2Monster
                {
                    Name = "Shantak",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WhipBird", MateMonster = "GreatDrak", OffspringMonster = "Shantak" },
                        new BreedingPair { BaseMonster = "WhipBird", MateMonster = "Jamirus", OffspringMonster = "Shantak" },
                    ],
                    UsedIn = [],
                    Skills = ["HealUs", "FireAir", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "Phoenix",
                    Type = Models.Enum.MonsterType.BIRD,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "DrakSlime", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "GulpBeast", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "IronTurt", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Grizzly", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "ArcDemon", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Copycat", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "Gismo", OffspringMonster = "Phoenix" },
                        new BreedingPair { BaseMonster = "BIRD", MateMonster = "LavaMan", OffspringMonster = "Phoenix" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "SquallHit", "TailWind"]
                },

                // PLANT
                new DWM2Monster
                {
                    Name = "WingTree",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "BIRD", OffspringMonster = "WingTree" },
                    ],
                    UsedIn = [],
                    Skills = ["Farewell", "ZombieCut", "StepGuard"]
                },
                new DWM2Monster
                {
                    Name = "StubSuck",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "AmberWeed", MateMonster = "BEAST", OffspringMonster = "StubSuck" },
                        new BreedingPair { BaseMonster = "GhosTree", MateMonster = "GhosTree", OffspringMonster = "StubSuck" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "ZombieCut", "StepGuard"]
                },
                new DWM2Monster
                {
                    Name = "HerbMan",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DanceVegi", MateMonster = "DEVIL", OffspringMonster = "HerbMan" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "FunkyBird", OffspringMonster = "HerbMan" },
                    ],
                    UsedIn = [],
                    Skills = ["Curse", "Focus", "DanceShut"]
                },
                new DWM2Monster
                {
                    Name = "Rosevine",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "BOSS", OffspringMonster = "Rosevine" },
                    ],
                    UsedIn = [],
                    Skills = ["BiAttack", "UltraDown", "BladeD"]
                },
                new DWM2Monster
                {
                    Name = "DanceVegi",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MadPlant", MateMonster = "BEAST", OffspringMonster = "DanceVegi" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Facer", OffspringMonster = "DanceVegi" },
                    ],
                    UsedIn = [],
                    Skills = ["K.O.Dance", "LureDance", "SideStep"]
                },
                new DWM2Monster
                {
                    Name = "CactiBall",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "BUG", OffspringMonster = "CactiBall" },
                    ],
                    UsedIn = [],
                    Skills = ["Paralyze", "HighJump", "OddDance"]
                },
                new DWM2Monster
                {
                    Name = "EvilSeed",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "RockSlime", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "BigEye", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "DuckKite", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Butterfly", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Eyeder", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "DarkEye", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "EyeBall", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "MadMirror", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Gamanian", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "KiteHawk", OffspringMonster = "EvilSeed" },
                        new BreedingPair { BaseMonster = "Eggplaton", MateMonster = "ZOMBIE", OffspringMonster = "EvilSeed" },
                    ],
                    UsedIn = [],
                    Skills = ["CleanCut", "Paralyze", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "Oniono",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Gophecada", OffspringMonster = "Oniono" },
                    ],
                    UsedIn = [],
                    Skills = ["RobMagic", "ChargeUp", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "Warubou",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Warubou", MateMonster = "Watabou", OffspringMonster = "Warubou" },
                    ],
                    UsedIn = [],
                    Skills = ["MPass", "DeMagic", "Pheromone"]
                },
                new DWM2Monster
                {
                    Name = "BeanMan",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "PillowRat", OffspringMonster = "BeanMan" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "FishRider", OffspringMonster = "BeanMan" },
                        new BreedingPair { BaseMonster = "Eggplaton", MateMonster = "DEVIL", OffspringMonster = "BeanMan" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinHits", "RobMagic", "MapMagic"]
                },
                new DWM2Monster
                {
                    Name = "MadPlant",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "SLIME", OffspringMonster = "MadPlant" },
                    ],
                    UsedIn = [],
                    Skills = ["NumbOff", "Sap", "Slow"]
                },
                new DWM2Monster
                {
                    Name = "Egdracil",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Rosevine", MateMonster = "Gigantes", OffspringMonster = "Egdracil" },
                    ],
                    UsedIn = [],
                    Skills = ["Vivify", "SleepAir", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "Toadstool",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "ZOMBIE", OffspringMonster = "Toadstool" },
                    ],
                    UsedIn = [],
                    Skills = ["NapAttack", "SleepAir", "MouthShut"]
                },
                new DWM2Monster
                {
                    Name = "Gulpple",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "DEVIL", OffspringMonster = "Gulpple" },
                    ],
                    UsedIn = [],
                    Skills = ["NapAttack", "HighJump", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "TreeBoy",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Pixy", OffspringMonster = "TreeBoy" },
                        new BreedingPair { BaseMonster = "FooHero", MateMonster = "EvilWand", OffspringMonster = "TreeBoy" },
                    ],
                    UsedIn = [],
                    Skills = ["MPass", "CurseOff", "Hustle"]
                },
                new DWM2Monster
                {
                    Name = "ManEater",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "EvilSeed", MateMonster = "EvilSeed", OffspringMonster = "ManEater" },
                        new BreedingPair { BaseMonster = "EvilSeed", MateMonster = "Slurperon", OffspringMonster = "ManEater" },
                    ],
                    UsedIn = [],
                    Skills = ["DrakSlash", "PsycheUp", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "Watabou",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds = [],
                    UsedIn = [],
                    Skills = []
                },
                new DWM2Monster
                {
                    Name = "FireWeed",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "DRAGON", OffspringMonster = "FireWeed" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "DeChaos", "PalsyAir"]
                },
                new DWM2Monster
                {
                    Name = "AmberWeed",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "MATERIAL", OffspringMonster = "AmberWeed" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinHits", "Barrier", "MagicWall"]
                },
                new DWM2Monster
                {
                    Name = "Devipine",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Gulpple", OffspringMonster = "Devipine" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "SleepAir", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "Snapper",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ManEater", MateMonster = "ManEater", OffspringMonster = "Snapper" },
                    ],
                    UsedIn = [],
                    Skills = ["StopSpell", "CallHelp", "RainSlash"]
                },
                new DWM2Monster
                {
                    Name = "Eggplaton",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Aquarella", OffspringMonster = "Eggplaton" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Lipsy", OffspringMonster = "Eggplaton" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "Droll", OffspringMonster = "Eggplaton" },
                    ],
                    UsedIn = [],
                    Skills = ["MPass", "OddDance", "LureDance"]
                },
                new DWM2Monster
                {
                    Name = "FloraMan",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "BEAST", OffspringMonster = "FloraMan" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Antidote", "CurseOff"]
                },
                new DWM2Monster
                {
                    Name = "Slurperon",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "WATER", OffspringMonster = "Slurperon" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "OddDance", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "FaceTree",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "HerbMan", MateMonster = "DRAGON", OffspringMonster = "FaceTree" },
                        new BreedingPair { BaseMonster = "PLANT", MateMonster = "NiteWhip", OffspringMonster = "FaceTree" },
                        new BreedingPair { BaseMonster = "GhosTree", MateMonster = "Snapper", OffspringMonster = "FaceTree" },
                    ],
                    UsedIn = [],
                    Skills = ["StopSpell", "Curse", "OddDance"]
                },
                new DWM2Monster
                {
                    Name = "GhosTree",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "StubSuck", MateMonster = "Puppetor", OffspringMonster = "GhosTree" },
                        new BreedingPair { BaseMonster = "StubSuck", MateMonster = "ZOMBIE", OffspringMonster = "GhosTree" },
                    ],
                    UsedIn = [],
                    Skills = ["RobMagic", "LureDance", "EerieLite"]
                },
                new DWM2Monster
                {
                    Name = "FooHero",
                    Type = Models.Enum.MonsterType.PLANT,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "TreeBoy", MateMonster = "BeastNite", OffspringMonster = "FooHero" },
                        new BreedingPair { BaseMonster = "TreeBoy", MateMonster = "SlimeNite", OffspringMonster = "FooHero" },
                        new BreedingPair { BaseMonster = "TreeBoy", MateMonster = "HammerMan", OffspringMonster = "FooHero" },
                    ],
                    UsedIn = [],
                    Skills = ["Bolt", "Heal", "GigaSlash"]
                },

                // BUG
                new DWM2Monster
                {
                    Name = "Catapila",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "DRAGON", OffspringMonster = "Catapila" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "PoisonHit", "ThickFog"]
                },
                new DWM2Monster
                {
                    Name = "StagBug",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "MATERIAL", OffspringMonster = "StagBug" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "FireAir", "LegSweep"]
                },
                new DWM2Monster
                {
                    Name = "Eyeder",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Catapila", MateMonster = "BEAST", OffspringMonster = "Eyeder" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "AmberWeed", OffspringMonster = "Eyeder" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Heal", "MapMagic"]
                },
                new DWM2Monster
                {
                    Name = "WarMantis",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Sickler", MateMonster = "DEVIL", OffspringMonster = "WarMantis" },
                    ],
                    UsedIn = [],
                    Skills = ["VacuSlash", "Shears", "GigaSlash"]
                },
                new DWM2Monster
                {
                    Name = "MultiEyes",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Catapila", MateMonster = "Catapila", OffspringMonster = "MultiEyes" },
                        new BreedingPair { BaseMonster = "TailEater", MateMonster = "DEVIL", OffspringMonster = "MultiEyes" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "TwinHits", "PalsyAir"]
                },
                new DWM2Monster
                {
                    Name = "Gophecada",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "BEAST", OffspringMonster = "Gophecada" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "MagicBack", "CallHelp"]
                },
                new DWM2Monster
                {
                    Name = "Pyuro",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "WATER", OffspringMonster = "Pyuro" },
                    ],
                    UsedIn = [],
                    Skills = ["Speed", "WindBeast", "MouthShut"]
                },
                new DWM2Monster
                {
                    Name = "GiantMoth",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Butterfly", MateMonster = "DEVIL", OffspringMonster = "GiantMoth" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "Saccer", OffspringMonster = "GiantMoth" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "RayGigas", OffspringMonster = "GiantMoth" },
                    ],
                    UsedIn = [],
                    Skills = ["WindBeast", "Paralyze", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "HornBeet",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "StagBug", MateMonster = "StagBug", OffspringMonster = "HornBeet" },
                        new BreedingPair { BaseMonster = "ArmorPede", MateMonster = "WarMantis", OffspringMonster = "HornBeet" },
                        new BreedingPair { BaseMonster = "ArmorPede", MateMonster = "DEVIL", OffspringMonster = "HornBeet" },
                        new BreedingPair { BaseMonster = "WarMantis", MateMonster = "DEVIL", OffspringMonster = "HornBeet" },
                    ],
                    UsedIn = [],
                    Skills = ["RockThrow", "BoltSlash", "DevilCut"]
                },
                new DWM2Monster
                {
                    Name = "Butterfly",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "BIRD", OffspringMonster = "Butterfly" },
                    ],
                    UsedIn = [],
                    Skills = ["Surround", "CallHelp", "Curse"]
                },
                new DWM2Monster
                {
                    Name = "ArmyAnt",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "GiantSlug", MateMonster = "SLIME", OffspringMonster = "ArmyAnt" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "NapAttack", "Kamikaze"]
                },
                new DWM2Monster
                {
                    Name = "ArmyCrab",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "DarkCrab", OffspringMonster = "ArmyCrab" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "CancerMan", OffspringMonster = "ArmyCrab" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "CallHelp", "MetalCut"]
                },
                new DWM2Monster
                {
                    Name = "Droll",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Eyeder", MateMonster = "Eyeder", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "TailEater", MateMonster = "TailEater", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "Butterfly", MateMonster = "Butterfly", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "Lipsy", MateMonster = "SLIME", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "Lipsy", MateMonster = "Aquarella", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "Lipsy", MateMonster = "Octokid", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "Lipsy", MateMonster = "Angleron", OffspringMonster = "Droll" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "Spooky", OffspringMonster = "Droll" },
                    ],
                    UsedIn = [],
                    Skills = ["Slow", "Shears", "StepGuard"]
                },
                new DWM2Monster
                {
                    Name = "Armorpion",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "HornBeet", MateMonster = "HornBeet", OffspringMonster = "Armorpion" },
                        new BreedingPair { BaseMonster = "WarMantis", MateMonster = "CancerMan", OffspringMonster = "Armorpion" },
                        new BreedingPair { BaseMonster = "WarMantis", MateMonster = "RogueNite", OffspringMonster = "Armorpion" },
                        new BreedingPair { BaseMonster = "WarMantis", MateMonster = "Octoraid", OffspringMonster = "Armorpion" },
                    ],
                    UsedIn = [],
                    Skills = ["ZombieCut", "RainSlash", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "Sickler",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "1EyeClown", OffspringMonster = "Sickler" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "Reaper", OffspringMonster = "Sickler" },
                        new BreedingPair { BaseMonster = "WarMantis", MateMonster = "SLIME", OffspringMonster = "Sickler" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "DevilCut", "SquallHit"]
                },
                new DWM2Monster
                {
                    Name = "GiantWorm",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "DEVIL", OffspringMonster = "GiantWorm" },
                    ],
                    UsedIn = [],
                    Skills = ["BeastCut", "OddDance", "StepGuard"]
                },
                new DWM2Monster
                {
                    Name = "WeedBug",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "PLANT", OffspringMonster = "WeedBug" },
                    ],
                    UsedIn = [],
                    Skills = ["RobMagic", "Barrier", "MagicWall"]
                },
                new DWM2Monster
                {
                    Name = "TailEater",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WeedBug", MateMonster = "PLANT", OffspringMonster = "TailEater" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "FloraMan", OffspringMonster = "TailEater" },
                    ],
                    UsedIn = [],
                    Skills = ["IceSlash", "PoisonGas", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "GoHopper",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds = [],
                    UsedIn = [],
                    Skills = ["RobMagic", "CallHelp", "ChargeUp"]
                },
                new DWM2Monster
                {
                    Name = "MadHornet",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Eyeder", MateMonster = "ZOMBIE", OffspringMonster = "MadHornet" },
                        new BreedingPair { BaseMonster = "Droll", MateMonster = "ZOMBIE", OffspringMonster = "MadHornet" },
                        new BreedingPair { BaseMonster = "Pyuro", MateMonster = "ZOMBIE", OffspringMonster = "MadHornet" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "FairyRat", OffspringMonster = "MadHornet" },
                        new BreedingPair { BaseMonster = "Butterfly", MateMonster = "Pyuro", OffspringMonster = "MadHornet" },
                    ],
                    UsedIn = [],
                    Skills = ["PoisonHit", "Paralyze", "TailWind"]
                },
                new DWM2Monster
                {
                    Name = "Digster",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "BOSS", OffspringMonster = "Digster" },
                        new BreedingPair { BaseMonster = "ArmyCrab", MateMonster = "Clawster", OffspringMonster = "Digster" },
                    ],
                    UsedIn = [],
                    Skills = ["Farewell", "StrongD", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "GiantSlug",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "SLIME", OffspringMonster = "GiantSlug" },
                    ],
                    UsedIn = [],
                    Skills = ["LushLicks", "Dodge", "Whistle"]
                },
                new DWM2Monster
                {
                    Name = "Lipsy",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "ZOMBIE", OffspringMonster = "Lipsy" },
                    ],
                    UsedIn = [],
                    Skills = ["LushLicks", "Ahhh", "Pheromone"]
                },
                new DWM2Monster
                {
                    Name = "ArmorPede",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "GiantWorm", MateMonster = "MATERIAL", OffspringMonster = "ArmorPede" },
                        new BreedingPair { BaseMonster = "Droll", MateMonster = "DRAGON", OffspringMonster = "ArmorPede" },
                        new BreedingPair { BaseMonster = "BUG", MateMonster = "IronTurt", OffspringMonster = "ArmorPede" },
                        new BreedingPair { BaseMonster = "MultiEyes", MateMonster = "RockSlime", OffspringMonster = "ArmorPede" },
                        new BreedingPair { BaseMonster = "MultiEyes", MateMonster = "Tortragon", OffspringMonster = "ArmorPede" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "TwinHits", "TwinSlash"]
                },
                new DWM2Monster
                {
                    Name = "Belzebub",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MadHornet", MateMonster = "GoHopper", OffspringMonster = "Belzebub" },
                        new BreedingPair { BaseMonster = "MultiEyes", MateMonster = "Butterfly", OffspringMonster = "Belzebub" },
                        new BreedingPair { BaseMonster = "MultiEyes", MateMonster = "Pyuro", OffspringMonster = "Belzebub" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Farewell", "Ramming"]
                },
                new DWM2Monster
                {
                    Name = "Skularach",
                    Type = Models.Enum.MonsterType.BUG,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Armorpion", MateMonster = "WhiteKing", OffspringMonster = "Skularach" },
                    ],
                    UsedIn = [],
                    Skills = ["Lightning", "BiAttack", "PoisonGas"]
                },

                // DEVIL
                new DWM2Monster
                {
                    Name = "EvilBeast",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "MATERIAL", OffspringMonster = "EvilBeast" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Ironize", "FrigidAir"]
                },
                new DWM2Monster
                {
                    Name = "Demonite",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BIRD", OffspringMonster = "Demonite" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "FireAir", "FrigidAir"]
                },
                new DWM2Monster
                {
                    Name = "GoatHorn",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ArcDemon", MateMonster = "BEAST", OffspringMonster = "GoatHorn" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "DarkHorn", OffspringMonster = "GoatHorn" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "Infernos", "IceBolt"]
                },
                new DWM2Monster
                {
                    Name = "1EyeClown",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Pixy", MateMonster = "SLIME", OffspringMonster = "1EyeClown" },
                        new BreedingPair { BaseMonster = "Demonite", MateMonster = "SLIME", OffspringMonster = "1EyeClown" },
                        new BreedingPair { BaseMonster = "EyeBall", MateMonster = "SLIME", OffspringMonster = "1EyeClown" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "Firebal", "IceBolt"]
                },
                new DWM2Monster
                {
                    Name = "Grendal",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SkulRider", MateMonster = "BEAST", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "EvilBeast", MateMonster = "BEAST", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "Gremlin", MateMonster = "BEAST", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "SkulRider", MateMonster = "MedusaEye", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "EvilBeast", MateMonster = "MedusaEye", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "Gremlin", MateMonster = "MedusaEye", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "MadDragon", OffspringMonster = "Grendal" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BeastNite", OffspringMonster = "Grendal" },
                    ],
                    UsedIn = [],
                    Skills = ["FireSlash", "DrakSlash", "Cover"]
                },
                new DWM2Monster
                {
                    Name = "Ogre",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "GulpBeast", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Unicorn", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Digster", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "GulpBeast", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Unicorn", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Digster", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "GulpBeast", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Unicorn", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Digster", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Roboster1", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "WalrusMan", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "MerTiger", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Roboster1", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "WalrusMan", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "MerTiger", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Roboster1", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "WalrusMan", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "MerTiger", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "GateGuard", MateMonster = "DRAGON", OffspringMonster = "Ogre" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "HammerMan", OffspringMonster = "Ogre" },
                    ],
                    UsedIn = [],
                    Skills = ["MetalCut", "PsycheUp", "Massacre"]
                },
                new DWM2Monster
                {
                    Name = "MadKnight",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "RogueNite", OffspringMonster = "MadKnight" },
                    ],
                    UsedIn = [],
                    Skills = ["BeastCut", "GigaSlash", "Massacre"]
                },
                new DWM2Monster
                {
                    Name = "Durran",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Centasaur", MateMonster = "GoldGolem", OffspringMonster = "Durran" },
                        new BreedingPair { BaseMonster = "GoldGolem", MateMonster = "Centasaur", OffspringMonster = "Durran" },
                        new BreedingPair { BaseMonster = "Jamirus", MateMonster = "Serpentia", OffspringMonster = "Durran" },
                    ],
                    UsedIn = [],
                    Skills = ["WindBeast", "DrakSlash", "BirdBlow"]
                },
                new DWM2Monster
                {
                    Name = "DarkEye",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "PLANT", OffspringMonster = "DarkEye" },
                    ],
                    UsedIn = [],
                    Skills = ["CleanCut", "PalsyAir", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "Gremlin",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BEAST", OffspringMonster = "Gremlin" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Heal", "StopSpell"]
                },
                new DWM2Monster
                {
                    Name = "GateGuard",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "AxeShark", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Coatol", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "DeadNoble", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "AxeShark", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Coatol", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "DeadNoble", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "AxeShark", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Coatol", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "DeadNoble", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "GiantMoth", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "MadCondor", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "MistyWing", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "GiantMoth", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "MadCondor", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "MistyWing", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "GiantMoth", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "MadCondor", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "MistyWing", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Rosevine", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Skullgon", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "SlimeBorg", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Rosevine", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Skullgon", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "SlimeBorg", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Rosevine", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Skullgon", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "SlimeBorg", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Swordgon", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Swordgon", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Swordgon", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "WhiteKing", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "WhiteKing", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "WhiteKing", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Demonite", MateMonster = "Demonite", OffspringMonster = "GateGuard" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "ZOMBIE", OffspringMonster = "GateGuard" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "CleanCut", "ThickFog"]
                },
                new DWM2Monster
                {
                    Name = "EvilWell",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BossTroll", MateMonster = "IceMan", OffspringMonster = "EvilWell" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "LavaMan", OffspringMonster = "EvilWell" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "ChargeUp", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "Titanis",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Durran", MateMonster = "DarkHorn", OffspringMonster = "Titanis" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "Berserker", "UltraDown"]
                },
                new DWM2Monster
                {
                    Name = "EyeBall",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BUG", OffspringMonster = "EyeBall" },
                    ],
                    UsedIn = [],
                    Skills = ["MagicBack", "WarCry", "Outside"]
                },
                new DWM2Monster
                {
                    Name = "ArcDemon",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Andreal", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Garudian", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "GreatDrak", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Andreal", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Garudian", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "GreatDrak", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Andreal", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Garudian", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "GreatDrak", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "KingLeo", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "KingSlime", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "MetalDrak", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "KingLeo", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "KingSlime", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "MetalDrak", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "KingLeo", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "KingSlime", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "MetalDrak", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "MetalKing", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Orochi", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "SpotKing", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "MetalKing", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Orochi", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "SpotKing", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "MetalKing", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Orochi", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "SpotKing", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "Trumpeter", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "WhipBird", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Trumpeter", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "WhipBird", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "Trumpeter", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "WhipBird", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "AgDevil", MateMonster = "ZapBird", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "ZapBird", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Gigantes", MateMonster = "ZapBird", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "GateGuard", MateMonster = "ZOMBIE", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "DRAGON", OffspringMonster = "ArcDemon" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BOSS", OffspringMonster = "ArcDemon" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "VacuSlash", "BoltSlash"]
                },
                new DWM2Monster
                {
                    Name = "ChopClown",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "1EyeClown", MateMonster = "1EyeClown", OffspringMonster = "ChopClown" },
                        new BreedingPair { BaseMonster = "Lionex", MateMonster = "MimeSlime", OffspringMonster = "ChopClown" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinHits", "VacuSlash", "SquallHit"]
                },
                new DWM2Monster
                {
                    Name = "Gigantes",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SkulRider", MateMonster = "ZOMBIE", OffspringMonster = "Gigantes" },
                        new BreedingPair { BaseMonster = "EvilBeast", MateMonster = "ZOMBIE", OffspringMonster = "Gigantes" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BigEye", OffspringMonster = "Gigantes" },
                    ],
                    UsedIn = [],
                    Skills = ["SlimeBlow", "ChargeUp", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "LampGenie",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Centasaur", MateMonster = "BOSS", OffspringMonster = "LampGenie" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "Sleep", "TailWind"]
                },
                new DWM2Monster
                {
                    Name = "Pixy",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "SLIME", OffspringMonster = "Pixy" },
                    ],
                    UsedIn = [],
                    Skills = ["Antidote", "TwinHits", "SealPray"]
                },
                new DWM2Monster
                {
                    Name = "EvilArmor",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ArcDemon", MateMonster = "MATERIAL", OffspringMonster = "EvilArmor" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "MATERIAL", OffspringMonster = "EvilArmor" },
                        new BreedingPair { BaseMonster = "GateGuard", MateMonster = "MATERIAL", OffspringMonster = "EvilArmor" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "ArmorPede", OffspringMonster = "EvilArmor" },
                    ],
                    UsedIn = [],
                    Skills = ["FireSlash", "BoltSlash", "AquaCut"]
                },
                new DWM2Monster
                {
                    Name = "SkulRider",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "ZOMBIE", OffspringMonster = "SkulRider" },
                    ],
                    UsedIn = [],
                    Skills = ["FireSlash", "RainSlash", "LegSweep"]
                },
                new DWM2Monster
                {
                    Name = "AgDevil",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SkulRider", MateMonster = "DRAGON", OffspringMonster = "AgDevil" },
                        new BreedingPair { BaseMonster = "EvilBeast", MateMonster = "DRAGON", OffspringMonster = "AgDevil" },
                        new BreedingPair { BaseMonster = "Gremlin", MateMonster = "DRAGON", OffspringMonster = "AgDevil" },
                        new BreedingPair { BaseMonster = "SkulRider", MateMonster = "MedusaEye", OffspringMonster = "AgDevil" },
                        new BreedingPair { BaseMonster = "EvilBeast", MateMonster = "MedusaEye", OffspringMonster = "AgDevil" },
                        new BreedingPair { BaseMonster = "Gremlin", MateMonster = "MedusaEye", OffspringMonster = "AgDevil" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Sacrifice", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "Lionex",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ArcDemon", MateMonster = "ZOMBIE", OffspringMonster = "Lionex" },
                        new BreedingPair { BaseMonster = "ArcDemon", MateMonster = "Garudian", OffspringMonster = "Lionex" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "LizardMan", OffspringMonster = "Lionex" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "HealUs", "VacuSlash"]
                },
                new DWM2Monster
                {
                    Name = "Bubblemon",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "WATER", OffspringMonster = "Bubblemon" },
                    ],
                    UsedIn = [],
                    Skills = ["Watershot", "IceSlash", "BladeD"]
                },
                new DWM2Monster
                {
                    Name = "BossTroll",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "GreatDrak", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "Balzak", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "StoneMan", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Centasaur", MateMonster = "GreatDrak", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Centasaur", MateMonster = "Balzak", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Centasaur", MateMonster = "StoneMan", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "WalrusMan", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "Centasaur", MateMonster = "WalrusMan", OffspringMonster = "BossTroll" },
                        new BreedingPair { BaseMonster = "GoatHorn", MateMonster = "BEAST", OffspringMonster = "BossTroll" },
                    ],
                    UsedIn = [],
                    Skills = ["Massacre", "Ramming", "Cover"]
                },
                new DWM2Monster
                {
                    Name = "Orc",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "BeanMan", OffspringMonster = "Orc" },
                    ],
                    UsedIn = [],
                    Skills = ["Vivify", "Sap", "BirdBlow"]
                },
                new DWM2Monster
                {
                    Name = "Centasaur",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ArcDemon", MateMonster = "DRAGON", OffspringMonster = "Centasaur" },
                        new BreedingPair { BaseMonster = "Ogre", MateMonster = "BEAST", OffspringMonster = "Centasaur" },
                        new BreedingPair { BaseMonster = "GateGuard", MateMonster = "BEAST", OffspringMonster = "Centasaur" },
                        new BreedingPair { BaseMonster = "BossTroll", MateMonster = "BEAST", OffspringMonster = "Centasaur" },
                    ],
                    UsedIn = [],
                    Skills = ["StopSpell", "FireSlash", "RainSlash"]
                },
                new DWM2Monster
                {
                    Name = "Akubar",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ArcDemon", MateMonster = "GateGuard", OffspringMonster = "Akubar" },
                        new BreedingPair { BaseMonster = "Grendal", MateMonster = "Grendal", OffspringMonster = "Akubar" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "FrigidAir", "Focus"]
                },
                new DWM2Monster
                {
                    Name = "MedusaEye",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MedusaEye", MateMonster = "ZOMBIE", OffspringMonster = "MedusaEye" },
                        new BreedingPair { BaseMonster = "1EyeClown", MateMonster = "ZOMBIE", OffspringMonster = "MedusaEye" },
                        new BreedingPair { BaseMonster = "Gremlin", MateMonster = "ZOMBIE", OffspringMonster = "MedusaEye" },
                        new BreedingPair { BaseMonster = "DEVIL", MateMonster = "DRAGON", OffspringMonster = "MedusaEye" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "Surround", "Shears"]
                },
                new DWM2Monster
                {
                    Name = "Jamirus",
                    Type = Models.Enum.MonsterType.DEVIL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Akubar", MateMonster = "RainHawk", OffspringMonster = "Jamirus" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "BiAttack", "TailWind"]
                },

                // ZOMBIE
                new DWM2Monster
                {
                    Name = "Copycat",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds = [],
                    UsedIn = [],
                    Skills = ["Transform", "OddDance", "Imitate"]
                },
                new DWM2Monster
                {
                    Name = "Spooky",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "SLIME", OffspringMonster = "Spooky" },
                    ],
                    UsedIn = [],
                    Skills = ["Radiant", "MouthShut", "Outside"]
                },
                new DWM2Monster
                {
                    Name = "DeadNite",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "DEVIL", OffspringMonster = "DeadNite" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "DeChaos", "CurseOff"]
                },
                new DWM2Monster
                {
                    Name = "WindMerge",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "RotRaven", MateMonster = "BIRD", OffspringMonster = "WindMerge" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "WindBeast", OffspringMonster = "WindMerge" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "CurseOff", "BirdBlow"]
                },
                new DWM2Monster
                {
                    Name = "WhiteKing",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Andreal", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "GreatDrak", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "KingLeo", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "Andreal", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "GreatDrak", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "KingLeo", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Blizzardy", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "ZapBird", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "WhipBird", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "Blizzardy", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "ZapBird", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "WhipBird", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "GoldGolem", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "WhaleMage", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "GoldGolem", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "WhaleMage", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Grakos", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Niterich", MateMonster = "Grakos", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "KingSlime", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "BoneSlave", MateMonster = "MetalKing", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "SpotKing", OffspringMonster = "WhiteKing" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "BOSS", OffspringMonster = "WhiteKing" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "Bolt", "Chance"]
                },
                new DWM2Monster
                {
                    Name = "PomPomBom",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Copycat", MateMonster = "Droll", OffspringMonster = "PomPomBom" },
                        new BreedingPair { BaseMonster = "Copycat", MateMonster = "Gasgon", OffspringMonster = "PomPomBom" },
                        new BreedingPair { BaseMonster = "FoxFire", MateMonster = "BEAST", OffspringMonster = "PomPomBom" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "ThickFog", "LifeDance"]
                },
                new DWM2Monster
                {
                    Name = "MadSpirit",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "BIRD", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "BIRD", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "BIRD", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "DeadNoble", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "BoneSlave", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "Skeletor", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "DeadNoble", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "BoneSlave", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "Skeletor", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "DeadNoble", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "BoneSlave", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "Skeletor", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "PomPomBom", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "PomPomBom", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "PomPomBom", OffspringMonster = "MadSpirit" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "DRAGON", OffspringMonster = "MadSpirit" },
                    ],
                    UsedIn = [],
                    Skills = ["SleepAir", "Radiant", "ThickFog"]
                },
                new DWM2Monster
                {
                    Name = "Putrepup",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "BEAST", OffspringMonster = "Putrepup" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "Slow", "MagicBack"]
                },
                new DWM2Monster
                {
                    Name = "Skullgon",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "DRAGON", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "DRAGON", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "DRAGON", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "BoneSlave", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "Skeletor", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "Skullgon", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "BoneSlave", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "Skeletor", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "Skullgon", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "BoneSlave", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "Skeletor", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "Skullgon", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Swordgon", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Rayburn", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Andreal", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "GreatDrak", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Orochi", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "BattleRex", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Divinegon", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Skullgon", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "DeadNoble", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "WhiteKing", OffspringMonster = "Skullgon" },
                        new BreedingPair { BaseMonster = "DRAGON", MateMonster = "Servant", OffspringMonster = "Skullgon" },
                    ],
                    UsedIn = [],
                    Skills = ["FrigidAir", "IceSlash", "TwinSlash"]
                },
                new DWM2Monster
                {
                    Name = "Skulpent",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "WATER", OffspringMonster = "Skulpent" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "PoisonHit", "Dodge"]
                },
                new DWM2Monster
                {
                    Name = "Shadow",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "MATERIAL", OffspringMonster = "Shadow" },
                    ],
                    UsedIn = [],
                    Skills = ["FrigidAir", "K.O.Dance", "ThickFog"]
                },
                new DWM2Monster
                {
                    Name = "Inverzon",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Hork", MateMonster = "Hork", OffspringMonster = "Inverzon" },
                    ],
                    UsedIn = [],
                    Skills = ["Surround", "PoisonGas", "SideStep"]
                },
                new DWM2Monster
                {
                    Name = "Reaper",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Spooky", MateMonster = "DEVIL", OffspringMonster = "Reaper" },
                        new BreedingPair { BaseMonster = "Hork", MateMonster = "DEVIL", OffspringMonster = "Reaper" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "WeedBug", OffspringMonster = "Reaper" },
                    ],
                    UsedIn = [],
                    Skills = ["DevilCut", "Curse", "EerieLite"]
                },
                new DWM2Monster
                {
                    Name = "Skeletor",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "GulpBeast", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "Grizzly", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "MadCat", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "GulpBeast", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "Grizzly", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "MadCat", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Hork", MateMonster = "GulpBeast", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Hork", MateMonster = "Grizzly", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Hork", MateMonster = "MadCat", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "GulpBeast", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "Grizzly", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "MadCat", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "MadRaven", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "MadCondor", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "EvilBeast", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "Ogre", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "Golem", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "StoneMan", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "BoneSlave", MateMonster = "BoneSlave", OffspringMonster = "Skeletor" },
                        new BreedingPair { BaseMonster = "MadSpirit", MateMonster = "DRAGON", OffspringMonster = "Skeletor" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "BirdBlow", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "BoneSlave",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "RockSlime", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "SlimeBorg", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "LandOwl", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "RockSlime", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "SlimeBorg", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "LandOwl", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "MadGoose", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "FloraMan", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "HornBeet", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "MadGoose", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "FloraMan", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "HornBeet", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "Mummy", MateMonster = "Gremlin", OffspringMonster = "BoneSlave" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "Gremlin", OffspringMonster = "BoneSlave" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "BoltSlash", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "Niterich",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "Octoraid", OffspringMonster = "Niterich" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "Roboster2", OffspringMonster = "Niterich" },
                        new BreedingPair { BaseMonster = "DeadNoble", MateMonster = "Serpentia", OffspringMonster = "Niterich" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Octoraid", OffspringMonster = "Niterich" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Roboster2", OffspringMonster = "Niterich" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Serpentia", OffspringMonster = "Niterich" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "ThickFog", "BladeD"]
                },
                new DWM2Monster
                {
                    Name = "RotRaven",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "BIRD", OffspringMonster = "RotRaven" },
                    ],
                    UsedIn = [],
                    Skills = ["Lightning", "BoltSlash", "Kamikaze"]
                },
                new DWM2Monster
                {
                    Name = "Hork",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Spooky", MateMonster = "BEAST", OffspringMonster = "Hork" },
                    ],
                    UsedIn = [],
                    Skills = ["PoisonGas", "EerieLite", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "FoxFire",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "NiteWhip", MateMonster = "BEAST", OffspringMonster = "FoxFire" },
                        new BreedingPair { BaseMonster = "Putrepup", MateMonster = "MistyWing", OffspringMonster = "FoxFire" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "Firebal", "Outside"]
                },
                new DWM2Monster
                {
                    Name = "Servant",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Skeletor", OffspringMonster = "Servant" },
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "DEVIL", OffspringMonster = "Servant" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "IceBolt", "Focus"]
                },
                new DWM2Monster
                {
                    Name = "Mummy",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "PLANT", OffspringMonster = "Mummy" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "Paralyze", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "Mudron",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "BoxSlime", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "DanceVegi", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Droll", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "FangSlime", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "FunkyBird", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "GiantSlug", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Lipsy", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "MadPlant", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Tonguella", OffspringMonster = "Mudron" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Yeti", OffspringMonster = "Mudron" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "MPass", "Vivify"]
                },
                new DWM2Monster
                {
                    Name = "CaptDead",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "BoneSlave", MateMonster = "WATER", OffspringMonster = "CaptDead" },
                        new BreedingPair { BaseMonster = "NiteWhip", MateMonster = "Moray", OffspringMonster = "CaptDead" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "AquaCut", "SquallHit"]
                },
                new DWM2Monster
                {
                    Name = "Lazamanus",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "DracoLord1", OffspringMonster = "Lazamanus" },
                    ],
                    UsedIn = [],
                    Skills = ["TakeMagic", "K.O.Dance", "LifeDance"]
                },
                new DWM2Monster
                {
                    Name = "DarkCrab",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "BUG", OffspringMonster = "DarkCrab" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "CancerMan", OffspringMonster = "DarkCrab" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Clawster", OffspringMonster = "DarkCrab" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "Gamanian", OffspringMonster = "DarkCrab" },
                    ],
                    UsedIn = [],
                    Skills = ["Ironize", "MagicWall", "StepGuard"]
                },
                new DWM2Monster
                {
                    Name = "NiteWhip",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DarkCrab", MateMonster = "DEVIL", OffspringMonster = "NiteWhip" },
                        new BreedingPair { BaseMonster = "MadSpirit", MateMonster = "DEVIL", OffspringMonster = "NiteWhip" },
                        new BreedingPair { BaseMonster = "ZOMBIE", MateMonster = "MistyWing", OffspringMonster = "NiteWhip" },
                    ],
                    UsedIn = [],
                    Skills = ["WindBeast", "Lightning", "Informer"]
                },
                new DWM2Monster
                {
                    Name = "DeadNoble",
                    Type = Models.Enum.MonsterType.ZOMBIE,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "ArcDemon", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "Lionex", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "GateGuard", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "MadSpirit", MateMonster = "ArcDemon", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "MadSpirit", MateMonster = "Lionex", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "MadSpirit", MateMonster = "GateGuard", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "BoneSlave", MateMonster = "ArcDemon", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "BoneSlave", MateMonster = "Lionex", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "BoneSlave", MateMonster = "GateGuard", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "MetalDrak", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skeletor", MateMonster = "Roboster1", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "MetalDrak", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "CaptDead", MateMonster = "Roboster1", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "Copycat", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "Copycat", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "Copycat", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "DeadNoble", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "BoneSlave", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "Skeletor", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "DeadNoble", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "BoneSlave", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "Skeletor", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "DeadNoble", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "BoneSlave", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "Skeletor", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Skullgon", MateMonster = "CaptDead", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "CaptDead", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "Mudron", MateMonster = "CaptDead", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "MadSpirit", MateMonster = "Roboster2", OffspringMonster = "DeadNoble" },
                        new BreedingPair { BaseMonster = "DeadNite", MateMonster = "DeadNite", OffspringMonster = "DeadNoble" },
                    ],
                    UsedIn = [],
                    Skills = ["HealUs", "AquaCut", "TatsuCall"]
                },

                // MATERIAL
                new DWM2Monster
                {
                    Name = "Golem",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MudDoll", MateMonster = "MudDoll", OffspringMonster = "Golem" },
                    ],
                    UsedIn = [],
                    Skills = ["ChargeUp", "PsycheUp", "Meditate"]
                },
                new DWM2Monster
                {
                    Name = "MetalDrak",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Mimic", MateMonster = "Andreal", OffspringMonster = "MetalDrak" },
                        new BreedingPair { BaseMonster = "Mimic", MateMonster = "Spikerous", OffspringMonster = "MetalDrak" },
                        new BreedingPair { BaseMonster = "Mimic", MateMonster = "GreatDrak", OffspringMonster = "MetalDrak" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "DRAGON", OffspringMonster = "MetalDrak" },
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "DRAGON", OffspringMonster = "MetalDrak" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Andreal", OffspringMonster = "MetalDrak" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "Massacre", "SandStorm"]
                },
                new DWM2Monster
                {
                    Name = "StoneMan",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "Golem", OffspringMonster = "StoneMan" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "HornBeet", OffspringMonster = "StoneMan" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Digster", OffspringMonster = "StoneMan" },
                    ],
                    UsedIn = [],
                    Skills = ["StrongD", "Cover", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "EvilPot",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "DEVIL", OffspringMonster = "EvilPot" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Snaily", OffspringMonster = "EvilPot" },
                        new BreedingPair { BaseMonster = "Mimic", MateMonster = "Scallopa", OffspringMonster = "EvilPot" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "Massacre", "Outside"]
                },
                new DWM2Monster
                {
                    Name = "Gismo",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MadCandle", MateMonster = "DrakSlime", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadCandle", MateMonster = "Wyvern", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadCandle", MateMonster = "MistyWing", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadMirror", MateMonster = "DrakSlime", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadMirror", MateMonster = "Wyvern", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadMirror", MateMonster = "MistyWing", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "DrakSlime", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "Wyvern", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "MistyWing", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadCandle", MateMonster = "Phoenix", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadCandle", MateMonster = "FireWeed", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadCandle", MateMonster = "EvilSeed", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadMirror", MateMonster = "Phoenix", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadMirror", MateMonster = "FireWeed", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "MadMirror", MateMonster = "EvilSeed", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "Phoenix", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "FireWeed", OffspringMonster = "Gismo" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "EvilSeed", OffspringMonster = "Gismo" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "FrigidAir", "SuckAir"]
                },
                new DWM2Monster
                {
                    Name = "Brushead",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "WATER", OffspringMonster = "Brushead" },
                        new BreedingPair { BaseMonster = "Puppetor", MateMonster = "Demonite", OffspringMonster = "Brushead" },
                        new BreedingPair { BaseMonster = "Puppetor", MateMonster = "Pixy", OffspringMonster = "Brushead" },
                    ],
                    UsedIn = [],
                    Skills = ["OddDance", "SandStorm", "LoveRain"]
                },
                new DWM2Monster
                {
                    Name = "IceMan",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "Skullgon", OffspringMonster = "IceMan" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "WhiteKing", OffspringMonster = "IceMan" },
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "KingLeo", OffspringMonster = "IceMan" },
                        new BreedingPair { BaseMonster = "Roboster2", MateMonster = "KingLeo", OffspringMonster = "IceMan" },
                    ],
                    UsedIn = [],
                    Skills = ["IceBolt", "FrigidAir", "StrongD"]
                },
                new DWM2Monster
                {
                    Name = "BombCrag",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SpikyBoy", MateMonster = "SpikyBoy", OffspringMonster = "BombCrag" },
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "BUG", OffspringMonster = "BombCrag" },
                        new BreedingPair { BaseMonster = "DarkMate", MateMonster = "BUG", OffspringMonster = "BombCrag" },
                    ],
                    UsedIn = [],
                    Skills = ["Sacrifice", "Farewell", "RockThrow"]
                },
                new DWM2Monster
                {
                    Name = "Facer",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "PLANT", OffspringMonster = "Facer" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "Sacrifice", "LifeSong"]
                },
                new DWM2Monster
                {
                    Name = "Voodoll",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "DrakSlime", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "Snaily", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "SlimeNite", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "DrakSlime", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "Snaily", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "SlimeNite", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "RockSlime", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "RockSlime", OffspringMonster = "Voodoll" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Lipsy", OffspringMonster = "Voodoll" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "Surround", "PanicAll"]
                },
                new DWM2Monster
                {
                    Name = "Roboster1",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "SlimeBorg", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "GreatDrak", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "Unicorn", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "Ogre", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "Grendal", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "EvilArmor", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "DeadNoble", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "SabreMan", MateMonster = "Skeletor", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "GulpBeast", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Grizzly", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Trumpeter", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "KingLeo", OffspringMonster = "Roboster1" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "SkulRider", OffspringMonster = "Roboster1" },
                    ],
                    UsedIn = [],
                    Skills = ["SquallHit", "BiAttack", "RainSlash"]
                },
                new DWM2Monster
                {
                    Name = "DarkMate",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "GoldGolem", MateMonster = "MetalKing", OffspringMonster = "DarkMate" },
                    ],
                    UsedIn = [],
                    Skills = ["Beat", "Hellblast", "EerieLite"]
                },
                new DWM2Monster
                {
                    Name = "Mimic",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "ZOMBIE", OffspringMonster = "Mimic" },
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "RushFish", OffspringMonster = "Mimic" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "BoxSlime", OffspringMonster = "Mimic" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "Beat", "EagleEye"]
                },
                new DWM2Monster
                {
                    Name = "GoldGolem",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "IceMan", MateMonster = "LavaMan", OffspringMonster = "GoldGolem" },
                        new BreedingPair { BaseMonster = "LavaMan", MateMonster = "BossTroll", OffspringMonster = "GoldGolem" },
                    ],
                    UsedIn = [],
                    Skills = ["BigBang", "Surge", "TatsuCall"]
                },
                new DWM2Monster
                {
                    Name = "SpikyBoy",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "BUG", OffspringMonster = "SpikyBoy" },
                    ],
                    UsedIn = [],
                    Skills = ["Sacrifice", "SlimeBlow", "HighJump"]
                },
                new DWM2Monster
                {
                    Name = "SabreMan",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "EvilWand", MateMonster = "LandOwl", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "EvilWand", MateMonster = "MadGoose", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "EvilWand", MateMonster = "Phoenix", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Voodoll", MateMonster = "LandOwl", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Voodoll", MateMonster = "MadGoose", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Voodoll", MateMonster = "Phoenix", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "LandOwl", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "MadGoose", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "Phoenix", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "LandOwl", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "MadGoose", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "Phoenix", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "EvilWand", MateMonster = "FunkyBird", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Voodoll", MateMonster = "FunkyBird", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "Golem", MateMonster = "FunkyBird", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "StoneMan", MateMonster = "FunkyBird", OffspringMonster = "SabreMan" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "GiantWorm", OffspringMonster = "SabreMan" },
                    ],
                    UsedIn = [],
                    Skills = ["RobMagic", "DevilCut", "Paralyze"]
                },
                new DWM2Monster
                {
                    Name = "Roboster2",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "Roboster1", OffspringMonster = "Roboster2" },
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "Roboster2", OffspringMonster = "Roboster2" },
                    ],
                    UsedIn = [],
                    Skills = ["BoltSlash", "MetalCut", "GigaSlash"]
                },
                new DWM2Monster
                {
                    Name = "Exaucers",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Dracky", OffspringMonster = "Exaucers" },
                    ],
                    UsedIn = [],
                    Skills = ["TakeMagic", "WindBeast", "PaniDance"]
                },
                new DWM2Monster
                {
                    Name = "JewelBag",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "SLIME", OffspringMonster = "JewelBag" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "StopSpell", "PanicAll"]
                },
                new DWM2Monster
                {
                    Name = "CloudKing",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "KingSlime", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "SpotKing", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "SkyDragon", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "LampGenie", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "WhiteKing", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "KingSquid", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "WhaleMage", OffspringMonster = "CloudKing" },
                        new BreedingPair { BaseMonster = "Gismo", MateMonster = "DracoLord1", OffspringMonster = "CloudKing" },
                    ],
                    UsedIn = [],
                    Skills = ["Infernos", "Barrier", "Surge"]
                },
                new DWM2Monster
                {
                    Name = "MadMirror",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "DEVIL", OffspringMonster = "MadMirror" },
                    ],
                    UsedIn = [],
                    Skills = ["MagicBack", "Transform", "Outside"]
                },
                new DWM2Monster
                {
                    Name = "MadCandle",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "BEAST", OffspringMonster = "MadCandle" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "PsycheUp", "Whistle"]
                },
                new DWM2Monster
                {
                    Name = "Balzak",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "LavaMan", MateMonster = "DEVIL", OffspringMonster = "Balzak" },
                        new BreedingPair { BaseMonster = "IceMan", MateMonster = "DEVIL", OffspringMonster = "Balzak" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "BOSS", OffspringMonster = "Balzak" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "Bolt", "MultiCut"]
                },
                new DWM2Monster
                {
                    Name = "Puppetor",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "Gremlin", OffspringMonster = "Puppetor" },
                    ],
                    UsedIn = [],
                    Skills = ["OddDance", "LureDance", "Pheromone"]
                },
                new DWM2Monster
                {
                    Name = "CurseLamp",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "BIRD", OffspringMonster = "CurseLamp" },
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "WingTree", OffspringMonster = "CurseLamp" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "Speed", "TwinHits"]
                },
                new DWM2Monster
                {
                    Name = "MudDoll",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "Goopi", OffspringMonster = "MudDoll" },
                        new BreedingPair { BaseMonster = "Goopi", MateMonster = "CancerMan", OffspringMonster = "MudDoll" },
                    ],
                    UsedIn = [],
                    Skills = ["OddDance", "Hustle", "SideStep"]
                },
                new DWM2Monster
                {
                    Name = "LavaMan",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "Orochi", OffspringMonster = "LavaMan" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "KingLeo", OffspringMonster = "LavaMan" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "ZapBird", OffspringMonster = "LavaMan" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "ArcDemon", OffspringMonster = "LavaMan" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "Centasaur", OffspringMonster = "LavaMan" },
                        new BreedingPair { BaseMonster = "MetalDrak", MateMonster = "BossTroll", OffspringMonster = "LavaMan" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "FireAir", "Cover"]
                },
                new DWM2Monster
                {
                    Name = "ProtoMech",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "EvilArmor", OffspringMonster = "ProtoMech" },
                        new BreedingPair { BaseMonster = "Roboster1", MateMonster = "SLIME", OffspringMonster = "ProtoMech" },
                        new BreedingPair { BaseMonster = "RogueNite", MateMonster = "DEVIL", OffspringMonster = "ProtoMech" },
                    ],
                    UsedIn = [],
                    Skills = ["SlimeBlow", "ChargeUp", "Ramming"]
                },
                new DWM2Monster
                {
                    Name = "EvilWand",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "DRAGON", OffspringMonster = "EvilWand" },
                    ],
                    UsedIn = [],
                    Skills = ["DeChaos", "FrigidAir", "MapMagic"]
                },
                new DWM2Monster
                {
                    Name = "CoilBird",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "BIRD", OffspringMonster = "CoilBird" },
                    ],
                    UsedIn = [],
                    Skills = ["DeChaos", "NumbOff", "SuckAll"]
                },
                new DWM2Monster
                {
                    Name = "RogueNite",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "MATERIAL", MateMonster = "ZOMBIE", OffspringMonster = "RogueNite" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "MetalCut", "EvilSlash"]
                },
                new DWM2Monster
                {
                    Name = "Goopi",
                    Type = Models.Enum.MonsterType.MATERIAL,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "JewelBag", MateMonster = "SLIME", OffspringMonster = "Goopi" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "LegSweep", "Dodge"]
                },

                // WATER
                new DWM2Monster
                {
                    Name = "Grakos",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "BOSS", OffspringMonster = "Grakos" },
                    ],
                    UsedIn = [],
                    Skills = ["TwinHits", "HighJump", "SandStorm"]
                },
                new DWM2Monster
                {
                    Name = "Aquarella",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "BUG", OffspringMonster = "Aquarella" },
                    ],
                    UsedIn = [],
                    Skills = ["Barrier", "SquallHit", "Geyser"]
                },
                new DWM2Monster
                {
                    Name = "Moray",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "DRAGON", OffspringMonster = "Moray" },
                    ],
                    UsedIn = [],
                    Skills = ["Sleep", "PsycheUp", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "FishRider",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "Pixy", OffspringMonster = "FishRider" },
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "Demonite", OffspringMonster = "FishRider" },
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "SkulRider", OffspringMonster = "FishRider" },
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "Gremlin", OffspringMonster = "FishRider" },
                    ],
                    UsedIn = [],
                    Skills = ["BoltSlash", "RainSlash", "Dodge"]
                },
                new DWM2Monster
                {
                    Name = "Octokid",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "MATERIAL", OffspringMonster = "Octokid" },
                    ],
                    UsedIn = [],
                    Skills = ["Heal", "MPass", "LureDance"]
                },
                new DWM2Monster
                {
                    Name = "Scallopa",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "RogueWave", MateMonster = "Mimic", OffspringMonster = "Scallopa" },
                        new BreedingPair { BaseMonster = "RogueWave", MateMonster = "DEVIL", OffspringMonster = "Scallopa" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "MagicWall", "Radiant"]
                },
                new DWM2Monster
                {
                    Name = "Gamanian",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Aquarella", MateMonster = "DarkEye", OffspringMonster = "Gamanian" },
                        new BreedingPair { BaseMonster = "Aquarella", MateMonster = "MedusaEye", OffspringMonster = "Gamanian" },
                        new BreedingPair { BaseMonster = "Aquarella", MateMonster = "BUG", OffspringMonster = "Gamanian" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "NapAttack", "LushLicks"]
                },
                new DWM2Monster
                {
                    Name = "KingSquid",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "Octogon", OffspringMonster = "KingSquid" },
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "Mudou", OffspringMonster = "KingSquid" },
                    ],
                    UsedIn = [],
                    Skills = ["Vivify", "RainSlash", "PsycheUp"]
                },
                new DWM2Monster
                {
                    Name = "HoodSquid",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "CancerMan", MateMonster = "WhaleMage", OffspringMonster = "HoodSquid" },
                        new BreedingPair { BaseMonster = "CancerMan", MateMonster = "EvilWand", OffspringMonster = "HoodSquid" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "BiAttack", "LureDance"]
                },
                new DWM2Monster
                {
                    Name = "Poseidon",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Grakos", MateMonster = "Mudou", OffspringMonster = "Poseidon" },
                    ],
                    UsedIn = [],
                    Skills = ["Bolt", "Focus", "Dodge"]
                },
                new DWM2Monster
                {
                    Name = "WhaleMage",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "HoodSquid", MateMonster = "1EyeClown", OffspringMonster = "WhaleMage" },
                        new BreedingPair { BaseMonster = "HoodSquid", MateMonster = "Reaper", OffspringMonster = "WhaleMage" },
                        new BreedingPair { BaseMonster = "HoodSquid", MateMonster = "RushFish", OffspringMonster = "WhaleMage" },
                    ],
                    UsedIn = [],
                    Skills = ["Antidote", "Watershot", "Geyser"]
                },
                new DWM2Monster
                {
                    Name = "Petiteel",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "SLIME", OffspringMonster = "Petiteel" },
                    ],
                    UsedIn = [],
                    Skills = ["Speed", "TwinHits", "Ramming"]
                },
                new DWM2Monster
                {
                    Name = "Starfish",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "HoodSquid", MateMonster = "SLIME", OffspringMonster = "Starfish" },
                        new BreedingPair { BaseMonster = "Octoreach", MateMonster = "SLIME", OffspringMonster = "Starfish" },
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "SLIME", OffspringMonster = "Starfish" },
                        new BreedingPair { BaseMonster = "HoodSquid", MateMonster = "KingSquid", OffspringMonster = "Starfish" },
                        new BreedingPair { BaseMonster = "Octoreach", MateMonster = "KingSquid", OffspringMonster = "Starfish" },
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "KingSquid", OffspringMonster = "Starfish" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "PoisonHit", "OddDance"]
                },
                new DWM2Monster
                {
                    Name = "Merman",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "DEVIL", OffspringMonster = "Merman" },
                    ],
                    UsedIn = [],
                    Skills = ["Vivify", "Sap", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "WalrusMan",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "BEAST", OffspringMonster = "WalrusMan" },
                    ],
                    UsedIn = [],
                    Skills = ["BugBlow", "EvilSlash", "Massacre"]
                },
                new DWM2Monster
                {
                    Name = "RushFish",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "GulpBeast", OffspringMonster = "RushFish" },
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "Droll", OffspringMonster = "RushFish" },
                        new BreedingPair { BaseMonster = "Angleron", MateMonster = "DRAGON", OffspringMonster = "RushFish" },
                    ],
                    UsedIn = [],
                    Skills = ["Upper", "Kamikaze", "SandStorm"]
                },
                new DWM2Monster
                {
                    Name = "PutreFish",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "ZOMBIE", OffspringMonster = "PutreFish" },
                    ],
                    UsedIn = [],
                    Skills = ["PanicAll", "Watershot", "Ramming"]
                },
                new DWM2Monster
                {
                    Name = "SeaHorse",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Petiteel", MateMonster = "DRAGON", OffspringMonster = "SeaHorse" },
                        new BreedingPair { BaseMonster = "Petiteel", MateMonster = "DEVIL", OffspringMonster = "SeaHorse" },
                    ],
                    UsedIn = [],
                    Skills = ["FrigidAir", "Geyser", "BladeD"]
                },
                new DWM2Monster
                {
                    Name = "Clawster",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Gamanian", MateMonster = "ArmyCrab", OffspringMonster = "Clawster" },
                        new BreedingPair { BaseMonster = "Gamanian", MateMonster = "DEVIL", OffspringMonster = "Clawster" },
                    ],
                    UsedIn = [],
                    Skills = ["DrakSlash", "MetalCut", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "Digong",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "RushFish", MateMonster = "Spikerous", OffspringMonster = "Digong" },
                        new BreedingPair { BaseMonster = "RushFish", MateMonster = "RogueWave", OffspringMonster = "Digong" },
                        new BreedingPair { BaseMonster = "RushFish", MateMonster = "MadGoose", OffspringMonster = "Digong" },
                        new BreedingPair { BaseMonster = "RushFish", MateMonster = "Gigantes", OffspringMonster = "Digong" },
                        new BreedingPair { BaseMonster = "RushFish", MateMonster = "Golem", OffspringMonster = "Digong" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "Ramming", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "MerTiger",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Merman", MateMonster = "GulpBeast", OffspringMonster = "MerTiger" },
                        new BreedingPair { BaseMonster = "Merman", MateMonster = "MadCat", OffspringMonster = "MerTiger" },
                    ],
                    UsedIn = [],
                    Skills = ["IceBolt", "Sleep", "WarCry"]
                },
                new DWM2Monster
                {
                    Name = "Pumpoise",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "Mommonja", OffspringMonster = "Pumpoise" },
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "DuckKite", OffspringMonster = "Pumpoise" },
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "MadPecker", OffspringMonster = "Pumpoise" },
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "MadGoose", OffspringMonster = "Pumpoise" },
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "CragDevil", OffspringMonster = "Pumpoise" },
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "SpikyBoy", OffspringMonster = "Pumpoise" },
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "BombCrag", OffspringMonster = "Pumpoise" },
                    ],
                    UsedIn = [],
                    Skills = ["CallHelp", "SuckAir", "Dodge"]
                },
                new DWM2Monster
                {
                    Name = "Aquadon",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Digong", MateMonster = "GreatDrak", OffspringMonster = "Aquadon" },
                        new BreedingPair { BaseMonster = "Digong", MateMonster = "Coatol", OffspringMonster = "Aquadon" },
                        new BreedingPair { BaseMonster = "Digong", MateMonster = "Orligon", OffspringMonster = "Aquadon" },
                    ],
                    UsedIn = [],
                    Skills = ["RobMagic", "WindBeast", "Berserker"]
                },
                new DWM2Monster
                {
                    Name = "RayGigas",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "BIRD", OffspringMonster = "RayGigas" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "MouthShut", "AquaWall"]
                },
                new DWM2Monster
                {
                    Name = "Octoreach",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Petiteel", MateMonster = "BEAST", OffspringMonster = "Octoreach" },
                    ],
                    UsedIn = [],
                    Skills = ["OddDance", "PaniDance", "Geyser"]
                },
                new DWM2Monster
                {
                    Name = "CancerMan",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Clawster", MateMonster = "Clawster", OffspringMonster = "CancerMan" },
                        new BreedingPair { BaseMonster = "Clawster", MateMonster = "DEVIL", OffspringMonster = "CancerMan" },
                    ],
                    UsedIn = [],
                    Skills = ["BoltSlash", "BeastCut", "RainSlash"]
                },
                new DWM2Monster
                {
                    Name = "AxeShark",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "CancerMan", MateMonster = "BattleRex", OffspringMonster = "AxeShark" },
                        new BreedingPair { BaseMonster = "CancerMan", MateMonster = "ArcDemon", OffspringMonster = "AxeShark" },
                    ],
                    UsedIn = [],
                    Skills = ["Sap", "RainSlash", "Cover"]
                },
                new DWM2Monster
                {
                    Name = "Octoraid",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "ChopClown", OffspringMonster = "Octoraid" },
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "EvilArmor", OffspringMonster = "Octoraid" },
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "GateGuard", OffspringMonster = "Octoraid" },
                        new BreedingPair { BaseMonster = "Octogon", MateMonster = "Lionex", OffspringMonster = "Octoraid" },
                    ],
                    UsedIn = [],
                    Skills = ["DrakSlash", "SquallHit", "GigaSlash"]
                },
                new DWM2Monster
                {
                    Name = "Anemon",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "PLANT", OffspringMonster = "Anemon" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Paralyze", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "Angleron",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Petiteel", MateMonster = "MATERIAL", OffspringMonster = "Angleron" },
                    ],
                    UsedIn = [],
                    Skills = ["Bolt", "Surround", "SleepAir"]
                },
                new DWM2Monster
                {
                    Name = "RogueWave",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WATER", MateMonster = "JewelBag", OffspringMonster = "RogueWave" },
                    ],
                    UsedIn = [],
                    Skills = ["Watershot", "PoisonGas", "AquaWall"]
                },
                new DWM2Monster
                {
                    Name = "Octogon",
                    Type = Models.Enum.MonsterType.WATER,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Octoreach", MateMonster = "Octoreach", OffspringMonster = "Octogon" },
                    ],
                    UsedIn = [],
                    Skills = ["MPass", "BiAttack", "Hustle"]
                },

                // BOSS
                new DWM2Monster
                {
                    Name = "LordDraco",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DracoLord1", MateMonster = "Orligon", OffspringMonster = "LordDraco" },
                    ],
                    UsedIn = [],
                    Skills = ["Bolt", "Hellblast", "Focus"]
                },
                new DWM2Monster
                {
                    Name = "AsuraZoma",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Zoma", MateMonster = "PsychoPiz", OffspringMonster = "AsuraZoma" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "GigaSlash", "Focus"]
                },
                new DWM2Monster
                {
                    Name = "Mudou",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Baramos", MateMonster = "Gorago", OffspringMonster = "Mudou" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "FrigidAir", "PoisonGas"]
                },
                new DWM2Monster
                {
                    Name = "Orgodemir2",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Orgodemir1", MateMonster = "LordDraco", OffspringMonster = "Orgodemir2" },
                        new BreedingPair { BaseMonster = "Orgodemir1", MateMonster = "GigaDraco", OffspringMonster = "Orgodemir2" },
                    ],
                    UsedIn = [],
                    Skills = ["MegaMagic", "DeMagic", "LifeSong"]
                },
                new DWM2Monster
                {
                    Name = "Hargon",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "WhiteKing", MateMonster = "MetalKing", OffspringMonster = "Hargon" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "Bang", "TatsuCall"]
                },
                new DWM2Monster
                {
                    Name = "Pizzaro",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Durran", MateMonster = "Divinegon", OffspringMonster = "Pizzaro" },
                    ],
                    UsedIn = [],
                    Skills = ["Hellblast", "FireAir", "BiAttack"]
                },
                new DWM2Monster
                {
                    Name = "DeathMore1",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Mirudraas1", MateMonster = "Azurile", OffspringMonster = "DeathMore1" },
                        new BreedingPair { BaseMonster = "Mirudraas2", MateMonster = "Zoma", OffspringMonster = "DeathMore1" },
                        new BreedingPair { BaseMonster = "Zoma", MateMonster = "Azurile", OffspringMonster = "DeathMore1" },
                        new BreedingPair { BaseMonster = "Zoma", MateMonster = "Mirudraas1", OffspringMonster = "DeathMore1" },
                        new BreedingPair { BaseMonster = "Zoma", MateMonster = "Mirudraas2", OffspringMonster = "DeathMore1" },
                    ],
                    UsedIn = [],
                    Skills = ["BigBang", "Hellblast", "TatsuCall"]
                },
                new DWM2Monster
                {
                    Name = "Darck",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds = [],
                    UsedIn = [],
                    Skills = ["Firebal", "Bang", "ChargeUp"]
                },
                new DWM2Monster
                {
                    Name = "Sidoh",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Jamirus", MateMonster = "Rosevine", OffspringMonster = "Sidoh" },
                    ],
                    UsedIn = [],
                    Skills = ["Hellblast", "FireAir", "FrigidAir"]
                },
                new DWM2Monster
                {
                    Name = "PsychoPiz",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Pizzaro", MateMonster = "Esterk", OffspringMonster = "PsychoPiz" },
                    ],
                    UsedIn = [],
                    Skills = ["BigBang", "FrigidAir", "DeMagic"]
                },
                new DWM2Monster
                {
                    Name = "DeathMore2",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DeathMore1", MateMonster = "Armorpion", OffspringMonster = "DeathMore2" },
                        new BreedingPair { BaseMonster = "DeathMore1", MateMonster = "Titanis", OffspringMonster = "DeathMore2" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "Ramming", "UltraDown"]
                },
                new DWM2Monster
                {
                    Name = "Genosidoh",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Sidoh", MateMonster = "Titanis", OffspringMonster = "Genosidoh" },
                    ],
                    UsedIn = [],
                    Skills = ["Barrier", "WindBeast", "MultiCut"]
                },
                new DWM2Monster
                {
                    Name = "Esterk",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Pizzaro", MateMonster = "Gorago", OffspringMonster = "Esterk" },
                        new BreedingPair { BaseMonster = "Pizzaro", MateMonster = "KingLeo", OffspringMonster = "Esterk" },
                    ],
                    UsedIn = [],
                    Skills = ["BiAttack", "RainSlash", "GigaSlash"]
                },
                new DWM2Monster
                {
                    Name = "DeathMore3",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DeathMore2", MateMonster = "DarkMate", OffspringMonster = "DeathMore3" },
                        new BreedingPair { BaseMonster = "DeathMore2", MateMonster = "Mudou", OffspringMonster = "DeathMore3" },
                        new BreedingPair { BaseMonster = "DeathMore2", MateMonster = "Poseidon", OffspringMonster = "DeathMore3" },
                    ],
                    UsedIn = [],
                    Skills = ["BigBang", "DeMagic", "Focus"]
                },
                new DWM2Monster
                {
                    Name = "DracoLord1",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Servant", MateMonster = "Andreal", OffspringMonster = "DracoLord1" },
                        new BreedingPair { BaseMonster = "Servant", MateMonster = "GreatDrak", OffspringMonster = "DracoLord1" },
                    ],
                    UsedIn = [],
                    Skills = ["Firebal", "BeDragon", "Meditate"]
                },
                new DWM2Monster
                {
                    Name = "Baramos",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Hargon", MateMonster = "Orochi", OffspringMonster = "Baramos" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "Hellblast", "RockThrow"]
                },
                new DWM2Monster
                {
                    Name = "Mirudraas1",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Esterk", MateMonster = "GoldSlime", OffspringMonster = "Mirudraas1" },
                    ],
                    UsedIn = [],
                    Skills = ["Blaze", "Bang", "Bolt"]
                },
                new DWM2Monster
                {
                    Name = "DarkDrium",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DeathMore3", MateMonster = "Watabou", OffspringMonster = "DarkDrium" },
                        new BreedingPair { BaseMonster = "DeathMore3", MateMonster = "GranSlime", OffspringMonster = "DarkDrium" },
                        new BreedingPair { BaseMonster = "DeathMore3", MateMonster = "AsuraZoma", OffspringMonster = "DarkDrium" },
                    ],
                    UsedIn = [],
                    Skills = ["Bolt", "FireAir", "FrigidAir"]
                },
                new DWM2Monster
                {
                    Name = "DracoLord2",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DracoLord1", MateMonster = "Divinegon", OffspringMonster = "DracoLord2" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "Massacre", "Surge"]
                },
                new DWM2Monster
                {
                    Name = "Zoma",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "DracoLord1", MateMonster = "Sidoh", OffspringMonster = "Zoma" },
                        new BreedingPair { BaseMonster = "DracoLord2", MateMonster = "Sidoh", OffspringMonster = "Zoma" },
                    ],
                    UsedIn = [],
                    Skills = ["BigBang", "FrigidAir", "DeMagic"]
                },
                new DWM2Monster
                {
                    Name = "Mirudraas2",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "Mirudraas1", MateMonster = "Orligon", OffspringMonster = "Mirudraas2" },
                    ],
                    UsedIn = [],
                    Skills = ["FireAir", "DeMagic", "SuckAir"]
                },
                new DWM2Monster
                {
                    Name = "Orgodemir1",
                    Type = Models.Enum.MonsterType.BOSS,
                    Breeds =
                    [
                        new BreedingPair { BaseMonster = "PsychoPiz", MateMonster = "Niterich", OffspringMonster = "Orgodemir1" },
                    ],
                    UsedIn = [],
                    Skills = ["Bang", "EvilSlash", "Focus"]
                },
            ];

            Skills = [];

            // Infer UsedIn from Breeds across all monsters
            var typeNames = System.Enum.GetNames<Models.Enum.MonsterType>().ToHashSet();

            foreach (var monster in Monsters)
            {
                var typeName = monster.Type.ToString();
                monster.UsedIn = Monsters
                    .SelectMany(m => m.Breeds)
                    .Where(b =>
                        b.BaseMonster == monster.Name ||
                        b.MateMonster == monster.Name ||
                        (b.BaseMonster == typeName && typeNames.Contains(b.BaseMonster)) ||
                        (b.MateMonster == typeName && typeNames.Contains(b.MateMonster)))
                    .Select(b => new BreedingPair
                    {
                        BaseMonster = (typeNames.Contains(b.BaseMonster) && b.BaseMonster == typeName) ? monster.Name : b.BaseMonster,
                        MateMonster = (typeNames.Contains(b.MateMonster) && b.MateMonster == typeName) ? monster.Name : b.MateMonster,
                        OffspringMonster = b.OffspringMonster
                    })
                    .ToList();

                monster.DirectUsedIn = Monsters
                    .SelectMany(m => m.Breeds)
                    .Where(b =>
                        b.BaseMonster == monster.Name || b.MateMonster == monster.Name)
                    .ToList();
            }
        }
    }
}
