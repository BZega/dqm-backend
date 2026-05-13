using DQM.Api.Models;

namespace DQM.Api.Business.Repository
{
    public class MonsterDataStore
    {
        public readonly List<ChildMonster> Monster;
        public static MonsterTypeBonus MonsterBonus;

        public MonsterDataStore()
        {
            Monster =
            [
                new ChildMonster {
                    Id = 1,
                    Name = "Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "430",
                        Attack = "460",
                        Defense = "370",
                        Agility = "640",
                        Wisdom = "260"
                    }  
                },
                new ChildMonster {
                    Id = 2,
                    Name = "Goonache Goodie",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "450",
                        Attack = "560",
                        Defense = "420",
                        Agility = "420",
                        Wisdom = "510"
                    }
                },
                new ChildMonster {
                    Id = 3,
                    Name = "Shell Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1430",
                        MP = "520",
                        Attack = "380",
                        Defense = "840",
                        Agility = "280",
                        Wisdom = "500"
                    }
                },
                new ChildMonster {
                    Id = 4,
                    Name = "Buddy Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "540",
                        Attack = "550",
                        Defense = "240",
                        Agility = "490",
                        Wisdom = "680"
                    }
                },
                new ChildMonster
                {
                    Id = 5,
                    Name = "Scallop Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "410",
                        Attack = "460",
                        Defense = "600",
                        Agility = "490",
                        Wisdom = "550"
                    }
                },
                new ChildMonster
                {
                    Id = 6,
                    Name = "Wing Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1320",
                        MP = "480",
                        Attack = "540",
                        Defense = "330",
                        Agility = "600",
                        Wisdom = "530"
                    }
                },
                new ChildMonster
                {
                    Id = 7,
                    Name = "Bubble Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1400",
                        MP = "620",
                        Attack = "500",
                        Defense = "490",
                        Agility = "420",
                        Wisdom = "350"
                    }
                },
                new ChildMonster
                {
                    Id = 8,
                    Name = "Healslime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1320",
                        MP = "600",
                        Attack = "350",
                        Defense = "410",
                        Agility = "630",
                        Wisdom = "650"
                    }
                },
                new ChildMonster
                {
                    Id = 9,
                    Name = "Slimeshroom",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1400",
                        MP = "380",
                        Attack = "520",
                        Defense = "410",
                        Agility = "480",
                        Wisdom = "510"
                    }
                },
                new ChildMonster
                {
                    Id = 10,
                    Name = "Fright Bulb",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "490",
                        Attack = "510",
                        Defense = "440",
                        Agility = "510",
                        Wisdom = "490"
                    }
                },
                new ChildMonster
                {
                    Id = 11,
                    Name = "Feral Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "270",
                        Attack = "690",
                        Defense = "380",
                        Agility = "430",
                        Wisdom = "450"
                    }
                },
                new ChildMonster
                {
                    Id = 12,
                    Name = "Snowmangler",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "480",
                        Attack = "500",
                        Defense = "580",
                        Agility = "390",
                        Wisdom = "580"
                    }
                },
                new ChildMonster
                {
                    Id = 13,
                    Name = "Snail Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "470",
                        Attack = "460",
                        Defense = "820",
                        Agility = "210",
                        Wisdom = "630"
                    }
                },
                new ChildMonster
                {
                    Id = 14,
                    Name = "Slime Stack",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "390",
                        Attack = "570",
                        Defense = "510",
                        Agility = "490",
                        Wisdom = "520"
                    }
                },
                new ChildMonster
                {
                    Id = 15,
                    Name = "Slime Knight",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = true,
                    MaxStat = new Stats()
                    {
                        HP = "1320",
                        MP = "410",
                        Attack = "580",
                        Defense = "590",
                        Agility = "470",
                        Wisdom = "520"
                    }
                },
                new ChildMonster
                {
                    Id = 16,
                    Name = "She-Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Titan,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1480",
                        MP = "400",
                        Attack = "530",
                        Defense = "350",
                        Agility = "450",
                        Wisdom = "270"
                    }
                },
                new ChildMonster
                {
                    Id = 17,
                    Name = "Onion Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "430",
                        Attack = "510",
                        Defense = "530",
                        Agility = "570",
                        Wisdom = "220"
                    }
                },
                new ChildMonster
                {
                    Id = 18,
                    Name = "Drake Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1380",
                        MP = "460",
                        Attack = "540",
                        Defense = "380",
                        Agility = "550",
                        Wisdom = "360"
                    }
                },
                new ChildMonster
                {
                    Id = 19,
                    Name = "Mottle Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1420",
                        MP = "460",
                        Attack = "460",
                        Defense = "450",
                        Agility = "510",
                        Wisdom = "370"
                    }
                },
                new ChildMonster
                {
                    Id = 20,
                    Name = "Box Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                   MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "600",
                        Attack = "470",
                        Defense = "670",
                        Agility = "280",
                        Wisdom = "650"
                    }
                },
                new ChildMonster
                {
                    Id = 21,
                    Name = "Sprite Bulb",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1280",
                        MP = "550",
                        Attack = "510",
                        Defense = "370",
                        Agility = "600",
                        Wisdom = "640"
                    }
                },
                new ChildMonster
                {
                    Id = 22,
                    Name = "Angel Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1320",
                        MP = "650",
                        Attack = "350",
                        Defense = "420",
                        Agility = "590",
                        Wisdom = "670"
                    }
                },
                new ChildMonster
                {
                    Id = 23,
                    Name = "Sugarstar Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1280",
                        MP = "420",
                        Attack = "480",
                        Defense = "490",
                        Agility = "640",
                        Wisdom = "630"
                    }
                },
                new ChildMonster
                {
                    Id = 24,
                    Name = "Rubble Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "380",
                        Attack = "540",
                        Defense = "690",
                        Agility = "400",
                        Wisdom = "510"
                    }
                },
                new ChildMonster
                {
                    Id = 25,
                    Name = "Spiny Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                   MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "450",
                        Attack = "610",
                        Defense = "540",
                        Agility = "420",
                        Wisdom = "410"
                    }
                },
                new ChildMonster
                {
                    Id = 26,
                    Name = "Slick Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "410",
                        Attack = "490",
                        Defense = "380",
                        Agility = "630",
                        Wisdom = "510"
                    }
                },
                new ChildMonster
                {
                    Id = 27,
                    Name = "Dark Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "590",
                        Attack = "400",
                        Defense = "420",
                        Agility = "530",
                        Wisdom = "670"
                    }
                },
                new ChildMonster
                {
                    Id = 28,
                    Name = "Mouldy Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "490",
                        Attack = "520",
                        Defense = "470",
                        Agility = "410",
                        Wisdom = "520"
                    }
                },
                new ChildMonster
                {
                    Id = 29,
                    Name = "Metal Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "740",
                        MP = "610",
                        Attack = "610",
                        Defense = "1200",
                        Agility = "1110",
                        Wisdom = "640"
                    }
                },
                new ChildMonster
                {
                    Id = 30,
                    Name = "Behemoth Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1380",
                        MP = "440",
                        Attack = "580",
                        Defense = "540",
                        Agility = "460",
                        Wisdom = "320"
                    }
                },
                new ChildMonster
                {
                    Id = 31,
                    Name = "King Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                   MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "350",
                        Attack = "490",
                        Defense = "550",
                        Agility = "370",
                        Wisdom = "640"
                    }
                },
                new ChildMonster
                {
                    Id = 32,
                    Name = "Wild Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1400",
                        MP = "270",
                        Attack = "660",
                        Defense = "400",
                        Agility = "440",
                        Wisdom = "430"
                    }
                },
                new ChildMonster
                {
                    Id = 33,
                    Name = "Dragon Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "450",
                        Attack = "550",
                        Defense = "420",
                        Agility = "530",
                        Wisdom = "390"
                    }
                },
                new ChildMonster
                {
                    Id = 34,
                    Name = "Scuttle Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "360",
                        Attack = "540",
                        Defense = "640",
                        Agility = "440",
                        Wisdom = "380"
                    }
                },
                new ChildMonster
                {
                    Id = 35,
                    Name = "Dark King Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1270",
                        MP = "460",
                        Attack = "560",
                        Defense = "430",
                        Agility = "530",
                        Wisdom = "750"
                    }
                },
                new ChildMonster
                {
                    Id = 36,
                    Name = "Cococoa Blobelisk",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                   MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "480",
                        Attack = "470",
                        Defense = "360",
                        Agility = "600",
                        Wisdom = "480"
                    }
                },
                new ChildMonster
                {
                    Id = 37,
                    Name = "Slimecicle",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1330",
                        MP = "560",
                        Attack = "510",
                        Defense = "580",
                        Agility = "410",
                        Wisdom = "600"
                    }
                },
                new ChildMonster
                {
                    Id = 38,
                    Name = "King Bubble Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1450",
                        MP = "480",
                        Attack = "470",
                        Defense = "500",
                        Agility = "270",
                        Wisdom = "640"
                    }
                },
                new ChildMonster
                {
                    Id = 39,
                    Name = "Cureslime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "610",
                        Attack = "360",
                        Defense = "370",
                        Agility = "530",
                        Wisdom = "660"
                    }
                },
                new ChildMonster
                {
                    Id = 40,
                    Name = "Beshemoth Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1460",
                        MP = "460",
                        Attack = "590",
                        Defense = "580",
                        Agility = "250",
                        Wisdom = "340"
                    }
                },
                new ChildMonster
                {
                    Id = 41,
                    Name = "Pasty Pastry",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "450",
                        Attack = "510",
                        Defense = "400",
                        Agility = "420",
                        Wisdom = "630"
                    }
                },
                new ChildMonster
                {
                    Id = 42,
                    Name = "Jester Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1300",
                        MP = "660",
                        Attack = "400",
                        Defense = "410",
                        Agility = "570",
                        Wisdom = "690"
                    }
                },
                new ChildMonster
                {
                    Id = 43,
                    Name = "Shadow Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1290",
                        MP = "470",
                        Attack = "560",
                        Defense = "450",
                        Agility = "600",
                        Wisdom = "500"
                    }
                },
                new ChildMonster
                {
                    Id = 44,
                    Name = "Flutter Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1320",
                        MP = "500",
                        Attack = "510",
                        Defense = "330",
                        Agility = "610",
                        Wisdom = "550"
                    }
                },
                new ChildMonster
                {
                    Id = 45,
                    Name = "Creme Caraslime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1440",
                        MP = "460",
                        Attack = "630",
                        Defense = "410",
                        Agility = "290",
                        Wisdom = "430"
                    }
                },
                new ChildMonster
                {
                    Id = 46,
                    Name = "Cyber Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "340",
                        Attack = "590",
                        Defense = "530",
                        Agility = "420",
                        Wisdom = "570"
                    }
                },
                new ChildMonster
                {
                    Id = 47,
                    Name = "Liquid Metal Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "830",
                        MP = "560",
                        Attack = "550",
                        Defense = "1200",
                        Agility = "1000",
                        Wisdom = "720"
                    }
                },
                new ChildMonster
                {
                    Id = 48,
                    Name = "Mottle She-Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1460",
                        MP = "460",
                        Attack = "410",
                        Defense = "270",
                        Agility = "600",
                        Wisdom = "310"
                    }
                },
                new ChildMonster
                {
                    Id = 49,
                    Name = "Metal Slime Knight",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = true,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "300",
                        Attack = "590",
                        Defense = "620",
                        Agility = "500",
                        Wisdom = "400"
                    }
                },
                new ChildMonster
                {
                    Id = 50,
                    Name = "King Jester Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1270",
                        MP = "510",
                        Attack = "530",
                        Defense = "430",
                        Agility = "570",
                        Wisdom = "680"
                    }
                },
                new ChildMonster
                {
                    Id = 51,
                    Name = "Queen Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "650",
                        Attack = "390",
                        Defense = "350",
                        Agility = "440",
                        Wisdom = "800"
                    }
                },
                new ChildMonster
                {
                    Id = 52,
                    Name = "Diamond Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1300",
                        MP = "500",
                        Attack = "500",
                        Defense = "740",
                        Agility = "380",
                        Wisdom = "700"
                    }
                },
                new ChildMonster
                {
                    Id = 53,
                    Name = "Shogum",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = true,
                    MaxStat = new Stats()
                    {
                        HP = "1260",
                        MP = "580",
                        Attack = "660",
                        Defense = "450",
                        Agility = "460",
                        Wisdom = "590"
                    }
                },
                new ChildMonster
                {
                    Id = 54,
                    Name = "King Cureslime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "490",
                        Attack = "350",
                        Defense = "570",
                        Agility = "420",
                        Wisdom = "660"
                    }
                },
                new ChildMonster
                {
                    Id = 55,
                    Name = "King Slick Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1430",
                        MP = "370",
                        Attack = "470",
                        Defense = "460",
                        Agility = "400",
                        Wisdom = "610"
                    }
                },
                new ChildMonster
                {
                    Id = 56,
                    Name = "Slime Snack",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1400",
                        MP = "380",
                        Attack = "500",
                        Defense = "630",
                        Agility = "430",
                        Wisdom = "430"
                    }
                },
                new ChildMonster
                {
                    Id = 57,
                    Name = "Goomulonimbus",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "430",
                        Attack = "590",
                        Defense = "260",
                        Agility = "610",
                        Wisdom = "450"
                    }
                },
                new ChildMonster
                {
                    Id = 58,
                    Name = "Metal King Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "890",
                        MP = "510",
                        Attack = "380",
                        Defense = "1200",
                        Agility = "1200",
                        Wisdom = "470"
                    }
                },
                new ChildMonster
                {
                    Id = 59,
                    Name = "Gem Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "280",
                        MP = "750",
                        Attack = "430",
                        Defense = "1200",
                        Agility = "850",
                        Wisdom = "1030"
                    }
                },
                new ChildMonster {
                    Id = 60,
                    Name = "Slionheart",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = true,
                    MaxStat = new Stats()
                    {
                        HP = "1270",
                        MP = "420",
                        Attack = "630",
                        Defense = "590",
                        Agility = "520",
                        Wisdom = "510"
                    }
                },
                new ChildMonster {
                    Id = 61,
                    Name = "Emperor Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1380",
                        MP = "390",
                        Attack = "580",
                        Defense = "470",
                        Agility = "420",
                        Wisdom = "520"
                    }
                },
                new ChildMonster {
                    Id = 62,
                    Name = "Superior Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "330",
                        Attack = "480",
                        Defense = "480",
                        Agility = "580",
                        Wisdom = "570"
                    }
                },
                new ChildMonster {
                    Id = 63,
                    Name = "Grandpa Slime",
                    Type = Models.Enum.MonsterType.SLIME,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1270",
                        MP = "450",
                        Attack = "500",
                        Defense = "630",
                        Agility = "480",
                        Wisdom = "780"
                    }
                },
                new ChildMonster {
                    Id = 64,
                    Name = "Nardragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "280",
                        Attack = "640",
                        Defense = "530",
                        Agility = "450",
                        Wisdom = "270"
                    }
                },
                new ChildMonster {
                    Id = 65,
                    Name = "Dragonthorn",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "340",
                        Attack = "570",
                        Defense = "610",
                        Agility = "530",
                        Wisdom = "310"
                    }
                },
                new ChildMonster {
                    Id = 66,
                    Name = "Komodo",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "310",
                        Attack = "640",
                        Defense = "480",
                        Agility = "560",
                        Wisdom = "270"
                    }
                },
                new ChildMonster {
                    Id = 67,
                    Name = "Small Fry",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1430",
                        MP = "490",
                        Attack = "540",
                        Defense = "350",
                        Agility = "470",
                        Wisdom = "320"
                    }
                },
                new ChildMonster {
                    Id = 68,
                    Name = "Airbagon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "290",
                        Attack = "590",
                        Defense = "670",
                        Agility = "390",
                        Wisdom = "340"
                    }
                },
                new ChildMonster {
                    Id = 69,
                    Name = "Vegandragora",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "570",
                        Attack = "630",
                        Defense = "350",
                        Agility = "450",
                        Wisdom = "380"
                    }
                },
                new ChildMonster {
                    Id = 70,
                    Name = "Damselfly",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1310",
                        MP = "430",
                        Attack = "460",
                        Defense = "210",
                        Agility = "800",
                        Wisdom = "500"
                    }
                },
                new ChildMonster {
                    Id = 71,
                    Name = "Pteranodon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1360",
                        MP = "340",
                        Attack = "580",
                        Defense = "350",
                        Agility = "610",
                        Wisdom = "390"
                    }
                },
                new ChildMonster {
                    Id = 72,
                    Name = "Killa Gila",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "430",
                        Attack = "610",
                        Defense = "430",
                        Agility = "420",
                        Wisdom = "500"
                    }
                },
                new ChildMonster {
                    Id = 73,
                    Name = "Armoured Wartoise",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "540",
                        Attack = "410",
                        Defense = "800",
                        Agility = "300",
                        Wisdom = "660"
                    }
                },
                new ChildMonster {
                    Id = 74,
                    Name = "Flython",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "310",
                        Attack = "510",
                        Defense = "360",
                        Agility = "680",
                        Wisdom = "450"
                    }
                },
                new ChildMonster {
                    Id = 75,
                    Name = "Croc-A-Bugle-Doo",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "610",
                        Attack = "580",
                        Defense = "270",
                        Agility = "460",
                        Wisdom = "380"
                    }
                },
                new ChildMonster {
                    Id = 76,
                    Name = "Briny Bronco",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1330",
                        MP = "360",
                        Attack = "630",
                        Defense = "470",
                        Agility = "510",
                        Wisdom = "470"
                    }
                },
                new ChildMonster {
                    Id = 77,
                    Name = "Ethereal Serpent",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "320",
                        Attack = "590",
                        Defense = "530",
                        Agility = "530",
                        Wisdom = "450"
                    }
                },
                new ChildMonster {
                    Id = 78,
                    Name = "Raptile",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1430",
                        MP = "330",
                        Attack = "460",
                        Defense = "350",
                        Agility = "620",
                        Wisdom = "340"
                    }
                },
                new ChildMonster {
                    Id = 79,
                    Name = "Drag Racer",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1330",
                        MP = "340",
                        Attack = "620",
                        Defense = "480",
                        Agility = "610",
                        Wisdom = "300"
                    }
                },
                new ChildMonster {
                    Id = 80,
                    Name = "Jargon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "280",
                        Attack = "650",
                        Defense = "590",
                        Agility = "430",
                        Wisdom = "310"
                    }
                },
                new ChildMonster {
                    Id = 81,
                    Name = "Spitzfire",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1330",
                        MP = "330",
                        Attack = "660",
                        Defense = "490",
                        Agility = "520",
                        Wisdom = "400"
                    }
                },
                new ChildMonster {
                    Id = 82,
                    Name = "Wyrtle",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1300",
                        MP = "370",
                        Attack = "580",
                        Defense = "670",
                        Agility = "400",
                        Wisdom = "700"
                    }
                },
                new ChildMonster {
                    Id = 83,
                    Name = "Drakularge",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "290",
                        Attack = "630",
                        Defense = "620",
                        Agility = "450",
                        Wisdom = "270"
                    }
                },
                new ChildMonster {
                    Id = 84,
                    Name = "Stabosaur",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "310",
                        Attack = "580",
                        Defense = "460",
                        Agility = "510",
                        Wisdom = "390"
                    }
                },
                new ChildMonster {
                    Id = 85,
                    Name = "Tortoceratops",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "370",
                        Attack = "560",
                        Defense = "690",
                        Agility = "450",
                        Wisdom = "420"
                    }
                },
                new ChildMonster {
                    Id = 86,
                    Name = "Cauldragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "340",
                        Attack = "690",
                        Defense = "370",
                        Agility = "460",
                        Wisdom = "410"
                    }
                },
                new ChildMonster {
                    Id = 87,
                    Name = "Green Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1340",
                        MP = "280",
                        Attack = "630",
                        Defense = "540",
                        Agility = "510",
                        Wisdom = "440"
                    }
                },
                new ChildMonster {
                    Id = 88,
                    Name = "Gasbagon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1400",
                        MP = "300",
                        Attack = "590",
                        Defense = "590",
                        Agility = "410",
                        Wisdom = "410"
                    }
                },
                new ChildMonster {
                    Id = 89,
                    Name = "Lumbering Lizard",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1410",
                        MP = "310",
                        Attack = "570",
                        Defense = "610",
                        Agility = "385",
                        Wisdom = "430"
                    }
                },
                new ChildMonster {
                    Id = 90,
                    Name = "Mandrake Major",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "330",
                        Attack = "570",
                        Defense = "510",
                        Agility = "470",
                        Wisdom = "580"
                    }
                },
                new ChildMonster {
                    Id = 91,
                    Name = "Axesaurus",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1420",
                        MP = "330",
                        Attack = "560",
                        Defense = "620",
                        Agility = "420",
                        Wisdom = "310"
                    }
                },
                new ChildMonster {
                    Id = 92,
                    Name = "Great Argon Lizard",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1390",
                        MP = "350",
                        Attack = "650",
                        Defense = "600",
                        Agility = "420",
                        Wisdom = "250"
                    }
                },
                new ChildMonster {
                    Id = 93,
                    Name = "Boreal Serpent",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1330",
                        MP = "290",
                        Attack = "520",
                        Defense = "600",
                        Agility = "490",
                        Wisdom = "670"
                    }
                },
                new ChildMonster {
                    Id = 94,
                    Name = "Tundragster",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1420",
                        MP = "330",
                        Attack = "600",
                        Defense = "460",
                        Agility = "490",
                        Wisdom = "250"
                    }
                },
                new ChildMonster {
                    Id = 95,
                    Name = "Saltwater Stallion",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "600",
                        Attack = "490",
                        Defense = "400",
                        Agility = "550",
                        Wisdom = "420"
                    }
                },
                new ChildMonster {
                    Id = 96,
                    Name = "Dragon Rider",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1370",
                        MP = "310",
                        Attack = "570",
                        Defense = "470",
                        Agility = "530",
                        Wisdom = "440"
                    }
                },
                new ChildMonster {
                    Id = 97,
                    Name = "Abyss Diver",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 98,
                    Name = "Metal Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 99,
                    Name = "Wyvern",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 100,
                    Name = "Chihuawyrm",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 101,
                    Name = "Wyrtoise",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 102,
                    Name = "Liege Lizard",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 103,
                    Name = "Flapdragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Titan,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 104,
                    Name = "Crowgre",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Titan,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 105,
                    Name = "Tyrannoceratops",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 106,
                    Name = "Noble Gasbagon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 107,
                    Name = "Bobonga",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 108,
                    Name = "Heligator",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 109,
                    Name = "Drakulard",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 110,
                    Name = "Great Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 111,
                    Name = "Mandrake Marshal",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 112,
                    Name = "Dread Dragooner",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = true,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 113,
                    Name = "Hacksaurus",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 114,
                    Name = "Avarith",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 115,
                    Name = "Black Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 116,
                    Name = "Orochi",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 117,
                    Name = "Iron Tortoise",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 118,
                    Name = "Rashaverak",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 119,
                    Name = "Royal Reptile",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 120,
                    Name = "King Hydra",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Titan,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 121,
                    Name = "Clawvus",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 122,
                    Name = "Infernal Serpent",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 123,
                    Name = "Silver Serpent",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 124,
                    Name = "Dread Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 125,
                    Name = "Serpent Of The Scales",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 126,
                    Name = "Mechan-O'-Wyrm",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 127,
                    Name = "The Dragonlord",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 128,
                    Name = "Greygnarl",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 129,
                    Name = "Wyrmhole Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Titan,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1250",
                        MP = "390",
                        Attack = "580",
                        Defense = "490",
                        Agility = "580",
                        Wisdom = "700"
                    }
                },
                new ChildMonster {
                    Id = 130,
                    Name = "Abyssal Dragon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 131,
                    Name = "Barbarus",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 132,
                    Name = "True Dragonlord",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Commander,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 133,
                    Name = "Xenlon",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 134,
                    Name = "Lord Of The Dragovians",
                    Type = Models.Enum.MonsterType.DRAGON,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 135,
                    Name = "Stark Raven",
                    Type = Models.Enum.MonsterType.NATURE,
                    TacticalType = Models.Enum.TacticalType.Genius,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "0",
                        MP = "0",
                        Attack = "0",
                        Defense = "0",
                        Agility = "0",
                        Wisdom = "0"
                    }
                },
                new ChildMonster {
                    Id = 394,
                    Name = "Gryphon",
                    Type = Models.Enum.MonsterType.DEMON,
                    TacticalType = Models.Enum.TacticalType.Trooper,
                    IsSmallTacticalTrooper = false,
                    MaxStat = new Stats()
                    {
                        HP = "1350",
                        MP = "470",
                        Attack = "600",
                        Defense = "490",
                        Agility = "460",
                        Wisdom = "420"
                    }
                },
            ];
            MonsterBonus = new MonsterTypeBonus()
            {
                Slime =
                [
                    "HP",
                    "Agility",
                    "Wisdom"
                ],
                Dragon =
                [
                    "HP",
                    "MP",
                    "Attack"
                ],
                Nature =
                [
                    "Defense",
                    "Agility",
                    "Wisdom"
                ],
                Beast =
                [
                    "MP",
                    "Defense",
                    "Agility"
                ],
                Material =
                [
                    "Attack",
                    "Defense",
                    "Wisdom"
                ],
                Demon =
                [
                    "MP",
                    "Attack",
                    "Defense"
                ],
                Undead =
                [
                    "HP",
                    "MP",
                    "Agility"
                ],
                Boss =
                [
                    "HP",
                    "Attack",
                    "Wisdom"
                ]
            };
        }
    }
}
