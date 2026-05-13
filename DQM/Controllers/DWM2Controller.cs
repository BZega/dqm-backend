using Microsoft.AspNetCore.Mvc;
using DQM.Api.Business.Context;
using DQM.Api.Models;

namespace DQM.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DWM2Controller : ControllerBase
    {
        private readonly IDWM2Context _context;

        public DWM2Controller(IDWM2Context context)
        {
            _context = context;
        }

        [HttpGet("monsters")]
        public ActionResult<List<string>> GetAllMonsters()
        {
            var names = _context.GetAllMonsterNames();
            return Ok(names);
        }

        [HttpGet("monster/{name}")]
        public ActionResult<DWM2Monster> GetMonsterByName(string name)
        {
            var monster = _context.GetMonsterByName(name);

            if (monster == null)
                return NotFound($"Monster '{name}' not found.");

            return Ok(monster);
        }

        [HttpGet("finalbreeding/{name}")]
        public ActionResult<List<string>> GetFinalBreeding(string name)
        {
            var monster = _context.GetMonsterByName(name);

            if (monster == null)
                return NotFound($"Monster '{name}' not found.");

            var results = _context.GetFinalBreeding(name);
            return Ok(results);
        }

        [HttpGet("directbreeding/{name}")]
        public ActionResult<List<string>> GetDirectBreeding(string name)
        {
            var monster = _context.GetMonsterByName(name);

            if (monster == null)
                return NotFound($"Monster '{name}' not found.");

            var results = _context.GetDirectBreeding(name);
            return Ok(results);
        }

        [HttpGet("breedingsources/{name}")]
        public ActionResult<List<BreedingPair>> GetBreedingSources(string name)
        {
            var monster = _context.GetMonsterByName(name);

            if (monster == null)
                return NotFound($"Monster '{name}' not found.");

            var results = _context.GetBreedingSources(name);
            return Ok(results);
        }

        [HttpGet("directbreedingpath/{startMonster}/{targetMonster}")]
        public ActionResult<List<BreedingPair>> GetDirectBreedingPath(string startMonster, string targetMonster)
        {
            var path = _context.GetDirectBreedingPath(startMonster, targetMonster);

            if (path == null)
                return NotFound($"No direct breeding path found from '{startMonster}' to '{targetMonster}'.");

            return Ok(path);
        }

        [HttpGet("breedingpath/{startMonster}/{targetMonster}")]
        public ActionResult<List<BreedingPair>> GetBreedingPath(string startMonster, string targetMonster)
        {
            var path = _context.GetBreedingPath(startMonster, targetMonster);

            if (path == null)
                return NotFound($"No breeding path found from '{startMonster}' to '{targetMonster}'.");

            return Ok(path);
        }
    }
}