using DQM.Api.Models;

namespace DQM.Api.Business.Context
{
    public interface IDWM2Context
    {
        List<string> GetAllMonsterNames();
        DWM2Monster? GetMonsterByName(string name);
        List<string> GetFinalBreeding(string name);
        List<string> GetDirectBreeding(string name);
        List<BreedingPair>? GetBreedingPath(string startMonster, string targetMonster);
        List<BreedingPair>? GetDirectBreedingPath(string startMonster, string targetMonster);
        List<BreedingPair> GetBreedingSources(string name);
    }
}
