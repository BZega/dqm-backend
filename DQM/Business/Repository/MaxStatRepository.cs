using DQM.Api.Models;

namespace DQM.Api.Business.Repository
{
    public class MaxStatRepository : IMaxStatRepository
    {
        private readonly MonsterDataStore _dataStore;

        public MaxStatRepository(MonsterDataStore monsterDataStore)
        {
            _dataStore = monsterDataStore;
        }
        public async Task<ChildMonster> GetMonsterMaxStatById(int id)
        {
            var result = _dataStore.Monster.FirstOrDefault(x => x.Id == id);
            ChildMonster monster = new ChildMonster();
            if (result == null)
            {
                return monster;
            }
            return result;
        }

        public async Task<List<ChildMonster>> GetAllMonsters()
        {
            try
            {
                var result = _dataStore.Monster;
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

        public async Task<ChildMonster> GetMonsterMaxStatByName(string name)
        {
            try
            {
                var result = _dataStore.Monster.FirstOrDefault(x => x.Name == name);
                if (result == null)
                {
                    ChildMonster monster = new ChildMonster() { Name = name };
                    return monster;
                }
                return result;
            }
            catch (Exception)
            { 
                throw;
            }
            
        }
    }
}
