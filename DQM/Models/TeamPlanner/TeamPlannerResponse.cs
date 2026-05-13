namespace DQM.Api.Models.TeamPlanner
{
    public class TeamPlannerResponse
    {
        public string Mode { get; set; } = string.Empty;
        public string OptimizeFor { get; set; } = string.Empty;
        public int TotalSteps { get; set; }
        public List<string> UniqueRequiredMonsters { get; set; } = [];
        public List<PlannedTarget> Targets { get; set; } = [];
        public List<string> SharedIntermediates { get; set; } = [];
        public List<string> Warnings { get; set; } = [];
    }

    public class PlannedTarget
    {
        public string TargetMonster { get; set; } = string.Empty;
        public List<BreedingPair> Steps { get; set; } = [];
    }
}
