using DQM.Api.Business.Repository;
using DQM.Api.Models;
using DQM.Api.Models.Enum;

namespace DQM.Api.Business.Context
{
    public class MaxStatContext : IMaxStatContext
    {
        private readonly IMaxStatRepository _maxStatRepository;

        public MaxStatContext(IMaxStatRepository maxStatRepository)
        {
            _maxStatRepository = maxStatRepository;
        }

        public async Task<ChildMonster> GetMonsterMaxStatById(int id)
        {
            var result = await _maxStatRepository.GetMonsterMaxStatById(id);
            return result;
        }

        public async Task<List<ChildMonster>> GetAllMonsters()
        {
            try
            {
                var result = await _maxStatRepository.GetAllMonsters();
                if (result == null)
                {
                    return null;
                }
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ChildMonster> GetMonsterMaxStatByName(string name, Parent parent, int size, string talent)
        {
            var result = await _maxStatRepository.GetMonsterMaxStatByName(name);
            double baseHP = double.Parse(result.MaxStat.HP);
            double baseMP = double.Parse(result.MaxStat.MP);
            double baseAttack = double.Parse(result.MaxStat.Attack);
            double baseDefense = double.Parse(result.MaxStat.Defense);
            double baseAgility = double.Parse(result.MaxStat.Agility);
            double baseWisdom = double.Parse(result.MaxStat.Wisdom);
            double HP = 0;
            double MP = 0;
            double Attack = 0;
            double Defense = 0;
            double Agility = 0;
            double Wisdom = 0;
            var parentLevel = 0;
            foreach (var level in parent.ParentLevels)
            {
                parentLevel = parentLevel + level;
            }
            if (size > 50)
            {
                switch (result.TacticalType)
                {
                    case TacticalType.None:
                        HP = (int)(baseHP * 0.5);
                        MP = (int)(baseMP * 0.5);
                        Attack = (int)(baseAttack * 0.1);
                        Defense = (int)(baseDefense * 0.1);
                        Agility = (int)(baseAgility * 0.1);
                        Wisdom = (int)(baseWisdom * 0.1);
                        break;
                    case TacticalType.Trooper:
                        HP = ((baseHP * 0.5) + (-baseHP * 1.5 * 0.1));
                        MP = ((baseMP * 0.5) + (-baseMP * 1.5 * 0.1));
                        Attack = ((baseAttack * 0.1) + (-baseAttack * 1.1 * 0.1));
                        Defense = ((baseDefense * 0.1) + (-baseDefense * 1.1 * 0.1));
                        Agility = ((baseAgility * 0.1) + (-baseAgility * 1.1 * 0.1));
                        Wisdom = ((baseWisdom * 0.1) + (-baseWisdom * 1.1 * 0.1));
                        break;
                    case TacticalType.Commander:
                    case TacticalType.Genius:
                        HP = ((baseHP * 0.5) + (-baseHP * 1.5 * 0.2));
                        MP = ((baseMP * 0.5) + (-baseMP * 1.5 * 0.2));
                        Attack = ((baseAttack * 0.1) + (-baseAttack * 1.1 * 0.2));
                        Defense = ((baseDefense * 0.1) + (-baseDefense * 1.1 * 0.2));
                        Agility = ((baseAgility * 0.1) + (-baseAgility * 1.1 * 0.2));
                        Wisdom = ((baseWisdom * 0.1) + (-baseWisdom * 1.1 * 0.2));
                        break;
                    case TacticalType.Titan:
                        HP = ((baseHP * 0.5) + (-baseHP * 1.5 * 0.3));
                        MP = ((baseMP * 0.5) + (-baseMP * 1.5 * 0.3));
                        Attack = ((baseAttack * 0.1) + (-baseAttack * 1.1 * 0.3));
                        Defense = ((baseDefense * 0.1) + (-baseDefense * 1.1 * 0.3));
                        Agility = ((baseAgility * 0.1) + (-baseAgility * 1.1 * 0.3));
                        Wisdom = ((baseWisdom * 0.1) + (-baseWisdom * 1.1 * 0.3));
                        break;
                }
            } 
            else if (size < 51 && result.IsSmallTacticalTrooper)
            {
                HP = (-baseHP * 0.1);
                MP = (-baseMP * 0.1);
                Attack = (-baseAttack * 0.1);
                Defense = (-baseDefense * 0.1);
                Agility = (-baseAgility  * 0.1);
                Wisdom = (-baseWisdom * 0.1);
            }

            double bonusHP = 0;
            double bonusMP = 0;
            double bonusAttack = 0;
            double bonusDefense = 0;
            double bonusAgility = 0;
            double bonusWisdom = 0;
            if ((parent.GrandParents.Count > 1 && parent.GrandParents.Count < 3) || (parent.GrandParents.Count == 4))
            {
                foreach (var grandparent in parent.GrandParents)
                {
                    switch (grandparent)
                    {
                        case MonsterType.SLIME:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0001);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0001);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0001);
                            break;
                        case MonsterType.DRAGON:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0001);
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0001);
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0001);
                            break;
                        case MonsterType.NATURE:
                            bonusDefense = bonusDefense + ((baseDefense +Defense) * parentLevel * .0001);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0001);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0001);
                            break;
                        case MonsterType.BEAST:
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0001);
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0001);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0001);
                            break;
                        case MonsterType.MATERIAL:
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0001);
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0001);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0001);
                            break;
                        case MonsterType.DEMON:
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0001);
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0001);
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0001);
                            break;
                        case MonsterType.UNDEAD:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0001);
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0001);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0001);
                            break;
                        case MonsterType.BOSS:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0001);
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0001);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0001);
                            break;
                    }
                }
                if (parent.GrandParents.Count == 4)
                {
                    if (parent.GrandParents[0] != parent.GrandParents[1] && parent.GrandParents[0] != parent.GrandParents[2] && parent.GrandParents[0] != parent.GrandParents[3] &&
                        parent.GrandParents[1] != parent.GrandParents[2] && parent.GrandParents[1] != parent.GrandParents[3] && parent.GrandParents[2] != parent.GrandParents[3])
                    {
                        bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0002);
                        bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0002);
                        bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0002);
                        bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0002);
                        bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0002);
                        bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0002);
                    }
                }
            }
            if (parent.Parents.Count > 1 && !(parent.Parents[0] == MonsterType.None || parent.Parents[1] == MonsterType.None))
            {
                foreach (var parentType in parent.Parents)
                {
                    switch (parentType)
                    {
                        case MonsterType.SLIME:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0002);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0002);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0002);
                            break;
                        case MonsterType.DRAGON:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0002);
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0002);
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0002);
                            break;
                        case MonsterType.NATURE:
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0002);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0002);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0002);
                            break;
                        case MonsterType.BEAST:
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0002);
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0002);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0002);
                            break;
                        case MonsterType.MATERIAL:
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0002);
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0002);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0002);
                            break;
                        case MonsterType.DEMON:
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0002);
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0002);
                            bonusDefense = bonusDefense + ((baseDefense + Defense) * parentLevel * .0002);
                            break;
                        case MonsterType.UNDEAD:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0002);
                            bonusMP = bonusMP + ((baseMP + MP) * parentLevel * .0002);
                            bonusAgility = bonusAgility + ((baseAgility + Agility) * parentLevel * .0002);
                            break;
                        case MonsterType.BOSS:
                            bonusHP = bonusHP + ((baseHP + HP) * parentLevel * .0002);
                            bonusAttack = bonusAttack + ((baseAttack + Attack) * parentLevel * .0002);
                            bonusWisdom = bonusWisdom + ((baseWisdom + Wisdom) * parentLevel * .0002);
                            break;
                    }
                }
            }
            bonusDefense = bonusDefense + size - 50;
            bonusAgility = bonusAgility + ((size - 50) * -1);

            ChildMonster monster = new ChildMonster()
            {
                Id = result.Id,
                Name = name,
                Type = result.Type,
                TacticalType = result.TacticalType,
                IsSmallTacticalTrooper = result.IsSmallTacticalTrooper,
                MaxStat = new Stats
                {
                    HP = ((int)(baseHP + HP + bonusHP)).ToString(),
                    MP = ((int)(baseMP + MP + bonusMP)).ToString(),
                    Attack = ((int)(baseAttack + Attack + bonusAttack)).ToString(),
                    Defense = ((int)(baseDefense + Defense + bonusDefense)).ToString(),
                    Agility = ((int)(baseAgility + Agility + bonusAgility)).ToString(),
                    Wisdom = ((int)(baseWisdom + Wisdom + bonusWisdom)).ToString(),
                    Size = size
                }
            };
            return monster;
        }
    }
}