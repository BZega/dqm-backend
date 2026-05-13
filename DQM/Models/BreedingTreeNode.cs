namespace DQM.Api.Models
{
    public class BreedingTreeNode
    {
        public string MonsterName { get; set; }
        public bool IsType { get; set; }
        public List<BreedingOptionNode>? BreedingOptions { get; set; }
    }

    public class BreedingOptionNode
    {
        public BreedingTreeNode Base { get; set; }
        public BreedingTreeNode Mate { get; set; }
    }
}
