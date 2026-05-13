using Microsoft.AspNetCore.Mvc;
using DQM.Api.Business.Context;
using DQM.Api.Models.TeamPlanner;

namespace DQM.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TeamPlannerController : ControllerBase
    {
        private readonly ITeamPlannerService _planner;

        public TeamPlannerController(ITeamPlannerService planner)
        {
            _planner = planner;
        }

        [HttpPost("team")]
        public ActionResult<TeamPlannerResponse> PlanTeam([FromBody] TeamPlannerRequest request)
        {
            if (request.StartingMonsters.Count == 0)
                return BadRequest("At least one starting monster is required.");

            if (request.TargetMonsters.Count == 0)
                return BadRequest("At least one target monster is required.");

            if (request.MaxPathsPerTarget < 1)
                request.MaxPathsPerTarget = 5;

            var result = _planner.PlanTeam(request);
            return Ok(result);
        }

        [HttpPost("guide")]
        public ActionResult<BreedingGuideResponse> PlanBreedingGuide([FromBody] BreedingGuideRequest request)
        {
            if (request.TargetMonsters.Count == 0)
                return BadRequest("At least one target monster is required.");

            if (request.TargetMonsters.Count > 3)
                return BadRequest("Maximum of 3 target monsters allowed.");

            var result = _planner.PlanBreedingGuide(request);
            return Ok(result);
        }
    }
}
