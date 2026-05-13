using DQM.Api.Business.Context;
using DQM.Api.Models;
using DQM.Api.Models.Enum;
using Microsoft.AspNetCore.Mvc;

namespace DQM.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MonsterController : ControllerBase
    {
        private readonly IMaxStatContext _maxStatContext;

        public MonsterController(IMaxStatContext maxStatContext) 
        {
            _maxStatContext = maxStatContext;
        }

        [HttpGet]
        [Route("get-by-id")]
        public async Task<ActionResult<ChildMonster>> GetMonsterMaxStatById(int id)
        {
            var result = await _maxStatContext.GetMonsterMaxStatById(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("get-all-monsters")]
        public async Task<ActionResult<List<ChildMonster>>> GetAllMonsters()
        {
            try
            {
                var result = await _maxStatContext.GetAllMonsters();
                if (result == null)
                {
                    return BadRequest(result);
                }
                return result;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("get-by-name/{name}")] 
        public async Task<ActionResult<ChildMonster>> GetMonsterMaxStatByName(string name, MonsterType parent1, MonsterType parent2, int parent1Level, int parent2Level, 
                                                                              MonsterType gparent1, MonsterType gparent2, MonsterType gparent3, MonsterType gparent4, 
                                                                              int size, string talent1, string talent2, string talent3, string sparkling)
        {
            Parent parent = new Parent()
            {
                Parents = new List<MonsterType> { parent1, parent2 },
                GrandParents = new List<MonsterType>(),
                ParentLevels = new List<int>{ parent1Level, parent2Level }
            };
            if (gparent1 != MonsterType.None)
            {
                parent.GrandParents.Add(gparent1);
            }
            if (gparent2 != MonsterType.None)
            {
                parent.GrandParents.Add(gparent2);
            }
            if (gparent3 != MonsterType.None)
            {
                parent.GrandParents.Add(gparent3);
            }
            if (gparent4 != MonsterType.None)
            {
                parent.GrandParents.Add(gparent4);
            }
            if (( parent.GrandParents.Count > 4) || parent.Parents.Count > 2 || size < 1 || size > 100 || parent1Level < 10 || parent1Level > 100 || parent2Level < 10 || parent2Level > 100)
            {
                return BadRequest();
            }
            var result = await _maxStatContext.GetMonsterMaxStatByName(name, parent, size, talent1);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("monster-type-bonus")]
        public async Task<ActionResult<MonsterTypeBonus>> GetMonsterTypeBonus()
        {
            var fake = await _maxStatContext.GetAllMonsters();
            MonsterTypeBonus result = new MonsterTypeBonus()
            {
                Slime =
                [
                    "HP",
                    "Agility",
                    "Wisdom"
                ],
                Dragon =
                [
                    "HP",
                    "MP",
                    "Attack"
                ],
                Nature =
                [
                    "Defense",
                    "Agility",
                    "Wisdom"
                ],
                Beast =
                [
                    "MP",
                    "Defense",
                    "Agility"
                ],
                Material =
                [
                    "Attack",
                    "Defense",
                    "Wisdom"
                ],
                Demon =
                [
                    "MP",
                    "Attack",
                    "Defense"
                ],
                Undead =
                [
                    "HP",
                    "MP",
                    "Agility"
                ],
                Boss =
                [
                    "HP",
                    "Attack",
                    "Wisdom"
                ]
            };
            return Ok(result);
        }
    }
}
