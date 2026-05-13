using DQM.Api.Models;

namespace DQM.Api.Business.Repository
{
    public interface IDWM2Repository
    {
        DWM2Monster? GetMonsterByName(string name);
        List<DWM2Monster> GetAllMonsters();
        List<BreedingPair> GetUsedIn(string monsterName);
        List<BreedingPair> GetBreeds(string monsterName);
    }
}
