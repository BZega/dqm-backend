namespace DQM.Api.Models.TeamPlanner
{
    public class BreedingGuideRequest
    {
        /// <summary>
        /// Monsters the player currently owns and can use for breeding.
        /// </summary>
        public List<string> AvailableMonsters { get; set; } = [];

        /// <summary>
        /// Target monsters to breed (max 3).
        /// </summary>
        public List<string> TargetMonsters { get; set; } = [];

        /// <summary>
        /// Whether to use type-aware (family substitution) or direct (explicit name only) mode.
        /// </summary>
        public PlannerMode Mode { get; set; } = PlannerMode.TypeAware;
    }

    public class BreedingGuideResponse
    {
        public string Mode { get; set; } = string.Empty;
        public List<BreedingGuideTarget> Targets { get; set; } = [];
        public List<string> Warnings { get; set; } = [];
    }

    public class BreedingGuideTarget
    {
        public string TargetMonster { get; set; } = string.Empty;

        /// <summary>
        /// True if target can be fully bred from available monsters.
        /// </summary>
        public bool CanBreed { get; set; }

        /// <summary>
        /// Ordered breeding steps from available monsters to the target.
        /// Each step's base and mate are either available or produced by a prior step.
        /// </summary>
        public List<BreedingPair> Steps { get; set; } = [];

        /// <summary>
        /// Monsters that the player already owns and will be consumed in this plan.
        /// </summary>
        public List<string> MonstersUsed { get; set; } = [];

        /// <summary>
        /// Monsters the player is missing to complete this breeding plan.
        /// Includes suggestions for how to obtain each one.
        /// </summary>
        public List<MissingSuggestion> Missing { get; set; } = [];

        /// <summary>
        /// Resource usage summary showing starting available, produced, consumed,
        /// remaining, and shortage counts for each monster involved in the plan.
        /// </summary>
        public List<ResourceEntry> ResourceSummary { get; set; } = [];

        /// <summary>
        /// True if the plan has resource conflicts — any step cannot execute
        /// because a required monster is not available at that point.
        /// </summary>
        public bool HasResourceConflicts { get; set; }
    }

    public class MissingSuggestion
    {
        /// <summary>
        /// The monster that is needed but not available.
        /// </summary>
        public string MonsterName { get; set; } = string.Empty;

        /// <summary>
        /// Why this monster is needed (e.g. "Required as base for Metaly + Metaly = Metabble").
        /// </summary>
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Suggested ways to obtain this monster — breeding recipes using the player's
        /// available monsters, or noting it must be caught/obtained in the wild.
        /// </summary>
        public List<string> Suggestions { get; set; } = [];
    }
}
