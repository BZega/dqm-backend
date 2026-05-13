using DQM.Api.Models;

namespace DQM.Api.Business.Repository
{
    public class DWM2Repository : IDWM2Repository
    {
        private readonly DWM2DataStore _dataStore;

        public DWM2Repository(DWM2DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public DWM2Monster? GetMonsterByName(string name)
        {
            return _dataStore.Monsters
                .FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public List<DWM2Monster> GetAllMonsters()
        {
            return _dataStore.Monsters;
        }

        public List<BreedingPair> GetUsedIn(string monsterName)
        {
            var monster = GetMonsterByName(monsterName);
            return monster?.UsedIn ?? [];
        }

        public List<BreedingPair> GetBreeds(string monsterName)
        {
            var monster = GetMonsterByName(monsterName);
            return monster?.Breeds ?? [];
        }
    }
}
