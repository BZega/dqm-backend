namespace DQM.Api.Models.TeamPlanner
{
    /// <summary>
    /// Tracks monster quantities during breeding plan execution.
    /// Monsters are consumed when used as breeding ingredients and
    /// added when produced as offspring. Family types are not inventory
    /// items — they must resolve to concrete monsters.
    /// </summary>
    public class BreedingInventory
    {
        private readonly Dictionary<string, int> _counts = new(StringComparer.OrdinalIgnoreCase);

        public BreedingInventory() { }

        public BreedingInventory(IEnumerable<string> availableMonsters)
        {
            foreach (var monster in availableMonsters)
                Add(monster);
        }

        public BreedingInventory Snapshot()
        {
            var copy = new BreedingInventory();
            foreach (var kv in _counts)
                copy._counts[kv.Key] = kv.Value;
            return copy;
        }

        public void Restore(BreedingInventory snapshot)
        {
            _counts.Clear();
            foreach (var kv in snapshot._counts)
                _counts[kv.Key] = kv.Value;
        }

        public void Add(string monster, bool isProduced = false)
        {
            _counts[monster] = _counts.GetValueOrDefault(monster) + 1;
        }

        public bool Has(string monster) =>
            _counts.TryGetValue(monster, out var count) && count > 0;

        public bool Consume(string monster)
        {
            if (!Has(monster))
                return false;
            _counts[monster]--;
            return true;
        }

        public int CountOf(string monster) =>
            _counts.GetValueOrDefault(monster);

        public IEnumerable<string> GetAvailable() =>
            _counts.Where(kv => kv.Value > 0).Select(kv => kv.Key);
    }

    /// <summary>
    /// Tracks resource usage for a single monster across the breeding plan.
    /// </summary>
    public class ResourceEntry
    {
        /// <summary>The monster name.</summary>
        public string MonsterName { get; set; } = string.Empty;

        /// <summary>How many the player had available at the start of planning.</summary>
        public int StartingAvailable { get; set; }

        /// <summary>How many are produced as breeding offspring in the plan.</summary>
        public int Produced { get; set; }

        /// <summary>How many times this monster is consumed as a breeding ingredient.</summary>
        public int Consumed { get; set; }

        /// <summary>How many remain after all steps execute (startingAvailable + produced - consumed).</summary>
        public int Remaining { get; set; }

        /// <summary>How many are short. 0 if sufficient.</summary>
        public int Shortage { get; set; }
    }

    /// <summary>
    /// Validation result for a single breeding step, indicating whether it can
    /// actually execute given the current inventory state at that point.
    /// </summary>
    public class StepValidation
    {
        public int StepIndex { get; set; }
        public string BaseMonster { get; set; } = string.Empty;
        public string MateMonster { get; set; } = string.Empty;
        public string OffspringMonster { get; set; } = string.Empty;

        /// <summary>
        /// How many times this step must be performed to satisfy demand.
        /// </summary>
        public int RunCount { get; set; } = 1;
        public bool IsExecutable { get; set; }
        public bool MissingBase { get; set; }
        public bool MissingMate { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
