using DQM.Api.Models.Enum;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace DQM.Api.Models
{
    public class DWM2Monster
    {
        public string Name { get; set; }
        public MonsterType Type { get; set; }
        public List<BreedingPair> Breeds { get; set; }
        public List<BreedingPair> UsedIn { get; set; }
        public List<BreedingPair> DirectUsedIn { get; set; }
        public List<string> Skills { get; set; }
    }

    public class BreedingPair
    {
        public string BaseMonster { get; set; }
        public string MateMonster { get; set; }
        public string OffspringMonster { get; set; }
    } 
}
