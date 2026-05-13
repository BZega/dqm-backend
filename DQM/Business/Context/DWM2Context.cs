using DQM.Api.Business.Repository;
using DQM.Api.Models;
using DQM.Api.Models.Enum;

namespace DQM.Api.Business.Context
{
    public class DWM2Context : IDWM2Context
    {
        private readonly IDWM2Repository _repository;
        private static readonly HashSet<string> _typeNames = System.Enum.GetNames<MonsterType>().ToHashSet();

        public DWM2Context(IDWM2Repository repository)
        {
            _repository = repository;
        }

        public DWM2Monster? GetMonsterByName(string name)
        {
            return _repository.GetMonsterByName(name);
        }

        public List<string> GetAllMonsterNames()
        {
            return _repository.GetAllMonsters().Select(m => m.Name).OrderBy(n => n).ToList();
        }

        public List<string> GetFinalBreeding(string name)
        {
            var results = new HashSet<string>();
            FindFinalBreedings(name, results, []);
            return results.ToList();
        }

        private void FindFinalBreedings(string monsterName, HashSet<string> results, HashSet<string> visited)
        {
            if (!visited.Add(monsterName))
                return;

            var monster = _repository.GetMonsterByName(monsterName);
            var typeName = monster?.Type.ToString();

            var usedIn = _repository.GetAllMonsters()
                .SelectMany(m => m.Breeds)
                .Where(b => (b.BaseMonster.Equals(monsterName, StringComparison.OrdinalIgnoreCase)
                          || b.MateMonster.Equals(monsterName, StringComparison.OrdinalIgnoreCase))
                    && !b.OffspringMonster.Equals(monsterName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (usedIn.Count == 0)
            {
                results.Add(monsterName);
                return;
            }

            foreach (var pair in usedIn)
            {
                FindFinalBreedings(pair.OffspringMonster, results, visited);
            }
        }

        public List<string> GetDirectBreeding(string name)
        {
            var results = new HashSet<string>();
            FindDirectBreedings(name, results, []);
            return results.ToList();
        }

        private void FindDirectBreedings(string monsterName, HashSet<string> results, HashSet<string> visited)
        {
            if (!visited.Add(monsterName))
                return;

            var monster = _repository.GetMonsterByName(monsterName);
            if (monster == null)
                return;

            var usedIn = monster.DirectUsedIn
                .Where(b => !b.OffspringMonster.Equals(monsterName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (usedIn.Count == 0)
            {
                results.Add(monsterName);
                return;
            }

            foreach (var pair in usedIn)
            {
                FindDirectBreedings(pair.OffspringMonster, results, visited);
            }
        }

        public List<BreedingPair>? GetDirectBreedingPath(string startMonster, string targetMonster)
        {
            if (_repository.GetMonsterByName(startMonster) == null || _repository.GetMonsterByName(targetMonster) == null)
                return null;

            if (startMonster.Equals(targetMonster, StringComparison.OrdinalIgnoreCase))
                return [];

            var queue = new Queue<(string monster, List<BreedingPair> path)>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { startMonster };

            queue.Enqueue((startMonster, []));

            while (queue.Count > 0)
            {
                var (current, path) = queue.Dequeue();

                var currentMonster = _repository.GetMonsterByName(current);
                if (currentMonster == null)
                    continue;

                var reachable = currentMonster.DirectUsedIn
                    .Where(b => !b.OffspringMonster.Equals(current, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                foreach (var breed in reachable)
                {
                    var offspring = breed.OffspringMonster;

                    if (!visited.Add(offspring))
                        continue;

                    var newPath = new List<BreedingPair>(path) { breed };

                    if (offspring.Equals(targetMonster, StringComparison.OrdinalIgnoreCase))
                        return newPath;

                    queue.Enqueue((offspring, newPath));
                }
            }

            return null;
        }

        public List<BreedingPair> GetBreedingSources(string name)
        {
            var monster = _repository.GetMonsterByName(name);
            if (monster == null)
                return [];

            var breeds = monster.Breeds;
            if (breeds.Count == 0)
                return [];

            var specificBreeds = breeds
                .Where(b => !_typeNames.Contains(b.BaseMonster) && !_typeNames.Contains(b.MateMonster))
                .ToList();

            // If there are specific (non-family) breeds, return only those
            if (specificBreeds.Count > 0)
                return specificBreeds;

            // All breeds use family types — expand to concrete monsters
            var results = new List<BreedingPair>();

            foreach (var breed in breeds)
            {
                var baseMonsters = _typeNames.Contains(breed.BaseMonster)
                    ? _repository.GetAllMonsters()
                        .Where(m => m.Type.ToString() == breed.BaseMonster)
                        .Select(m => m.Name)
                        .ToList()
                    : [breed.BaseMonster];

                var mateMonsters = _typeNames.Contains(breed.MateMonster)
                    ? _repository.GetAllMonsters()
                        .Where(m => m.Type.ToString() == breed.MateMonster)
                        .Select(m => m.Name)
                        .ToList()
                    : [breed.MateMonster];

                foreach (var baseMon in baseMonsters)
                {
                    foreach (var mateMon in mateMonsters)
                    {
                        // Skip self-breeding pairs that match the offspring
                        if (baseMon.Equals(name, StringComparison.OrdinalIgnoreCase)
                            && mateMon.Equals(name, StringComparison.OrdinalIgnoreCase))
                            continue;

                        results.Add(new BreedingPair
                        {
                            BaseMonster = baseMon,
                            MateMonster = mateMon,
                            OffspringMonster = breed.OffspringMonster
                        });
                    }
                }
            }

            return results;
        }

        public List<BreedingPair>? GetBreedingPath(string startMonster, string targetMonster)
        {
            if (_repository.GetMonsterByName(startMonster) == null || _repository.GetMonsterByName(targetMonster) == null)
                return null;

            if (startMonster.Equals(targetMonster, StringComparison.OrdinalIgnoreCase))
                return [];

            // BFS: find shortest breeding path from startMonster to targetMonster
            // At each step, the current monster can be used as Base or Mate in any breed
            // to produce an Offspring, which becomes the next node in the path.
            var allBreeds = _repository.GetAllMonsters()
                .SelectMany(m => m.Breeds)
                .ToList();

            var queue = new Queue<(string monster, List<BreedingPair> path)>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { startMonster };

            queue.Enqueue((startMonster, []));

            while (queue.Count > 0)
            {
                var (current, path) = queue.Dequeue();

                var currentMonster = _repository.GetMonsterByName(current);
                var currentType = currentMonster?.Type.ToString();

                var reachable = allBreeds
                    .Where(b =>
                        b.BaseMonster.Equals(current, StringComparison.OrdinalIgnoreCase)
                        || b.MateMonster.Equals(current, StringComparison.OrdinalIgnoreCase)
                        || (currentType != null && b.BaseMonster == currentType)
                        || (currentType != null && b.MateMonster == currentType))
                    .ToList();

                foreach (var breed in reachable)
                {
                    var offspring = breed.OffspringMonster;

                    if (!visited.Add(offspring))
                        continue;

                    // Substitute type names with the actual current monster name
                    var resolvedBreed = new BreedingPair
                    {
                        BaseMonster = (_typeNames.Contains(breed.BaseMonster) && breed.BaseMonster == currentType)
                            ? current : breed.BaseMonster,
                        MateMonster = (_typeNames.Contains(breed.MateMonster) && breed.MateMonster == currentType)
                            ? current : breed.MateMonster,
                        OffspringMonster = offspring
                    };

                    var newPath = new List<BreedingPair>(path) { resolvedBreed };

                    if (offspring.Equals(targetMonster, StringComparison.OrdinalIgnoreCase))
                        return newPath;

                    queue.Enqueue((offspring, newPath));
                }
            }

            return null;
        }
    }
}
