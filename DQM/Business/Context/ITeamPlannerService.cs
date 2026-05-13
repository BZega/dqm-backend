using DQM.Api.Models.TeamPlanner;

namespace DQM.Api.Business.Context
{
    public interface ITeamPlannerService
    {
        TeamPlannerResponse PlanTeam(TeamPlannerRequest request);
        BreedingGuideResponse PlanBreedingGuide(BreedingGuideRequest request);
    }
}
