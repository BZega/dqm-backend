using DQM.Api.Models.Enum;

namespace DQM.Api.Models
{
    public class Parent
    {
        public List<MonsterType> Parents { get; set; }
        public List<MonsterType> GrandParents { get; set; }
        public List<int> ParentLevels { get; set; } = new List<int>() { 1, 1};
    }
}
