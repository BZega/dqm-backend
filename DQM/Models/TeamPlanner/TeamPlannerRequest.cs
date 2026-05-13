namespace DQM.Api.Models.TeamPlanner
{
    public class TeamPlannerRequest
    {
        public List<string> StartingMonsters { get; set; } = [];
        public List<string> TargetMonsters { get; set; } = [];
        public PlannerMode Mode { get; set; } = PlannerMode.TypeAware;
        public int MaxPathsPerTarget { get; set; } = 5;
        public OptimizeFor OptimizeFor { get; set; } = OptimizeFor.FewestSteps;
    }

    public enum PlannerMode
    {
        TypeAware,
        Direct
    }

    public enum OptimizeFor
    {
        FewestSteps,
        FewestUniqueMonsters,
        SharedIntermediates
    }
}
