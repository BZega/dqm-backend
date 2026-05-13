namespace DQM.Api.Models
{
    public class DWM2Skills
    {
        public string Name { get; set; }
        public Requirement Requirement { get; set; }
        public List<string> Monsters { get; set; }
        public List<string>? UpgradePath { get; set; }
        public CombineFrom? CombineFrom { get; set; }
        public CombineTo? CombineTo { get; set; }
    }

    public class Requirement
    {
        public int Level { get; set; }
        public int HP { get; set; }
        public int MP { get; set; }
        public int Atk { get; set; }
        public int Def { get; set; }
        public int Agl { get; set; }
        public int Int { get; set; }
    }

    public class CombineFrom
    {
        public List<string> ComboSkillNames { get; set; }
    }

    public class CombineTo
    {
        public List<string> ComboSkillNames { get; set; }
    }
}
