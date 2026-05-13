using DQM.Api.Models.Enum;

namespace DQM.Api.Models
{
    public class ChildMonster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public MonsterType Type { get; set; }
        public TacticalType TacticalType { get; set; }
        public bool IsSmallTacticalTrooper { get; set; }
        public Stats MaxStat { get; set; }
    }
}
