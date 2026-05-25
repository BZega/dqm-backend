using DQM.Api.Business.Repository;
using DQM.Api.Models;
using DQM.Api.Models.Enum;
using DQM.Api.Models.TeamPlanner;
using Microsoft.Extensions.Logging;

namespace DQM.Api.Business.Context
{
    public class TeamPlannerService : ITeamPlannerService
    {
        private readonly IDWM2Repository _repository;
        private readonly ILogger<TeamPlannerService> _logger;
        private static readonly HashSet<string> _typeNames = Enum.GetNames<MonsterType>().ToHashSet();

        public TeamPlannerService(IDWM2Repository repository, ILogger<TeamPlannerService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public TeamPlannerResponse PlanTeam(TeamPlannerRequest request)
        {
            var response = new TeamPlannerResponse
            {
                Mode = request.Mode.ToString(),
                OptimizeFor = request.OptimizeFor.ToString()
            };

            // Validate starting monsters exist
            var validStarters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var starter in request.StartingMonsters)
            {
                if (_repository.GetMonsterByName(starter) != null)
                    validStarters.Add(starter);
                else
                    response.Warnings.Add($"Starting monster '{starter}' not found, skipping.");
            }

            if (validStarters.Count == 0)
            {
                response.Warnings.Add("No valid starting monsters provided.");
                return response;
            }

            // Build the breeding graph once — edges from monster to offspring via UsedIn
            var graph = BuildBreedingGraph(request.Mode);

            // For each target, find up to K shortest paths from any starting monster
            var candidatesByTarget = new Dictionary<string, List<List<BreedingPair>>>();

            foreach (var target in request.TargetMonsters)
            {
                if (_repository.GetMonsterByName(target) == null)
                {
                    response.Warnings.Add($"Target monster '{target}' not found, skipping.");
                    continue;
                }

                // Reverse BFS: find paths TO target FROM any starter.
                // We search backwards from target through Breeds (how to make it),
                // but it's simpler to search forward from all starters simultaneously.
                var paths = FindKShortestPaths(
                    graph, validStarters, target, request.MaxPathsPerTarget);

                if (paths.Count == 0)
                {
                    response.Warnings.Add($"No breeding path found to '{target}' from any starting monster.");
                    continue;
                }

                candidatesByTarget[target] = paths;
            }

            if (candidatesByTarget.Count == 0)
            {
                response.Warnings.Add("No reachable targets found.");
                return response;
            }

            // Select the best combination of paths across all targets
            var bestPlan = SelectBestCombination(candidatesByTarget, request.OptimizeFor);

            // Build the response from the best plan
            var allMonsters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var intermediateCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var (target, path) in bestPlan)
            {
                response.Targets.Add(new PlannedTarget
                {
                    TargetMonster = target,
                    Steps = path
                });

                foreach (var step in path)
                {
                    allMonsters.Add(step.BaseMonster);
                    allMonsters.Add(step.MateMonster);
                    allMonsters.Add(step.OffspringMonster);

                    // Track intermediates: offspring that aren't the final target
                    if (!step.OffspringMonster.Equals(target, StringComparison.OrdinalIgnoreCase))
                    {
                        intermediateCount.TryGetValue(step.OffspringMonster, out var count);
                        intermediateCount[step.OffspringMonster] = count + 1;
                    }
                }
            }

            response.TotalSteps = bestPlan.Values.Sum(p => p.Count);
            response.UniqueRequiredMonsters = allMonsters.Order().ToList();

            // Shared intermediates appear in paths for more than one target
            var targetIntermediates = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var (target, path) in bestPlan)
            {
                var intermediates = path
                    .Select(s => s.OffspringMonster)
                    .Where(o => !o.Equals(target, StringComparison.OrdinalIgnoreCase))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                targetIntermediates[target] = intermediates;
            }

            if (targetIntermediates.Count > 1)
            {
                var allIntermediateSets = targetIntermediates.Values.ToList();
                var shared = new HashSet<string>(allIntermediateSets[0], StringComparer.OrdinalIgnoreCase);
                for (int i = 1; i < allIntermediateSets.Count; i++)
                {
                    // Union all intermediates, then find those appearing in multiple targets
                    foreach (var item in allIntermediateSets[i])
                        shared.Add(item);
                }

                // Only keep intermediates that appear in at least 2 target paths
                response.SharedIntermediates = shared
                    .Where(s => targetIntermediates.Count(kv => kv.Value.Contains(s)) >= 2)
                    .Order()
                    .ToList();
            }

            return response;
        }

        /// <summary>
        /// Builds a forward adjacency list: for each monster, what offspring can it produce?
        /// Each edge records the full BreedingPair so we can reconstruct the path.
        /// In TypeAware mode, monsters also match family-type recipes.
        /// In Direct mode, only explicitly-named recipes are used.
        /// </summary>
        private Dictionary<string, List<BreedingPair>> BuildBreedingGraph(PlannerMode mode)
        {
            var graph = new Dictionary<string, List<BreedingPair>>(StringComparer.OrdinalIgnoreCase);
            var allMonsters = _repository.GetAllMonsters();

            foreach (var monster in allMonsters)
            {
                var edges = mode == PlannerMode.Direct
                    ? monster.DirectUsedIn
                    : monster.UsedIn;

                if (edges.Count > 0)
                    graph[monster.Name] = edges;
            }

            return graph;
        }

        /// <summary>
        /// Multi-source k-shortest-paths using a modified BFS/Yen's approach.
        /// Finds up to k distinct paths from any starter to the target monster.
        /// 
        /// Algorithm:
        /// 1. First, find the shortest path via standard BFS from all starters simultaneously.
        /// 2. Then use Yen's k-shortest-paths technique: for each previously found path,
        ///    try "spur" paths by blocking edges/nodes used in earlier paths and re-running BFS.
        /// 3. Collect candidates in a priority set ordered by path length.
        /// 
        /// This avoids full Cartesian explosion while finding diverse paths.
        /// </summary>
        private List<List<BreedingPair>> FindKShortestPaths(
            Dictionary<string, List<BreedingPair>> graph,
            HashSet<string> starters,
            string target,
            int k)
        {
            var result = new List<List<BreedingPair>>();

            // Find the first shortest path via multi-source BFS
            var firstPath = BfsShortestPath(graph, starters, target, [], []);
            if (firstPath == null)
                return result;

            result.Add(firstPath);

            // Candidate paths ordered by length, then by content to avoid duplicates
            var candidates = new SortedSet<List<BreedingPair>>(new PathComparer());

            // Yen's algorithm: generate spur paths from each node along previously found paths
            for (int i = 0; i < result.Count && result.Count < k; i++)
            {
                var prevPath = result[i];

                // Try creating a spur from each intermediate node in the path
                for (int spurIdx = 0; spurIdx < prevPath.Count; spurIdx++)
                {
                    // The spur node is where we deviate from the known path
                    var spurNode = spurIdx == 0
                        ? GetPathStart(prevPath[0], starters)
                        : prevPath[spurIdx - 1].OffspringMonster;

                    if (spurNode == null)
                        continue;

                    // Root path: the portion of prevPath up to the spur node
                    var rootPath = prevPath.Take(spurIdx).ToList();

                    // Block edges used by all previously found paths at this spur index
                    // to force the BFS to find a different route
                    var blockedEdges = new HashSet<(string, string, string)>();
                    foreach (var existingPath in result)
                    {
                        if (existingPath.Count > spurIdx)
                        {
                            var rootMatches = true;
                            for (int r = 0; r < spurIdx; r++)
                            {
                                if (!SameBreedingPair(existingPath[r], prevPath[r]))
                                {
                                    rootMatches = false;
                                    break;
                                }
                            }

                            if (rootMatches)
                            {
                                var blocked = existingPath[spurIdx];
                                blockedEdges.Add((blocked.BaseMonster, blocked.MateMonster, blocked.OffspringMonster));
                            }
                        }
                    }

                    // Block nodes already in the root path to prevent cycles
                    var blockedNodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var step in rootPath)
                    {
                        blockedNodes.Add(step.OffspringMonster);
                    }

                    // Find a spur path from spurNode to target, avoiding blocked edges/nodes
                    var spurPath = BfsShortestPath(
                        graph, [spurNode], target, blockedEdges, blockedNodes);

                    if (spurPath != null)
                    {
                        var fullPath = new List<BreedingPair>(rootPath);
                        fullPath.AddRange(spurPath);

                        // Only add if we haven't seen this exact path before
                        if (!result.Any(p => PathsEqual(p, fullPath)))
                            candidates.Add(fullPath);
                    }
                }

                // Promote the best candidate to the result set
                if (candidates.Count > 0)
                {
                    var best = candidates.First();
                    candidates.Remove(best);

                    if (!result.Any(p => PathsEqual(p, best)))
                        result.Add(best);
                }
            }

            return result;
        }

        /// <summary>
        /// Standard BFS from multiple source nodes to a target, respecting blocked edges and nodes.
        /// Returns the shortest path as a list of BreedingPairs, or null if unreachable.
        /// </summary>
        private List<BreedingPair>? BfsShortestPath(
            Dictionary<string, List<BreedingPair>> graph,
            IEnumerable<string> sources,
            string target,
            HashSet<(string, string, string)> blockedEdges,
            HashSet<string> blockedNodes)
        {
            var queue = new Queue<(string monster, List<BreedingPair> path)>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var source in sources)
            {
                if (blockedNodes.Contains(source))
                    continue;

                if (source.Equals(target, StringComparison.OrdinalIgnoreCase))
                    return [];

                if (visited.Add(source))
                    queue.Enqueue((source, []));
            }

            while (queue.Count > 0)
            {
                var (current, path) = queue.Dequeue();

                if (!graph.TryGetValue(current, out var edges))
                    continue;

                foreach (var edge in edges)
                {
                    var offspring = edge.OffspringMonster;

                    // Skip self-references
                    if (offspring.Equals(current, StringComparison.OrdinalIgnoreCase))
                        continue;

                    // Skip blocked nodes and edges
                    if (blockedNodes.Contains(offspring))
                        continue;

                    if (blockedEdges.Contains((edge.BaseMonster, edge.MateMonster, edge.OffspringMonster)))
                        continue;

                    if (!visited.Add(offspring))
                        continue;

                    var newPath = new List<BreedingPair>(path) { edge };

                    if (offspring.Equals(target, StringComparison.OrdinalIgnoreCase))
                        return newPath;

                    queue.Enqueue((offspring, newPath));
                }
            }

            return null;
        }

        /// <summary>
        /// Selects the best combination of paths across all targets.
        /// For small candidate sets, evaluates all combinations.
        /// For larger sets, uses greedy selection to stay performant.
        /// </summary>
        private Dictionary<string, List<BreedingPair>> SelectBestCombination(
            Dictionary<string, List<List<BreedingPair>>> candidatesByTarget,
            OptimizeFor optimizeFor)
        {
            var targets = candidatesByTarget.Keys.ToList();

            // Calculate total combinations to decide strategy
            long totalCombinations = 1;
            foreach (var t in targets)
            {
                totalCombinations *= candidatesByTarget[t].Count;
                if (totalCombinations > 10000)
                    break;
            }

            if (totalCombinations <= 10000)
                return ExhaustiveBestCombination(candidatesByTarget, targets, optimizeFor);
            else
                return GreedyBestCombination(candidatesByTarget, targets, optimizeFor);
        }

        /// <summary>
        /// Evaluates all possible combinations of candidate paths (Cartesian product)
        /// and returns the one with the best score for the chosen optimization strategy.
        /// Only used when the total combination count is manageable (≤10,000).
        /// </summary>
        private Dictionary<string, List<BreedingPair>> ExhaustiveBestCombination(
            Dictionary<string, List<List<BreedingPair>>> candidatesByTarget,
            List<string> targets,
            OptimizeFor optimizeFor)
        {
            Dictionary<string, List<BreedingPair>>? best = null;
            double bestScore = double.MaxValue;

            // Iterate all combinations using index arrays
            var indices = new int[targets.Count];
            var sizes = targets.Select(t => candidatesByTarget[t].Count).ToArray();

            while (true)
            {
                // Build current combination
                var combo = new Dictionary<string, List<BreedingPair>>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < targets.Count; i++)
                    combo[targets[i]] = candidatesByTarget[targets[i]][indices[i]];

                var score = ScoreCombination(combo, optimizeFor);
                if (score < bestScore)
                {
                    bestScore = score;
                    best = combo;
                }

                // Advance indices (odometer pattern)
                int pos = targets.Count - 1;
                while (pos >= 0)
                {
                    indices[pos]++;
                    if (indices[pos] < sizes[pos])
                        break;
                    indices[pos] = 0;
                    pos--;
                }

                if (pos < 0)
                    break;
            }

            return best!;
        }

        /// <summary>
        /// Greedy fallback for large candidate sets: picks the best path for each target
        /// sequentially, accumulating shared context as it goes.
        /// </summary>
        private Dictionary<string, List<BreedingPair>> GreedyBestCombination(
            Dictionary<string, List<List<BreedingPair>>> candidatesByTarget,
            List<string> targets,
            OptimizeFor optimizeFor)
        {
            var selected = new Dictionary<string, List<BreedingPair>>(StringComparer.OrdinalIgnoreCase);
            var usedMonsters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var target in targets)
            {
                List<BreedingPair>? bestPath = null;
                double bestScore = double.MaxValue;

                foreach (var candidate in candidatesByTarget[target])
                {
                    // Temporarily add this candidate to evaluate
                    selected[target] = candidate;
                    var score = ScoreCombination(selected, optimizeFor);

                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestPath = candidate;
                    }
                }

                selected[target] = bestPath!;

                foreach (var step in bestPath!)
                {
                    usedMonsters.Add(step.BaseMonster);
                    usedMonsters.Add(step.MateMonster);
                    usedMonsters.Add(step.OffspringMonster);
                }
            }

            return selected;
        }

        /// <summary>
        /// Scores a combination of paths based on the optimization strategy.
        /// Lower score = better plan.
        /// </summary>
        internal static double ScoreCombination(
            Dictionary<string, List<BreedingPair>> combo,
            OptimizeFor optimizeFor)
        {
            return optimizeFor switch
            {
                OptimizeFor.FewestSteps => ScoreFewestSteps(combo),
                OptimizeFor.FewestUniqueMonsters => ScoreFewestUniqueMonsters(combo),
                OptimizeFor.SharedIntermediates => ScoreSharedIntermediates(combo),
                _ => ScoreFewestSteps(combo)
            };
        }

        /// <summary>
        /// Total number of breeding steps across all targets.
        /// </summary>
        internal static double ScoreFewestSteps(Dictionary<string, List<BreedingPair>> combo)
        {
            return combo.Values.Sum(p => p.Count);
        }

        /// <summary>
        /// Count of distinct monsters referenced across all paths.
        /// </summary>
        internal static double ScoreFewestUniqueMonsters(Dictionary<string, List<BreedingPair>> combo)
        {
            var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var path in combo.Values)
            {
                foreach (var step in path)
                {
                    unique.Add(step.BaseMonster);
                    unique.Add(step.MateMonster);
                    unique.Add(step.OffspringMonster);
                }
            }
            return unique.Count;
        }

        /// <summary>
        /// Rewards sharing: total steps minus a bonus for each intermediate monster
        /// that appears in multiple target paths. Lower = more sharing.
        /// </summary>
        internal static double ScoreSharedIntermediates(Dictionary<string, List<BreedingPair>> combo)
        {
            var totalSteps = combo.Values.Sum(p => p.Count);

            // Count how many target paths each intermediate offspring appears in
            var intermediateTargetCount = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var (target, path) in combo)
            {
                foreach (var step in path)
                {
                    // Intermediates are offspring that aren't the final target of this path
                    if (!step.OffspringMonster.Equals(target, StringComparison.OrdinalIgnoreCase))
                    {
                        if (!intermediateTargetCount.TryGetValue(step.OffspringMonster, out var targets))
                        {
                            targets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            intermediateTargetCount[step.OffspringMonster] = targets;
                        }
                        targets.Add(target);
                    }
                }
            }

            // Each shared intermediate (used by 2+ targets) gives a bonus reduction
            double sharingBonus = intermediateTargetCount.Values
                .Where(t => t.Count >= 2)
                .Sum(t => t.Count - 1);

            return totalSteps - sharingBonus;
        }

        /// <summary>
        /// Determines which starting monster was used at the beginning of a path
        /// by checking which starter appears as base or mate in the first step.
        /// </summary>
        private static string? GetPathStart(BreedingPair firstStep, IEnumerable<string> starters)
        {
            foreach (var s in starters)
            {
                if (s.Equals(firstStep.BaseMonster, StringComparison.OrdinalIgnoreCase)
                    || s.Equals(firstStep.MateMonster, StringComparison.OrdinalIgnoreCase))
                    return s;
            }
            return firstStep.BaseMonster;
        }

        private static bool SameBreedingPair(BreedingPair a, BreedingPair b)
        {
            return a.BaseMonster.Equals(b.BaseMonster, StringComparison.OrdinalIgnoreCase)
                && a.MateMonster.Equals(b.MateMonster, StringComparison.OrdinalIgnoreCase)
                && a.OffspringMonster.Equals(b.OffspringMonster, StringComparison.OrdinalIgnoreCase);
        }

        private static bool PathsEqual(List<BreedingPair> a, List<BreedingPair> b)
        {
            if (a.Count != b.Count)
                return false;
            for (int i = 0; i < a.Count; i++)
            {
                if (!SameBreedingPair(a[i], b[i]))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Comparer for candidate paths: shorter paths first, then lexicographic by content.
        /// </summary>
        private class PathComparer : IComparer<List<BreedingPair>>
        {
            public int Compare(List<BreedingPair>? x, List<BreedingPair>? y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return -1;
                if (y == null) return 1;

                var lengthCmp = x.Count.CompareTo(y.Count);
                if (lengthCmp != 0) return lengthCmp;

                for (int i = 0; i < x.Count; i++)
                {
                    var cmp = string.Compare(x[i].OffspringMonster, y[i].OffspringMonster, StringComparison.OrdinalIgnoreCase);
                    if (cmp != 0) return cmp;

                    cmp = string.Compare(x[i].BaseMonster, y[i].BaseMonster, StringComparison.OrdinalIgnoreCase);
                    if (cmp != 0) return cmp;

                    cmp = string.Compare(x[i].MateMonster, y[i].MateMonster, StringComparison.OrdinalIgnoreCase);
                    if (cmp != 0) return cmp;
                }

                return 0;
            }
        }

        // =====================================================================
        // Breeding Guide — reverse-decomposition with availability tracking
        // =====================================================================

        /// <summary>
        /// Plans a breeding guide for up to 3 targets given the player's available monsters.
        /// 
        /// Algorithm:
        /// For each target, recursively decomposes it into its breeding recipe.
        /// At each level, picks the recipe whose ingredients are closest to what the
        /// player already has. Ingredients that the player owns are consumed from the
        /// available pool. Missing ingredients generate suggestions (other recipes that
        /// could produce them, or a note that they must be found in the wild).
        /// 
        /// Steps are topologically ordered so each step's inputs are either owned
        /// or produced by a prior step.
        /// </summary>
        public BreedingGuideResponse PlanBreedingGuide(BreedingGuideRequest request)
        {
            var response = new BreedingGuideResponse
            {
                Mode = request.Mode.ToString()
            };

            if (request.TargetMonsters.Count > 3)
            {
                response.Warnings.Add("Maximum of 3 target monsters allowed. Only the first 3 will be planned.");
                request.TargetMonsters = request.TargetMonsters.Take(3).ToList();
            }

            // Build inventory from available monsters
            var inventory = new BreedingInventory(request.AvailableMonsters);

            foreach (var target in request.TargetMonsters)
            {
                var monster = _repository.GetMonsterByName(target);
                if (monster == null)
                {
                    response.Warnings.Add($"Target monster '{target}' not found, skipping.");
                    continue;
                }

                var guideTarget = BuildGuideForTarget(target, inventory, request.Mode);
                response.Targets.Add(guideTarget);
            }

            return response;
        }

        /// <summary>
        /// Builds a complete breeding guide for a single target monster.
        /// Decomposes the target into breeding steps, tracks which available monsters
        /// are consumed, and generates suggestions for any missing ingredients.
        /// </summary>
        private BreedingGuideTarget BuildGuideForTarget(
            string target,
            BreedingInventory inventory,
            PlannerMode mode)
        {
            var result = new BreedingGuideTarget { TargetMonster = target };
            var steps = new List<BreedingPair>();
            var usedMonsters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var missing = new Dictionary<string, MissingSuggestion>(StringComparer.OrdinalIgnoreCase);

            // Capture starting inventory counts BEFORE any decomposition mutates them
            var startingCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var m in inventory.GetAvailable())
            {
                var count = inventory.CountOf(m);
                if (count > 0)
                    startingCounts[m] = count;
            }

            // Check if the player already owns the target
            if (inventory.Consume(target))
            {
                result.CanBreed = true;
                result.MonstersUsed = [target];
                return result;
            }

            // Recursively decompose the target into breeding steps
            var alreadyDecomposed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var decomposed = DecomposeMonster(
                target, inventory, mode, [], steps, usedMonsters, missing, alreadyDecomposed);

            result.Steps = steps;
            result.MonstersUsed = usedMonsters
                .Where(m => startingCounts.ContainsKey(m))
                .Order().ToList();
            result.Missing = missing.Values.ToList();

            // Post-processing: validate the plan by simulating execution in order
            var validation = ValidatePlan(steps, startingCounts);
            result.ResourceSummary = validation.Summary;
            result.HasResourceConflicts = validation.HasConflicts;
            result.CanBreed = decomposed && missing.Count == 0 && !validation.HasConflicts;

            // Log step validation to console
            foreach (var sv in validation.Steps)
            {
                if (sv.IsExecutable)
                    _logger.LogDebug("Step {Index}: {Base} + {Mate} = {Offspring} ✔",
                        sv.StepIndex, sv.BaseMonster, sv.MateMonster, sv.OffspringMonster);
                else
                    _logger.LogWarning("Step {Index}: {Base} + {Mate} = {Offspring} ✖ - {Message}",
                        sv.StepIndex, sv.BaseMonster, sv.MateMonster, sv.OffspringMonster, sv.Message);
            }

            return result;
        }

        /// <summary>
        /// Validates a breeding plan by propagating demand through the step graph.
        /// Steps are now deduplicated (each unique recipe appears once), so we
        /// compute how many times each step must run based on downstream demand.
        /// 
        /// Algorithm:
        /// 1. Process steps in reverse order (consumers before producers).
        /// 2. Each step's run count = total demand for its offspring from later steps
        ///    minus what's available from starting inventory (for that offspring).
        /// 3. Each run of a step demands 1 of its base and 1 of its mate,
        ///    which accumulates demand for those monsters.
        /// 4. Leaf demands (not produced by any step) are sourced from starting inventory.
        /// </summary>
        private static (List<ResourceEntry> Summary, List<StepValidation> Steps, bool HasConflicts) ValidatePlan(
            List<BreedingPair> steps,
            Dictionary<string, int> startingCounts)
        {
            // Map each monster to the step that produces it (last step wins if duplicates)
            var producerStep = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < steps.Count; i++)
                producerStep[steps[i].OffspringMonster] = i;

            // Demand tracking: how many of each monster are needed
            var demand = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var runCounts = new int[steps.Count];

            // The final step's offspring (the target) has demand = 1
            if (steps.Count > 0)
                demand[steps[^1].OffspringMonster] = demand.GetValueOrDefault(steps[^1].OffspringMonster) + 1;

            // Process steps in reverse topological order to propagate demand
            for (int i = steps.Count - 1; i >= 0; i--)
            {
                var step = steps[i];
                var offspringDemand = demand.GetValueOrDefault(step.OffspringMonster);

                // How many can be satisfied from starting inventory?
                var fromInventory = Math.Min(offspringDemand, startingCounts.GetValueOrDefault(step.OffspringMonster));
                var runsNeeded = Math.Max(0, offspringDemand - fromInventory);

                runCounts[i] = runsNeeded;

                if (runsNeeded > 0)
                {
                    // Each run consumes 1 base + 1 mate
                    demand[step.BaseMonster] = demand.GetValueOrDefault(step.BaseMonster) + runsNeeded;
                    demand[step.MateMonster] = demand.GetValueOrDefault(step.MateMonster) + runsNeeded;
                }
            }

            // Now simulate forward with run counts to build validation and resource summary
            var simPool = new Dictionary<string, int>(startingCounts, StringComparer.OrdinalIgnoreCase);
            var consumed = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var produced = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var stepValidations = new List<StepValidation>();
            bool hasConflicts = false;

            for (int i = 0; i < steps.Count; i++)
            {
                var step = steps[i];
                var runs = runCounts[i];

                var sv = new StepValidation
                {
                    StepIndex = i,
                    BaseMonster = step.BaseMonster,
                    MateMonster = step.MateMonster,
                    OffspringMonster = step.OffspringMonster,
                    RunCount = runs,
                    IsExecutable = true
                };

                var messages = new List<string>();

                for (int r = 0; r < runs; r++)
                {
                    // Consume base
                    if (simPool.TryGetValue(step.BaseMonster, out var bc) && bc > 0)
                        simPool[step.BaseMonster] = bc - 1;
                    else
                    {
                        sv.MissingBase = true;
                        sv.IsExecutable = false;
                        if (!messages.Any(m => m.Contains(step.BaseMonster)))
                            messages.Add($"{step.BaseMonster} not available at step {i}");
                    }
                    consumed[step.BaseMonster] = consumed.GetValueOrDefault(step.BaseMonster) + 1;

                    // Consume mate
                    if (simPool.TryGetValue(step.MateMonster, out var mc) && mc > 0)
                        simPool[step.MateMonster] = mc - 1;
                    else
                    {
                        sv.MissingMate = true;
                        sv.IsExecutable = false;
                        if (!messages.Any(m => m.Contains(step.MateMonster)))
                            messages.Add($"{step.MateMonster} not available at step {i}");
                    }
                    consumed[step.MateMonster] = consumed.GetValueOrDefault(step.MateMonster) + 1;

                    // Produce offspring
                    simPool[step.OffspringMonster] = simPool.GetValueOrDefault(step.OffspringMonster) + 1;
                    produced[step.OffspringMonster] = produced.GetValueOrDefault(step.OffspringMonster) + 1;
                }

                if (!sv.IsExecutable)
                {
                    sv.Message = string.Join("; ", messages);
                    hasConflicts = true;
                }

                stepValidations.Add(sv);
            }

            // Build resource summary
            var allMonsters = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var k in consumed.Keys) allMonsters.Add(k);
            foreach (var k in produced.Keys) allMonsters.Add(k);

            var summary = new List<ResourceEntry>();
            foreach (var name in allMonsters.OrderBy(n => n))
            {
                var startAvail = startingCounts.GetValueOrDefault(name);
                var prod = produced.GetValueOrDefault(name);
                var cons = consumed.GetValueOrDefault(name);
                var remaining = startAvail + prod - cons;
                var shortage = Math.Max(0, cons - startAvail - prod);

                summary.Add(new ResourceEntry
                {
                    MonsterName = name,
                    StartingAvailable = startAvail,
                    Produced = prod,
                    Consumed = cons,
                    Remaining = Math.Max(0, remaining),
                    Shortage = shortage
                });
            }

            return (summary, stepValidations, hasConflicts);
        }

        /// <summary>
        /// Recursively decomposes a monster into breeding steps.
        /// Returns true if a recipe was found (even if some ingredients are missing).
        /// 
        /// Strategy:
        /// 1. If the monster is available in the pool, consume it — no steps needed.
        /// 2. Otherwise, find all breeding recipes that produce this monster.
        /// 3. Score each recipe by how many ingredients the player already has.
        /// 4. Pick the best recipe, then recursively decompose each ingredient.
        /// 5. Add the breeding step after its ingredients are resolved (topological order).
        /// </summary>
        private bool DecomposeMonster(
            string monsterName,
            BreedingInventory inventory,
            PlannerMode mode,
            HashSet<string> decomposing,
            List<BreedingPair> steps,
            HashSet<string> usedMonsters,
            Dictionary<string, MissingSuggestion> missing,
            HashSet<string> alreadyDecomposed)
        {
            // Already available — consume from inventory
            if (inventory.Consume(monsterName))
            {
                usedMonsters.Add(monsterName);
                return true;
            }

            // If we already have steps to produce this monster, don't duplicate them.
            // ValidatePlan will compute demand counts to determine how many times
            // each step must run.
            if (alreadyDecomposed.Contains(monsterName))
                return true;

            // Cycle detection
            if (!decomposing.Add(monsterName))
                return false;

            var monster = _repository.GetMonsterByName(monsterName);
            if (monster == null)
            {
                AddMissing(missing, monsterName, "Monster not found in database.");
                decomposing.Remove(monsterName);
                return false;
            }

            // Get candidate recipes for this monster
            var recipes = GetRecipesForMonster(monster, mode);

            if (recipes.Count == 0)
            {
                // No recipes — must be caught in the wild
                AddMissing(missing, monsterName,
                    $"Required as a breeding ingredient.",
                    GenerateObtainSuggestions(monsterName));
                decomposing.Remove(monsterName);
                return false;
            }

            // Score recipes: prefer recipes where more ingredients are already available
            var scoredRecipes = recipes
                .Select(r => new
                {
                    Recipe = r,
                    Score = ScoreRecipe(r, inventory)
                })
                .OrderByDescending(r => r.Score)
                .ToList();

            // Try recipes in order of preference
            foreach (var scored in scoredRecipes)
            {
                var recipe = scored.Recipe;

                // Snapshot state in case we need to backtrack
                var inventorySnapshot = inventory.Snapshot();
                var stepsSnapshot = steps.Count;
                var usedSnapshot = new HashSet<string>(usedMonsters, StringComparer.OrdinalIgnoreCase);
                var missingSnapshot = new Dictionary<string, MissingSuggestion>(missing, StringComparer.OrdinalIgnoreCase);

                // Resolve base monster — resolvedBase will be the concrete monster name
                var baseResolved = ResolveIngredient(
                    recipe.BaseMonster, monsterName, recipe,
                    inventory, mode, decomposing, steps, usedMonsters, missing, alreadyDecomposed,
                    out var resolvedBase);

                // Resolve mate monster — resolvedMate will be the concrete monster name
                var mateResolved = ResolveIngredient(
                    recipe.MateMonster, monsterName, recipe,
                    inventory, mode, decomposing, steps, usedMonsters, missing, alreadyDecomposed,
                    out var resolvedMate);

                if (baseResolved && mateResolved)
                {
                    // Both ingredients resolved — add step and produce offspring
                    steps.Add(new BreedingPair
                    {
                        BaseMonster = resolvedBase,
                        MateMonster = resolvedMate,
                        OffspringMonster = monsterName
                    });
                    inventory.Add(monsterName, isProduced: true);
                    alreadyDecomposed.Add(monsterName);
                    decomposing.Remove(monsterName);
                    return true;
                }

                // If this is the best recipe (first attempt), keep the missing info
                // even if incomplete — don't backtrack, report what's missing
                if (scored == scoredRecipes[0])
                {
                    steps.Add(new BreedingPair
                    {
                        BaseMonster = resolvedBase,
                        MateMonster = resolvedMate,
                        OffspringMonster = monsterName
                    });
                    inventory.Add(monsterName, isProduced: true);
                    alreadyDecomposed.Add(monsterName);
                    decomposing.Remove(monsterName);
                    return true;
                }

                // Backtrack: restore state and try next recipe
                inventory.Restore(inventorySnapshot);
                steps.RemoveRange(stepsSnapshot, steps.Count - stepsSnapshot);
                usedMonsters.Clear();
                usedMonsters.UnionWith(usedSnapshot);
                missing.Clear();
                foreach (var kv in missingSnapshot)
                    missing[kv.Key] = kv.Value;
            }

            decomposing.Remove(monsterName);
            return false;
        }

        /// <summary>
        /// Resolves a single ingredient (base or mate) for a recipe.
        /// If the ingredient is a family type name, finds the best available
        /// concrete monster of that family. If none are available or produced,
        /// scans the family for a monster that can be bred from available monsters.
        /// Otherwise recursively decomposes it.
        /// Returns the resolved concrete monster name via out parameter.
        /// </summary>
        private bool ResolveIngredient(
            string ingredient,
            string targetMonster,
            BreedingPair recipe,
            BreedingInventory inventory,
            PlannerMode mode,
            HashSet<string> decomposing,
            List<BreedingPair> steps,
            HashSet<string> usedMonsters,
            Dictionary<string, MissingSuggestion> missing,
            HashSet<string> alreadyDecomposed,
            out string resolvedName)
        {
            resolvedName = ingredient;

            // If ingredient is a family type, find a concrete monster to use
            if (_typeNames.Contains(ingredient))
            {
                // Determine the other ingredient in this recipe for override checking
                var otherIngredient = ingredient.Equals(recipe.BaseMonster, StringComparison.OrdinalIgnoreCase)
                    ? recipe.MateMonster : recipe.BaseMonster;

                // Check if any family monster is already available in inventory
                var familyMonster = FindBestFamilyMonster(ingredient, inventory, otherIngredient, targetMonster);
                if (familyMonster != null)
                {
                    resolvedName = familyMonster;
                    if (inventory.Consume(familyMonster))
                    {
                        usedMonsters.Add(familyMonster);
                        return true;
                    }
                }

                // Nothing available — report as missing with suggestions
                var suggestions = GenerateFamilySuggestions(ingredient);
                AddMissing(missing, $"Any {ingredient} family monster",
                    $"Required as ingredient for {recipe.BaseMonster} + {recipe.MateMonster} = {targetMonster}.",
                    suggestions);
                return false;
            }

            // Concrete monster — recursively decompose
            var resolved = DecomposeMonster(
                ingredient, inventory, mode, decomposing, steps, usedMonsters, missing, alreadyDecomposed);

            // If decomposition produced the monster (added it to inventory),
            // consume it now since it's being used as an ingredient for the parent recipe.
            // This prevents sibling ingredient decompositions from stealing it.
            if (resolved)
                inventory.Consume(ingredient);

            return resolved;
        }

        /// <summary>
        /// Gets all breeding recipes that produce the given monster.
        /// In TypeAware mode, includes recipes with family type ingredients.
        /// In Direct mode, only returns recipes where both ingredients are explicit names.
        /// </summary>
        internal List<BreedingPair> GetRecipesForMonster(DWM2Monster monster, PlannerMode mode)
        {
            bool IsSelfReferencing(BreedingPair b) =>
                b.BaseMonster.Equals(monster.Name, StringComparison.OrdinalIgnoreCase) ||
                b.MateMonster.Equals(monster.Name, StringComparison.OrdinalIgnoreCase);

            if (mode == PlannerMode.Direct)
            {
                return monster.Breeds
                    .Where(b => !_typeNames.Contains(b.BaseMonster) && !_typeNames.Contains(b.MateMonster))
                    .Where(b => !IsSelfReferencing(b))
                    .ToList();
            }

            return monster.Breeds.Where(b => !IsSelfReferencing(b)).ToList();
        }

        /// <summary>
        /// Classifies a recipe's complexity tier:
        ///   0 = Basic:    FAMILY + FAMILY (e.g. DRAGON + SLIME)
        ///   1 = Advanced: NAMED + FAMILY  (e.g. Gizmo + BIRD)
        ///   2 = Expert:   NAMED + NAMED   (e.g. Slime + Slime)
        /// </summary>
        internal int GetRecipeComplexity(BreedingPair recipe)
        {
            bool baseIsFamily = _typeNames.Contains(recipe.BaseMonster);
            bool mateIsFamily = _typeNames.Contains(recipe.MateMonster);

            if (baseIsFamily && mateIsFamily) return 0;  // Basic
            if (baseIsFamily || mateIsFamily) return 1;  // Advanced
            return 2;                                     // Expert
        }

        /// <summary>
        /// Computes how complex a monster is to obtain.
        /// Lower = simpler, preferred for family type resolution.
        ///
        ///   0 = Wild only (no breeding recipes — must be caught)
        ///   1 = Has a Basic recipe (FAMILY + FAMILY)
        ///   2 = Best recipe is Advanced (NAMED + FAMILY)
        ///   3 = Best recipe is Expert (NAMED + NAMED), both ingredients are simple
        ///   4+ = Master: Expert recipe where named ingredients are themselves complex
        ///        (sum of ingredient complexities, capped to prevent deep recursion)
        /// </summary>
        private readonly Dictionary<string, int> _complexityCache = new(StringComparer.OrdinalIgnoreCase);

        internal int GetMonsterComplexity(string monsterName)
        {
            if (_complexityCache.TryGetValue(monsterName, out var cached))
                return cached;

            // Prevent infinite recursion — mark as computing
            _complexityCache[monsterName] = 99;

            var monster = _repository.GetMonsterByName(monsterName);
            if (monster == null || monster.Breeds.Count == 0)
            {
                _complexityCache[monsterName] = 0;
                return 0;
            }

            int bestComplexity = int.MaxValue;

            foreach (var recipe in monster.Breeds)
            {
                // Skip self-referencing recipes
                if (recipe.BaseMonster.Equals(monsterName, StringComparison.OrdinalIgnoreCase) ||
                    recipe.MateMonster.Equals(monsterName, StringComparison.OrdinalIgnoreCase))
                    continue;

                int recipeComplexity = GetRecipeComplexity(recipe);

                if (recipeComplexity == 0)
                {
                    // Basic recipe — this monster is easy to breed
                    bestComplexity = 1;
                    break;
                }

                if (recipeComplexity == 1)
                {
                    // Advanced — one named ingredient
                    var namedIngredient = _typeNames.Contains(recipe.BaseMonster)
                        ? recipe.MateMonster : recipe.BaseMonster;
                    int ingredientComplexity = GetMonsterComplexity(namedIngredient);
                    int total = 2 + ingredientComplexity;
                    bestComplexity = Math.Min(bestComplexity, total);
                }
                else
                {
                    // Expert — both named
                    int baseComplexity = GetMonsterComplexity(recipe.BaseMonster);
                    int mateComplexity = GetMonsterComplexity(recipe.MateMonster);
                    int total = 3 + baseComplexity + mateComplexity;
                    bestComplexity = Math.Min(bestComplexity, total);
                }
            }

            if (bestComplexity == int.MaxValue)
                bestComplexity = 0; // All recipes were self-referencing

            _complexityCache[monsterName] = bestComplexity;
            return bestComplexity;
        }

        /// <summary>
        /// Scores a recipe based on ingredient availability and complexity.
        /// Higher score = better recipe.
        ///   - +10 per available ingredient (in inventory)
        ///   - +5  for family-type ingredient with an available family monster
        ///   - Complexity bonus: Basic(+6), Advanced(+3), Expert(+0)
        /// This ensures simpler recipes are preferred when availability is equal.
        /// </summary>
        internal int ScoreRecipe(
            BreedingPair recipe,
            BreedingInventory inventory)
        {
            int score = 0;
            score += ScoreIngredient(recipe.BaseMonster, inventory);
            score += ScoreIngredient(recipe.MateMonster, inventory);

            // Complexity bonus — prefer simpler recipes
            int complexity = GetRecipeComplexity(recipe);
            score += complexity switch
            {
                0 => 6,  // Basic: FAMILY + FAMILY
                1 => 3,  // Advanced: NAMED + FAMILY
                _ => 0   // Expert: NAMED + NAMED
            };

            return score;
        }

        private int ScoreIngredient(
            string ingredient,
            BreedingInventory inventory)
        {
            if (_typeNames.Contains(ingredient))
            {
                // Family type: check if any monster of this family is available
                return _repository.GetAllMonsters()
                    .Any(m => m.Type.ToString() == ingredient && inventory.Has(m.Name))
                    ? 5
                    : 0;
            }

            if (inventory.Has(ingredient))
                return 10;
            return 0;
        }

        /// <summary>
        /// Finds the best available monster of a given family type.
        /// Prefers monsters directly in the pool, then those produced by prior steps.
        /// Among available monsters, prefers those with fewer breeding uses (less valuable).
        /// </summary>
        private string? FindBestFamilyMonster(
            string familyType,
            BreedingInventory inventory,
            string otherIngredient,
            string targetMonster)
        {
            var familyMonsters = _repository.GetAllMonsters()
                .Where(m => m.Type.ToString() == familyType)
                .Where(m => !WouldOverride(m.Name, otherIngredient, targetMonster))
                .ToList();

            // Prefer monsters in inventory, ordered by complexity (simplest first)
            // so we don't waste a Divinegon when a DragonKid would suffice
            var fromInventory = familyMonsters
                .Where(m => inventory.Has(m.Name))
                .OrderBy(m => GetMonsterComplexity(m.Name))
                .FirstOrDefault();

            return fromInventory?.Name;
        }

        /// <summary>
        /// Checks if using a concrete monster with another ingredient would be
        /// overridden by a specific breed entry that produces something other than
        /// the target. E.g. Eggplaton + DEVIL = BeanMan overrides PLANT + DEVIL = Gulpple.
        /// </summary>
        private bool WouldOverride(string candidate, string otherIngredient, string targetMonster)
        {
            var monster = _repository.GetMonsterByName(candidate);
            if (monster == null) return false;

            foreach (var usedIn in monster.DirectUsedIn)
            {
                // Which side is the "other" in this breed entry?
                var other = usedIn.BaseMonster.Equals(candidate, StringComparison.OrdinalIgnoreCase)
                    ? usedIn.MateMonster
                    : usedIn.BaseMonster;

                // Does the other side match our recipe's other ingredient?
                bool matches = false;
                if (other.Equals(otherIngredient, StringComparison.OrdinalIgnoreCase))
                {
                    matches = true;
                }
                else if (_typeNames.Contains(other))
                {
                    // The breed entry has a family type — check if the other ingredient
                    // is a concrete monster of that family, or is the same family type
                    if (_typeNames.Contains(otherIngredient))
                    {
                        matches = other.Equals(otherIngredient, StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        var otherMonster = _repository.GetMonsterByName(otherIngredient);
                        matches = otherMonster != null
                            && otherMonster.Type.ToString().Equals(other, StringComparison.OrdinalIgnoreCase);
                    }
                }

                if (matches && !usedIn.OffspringMonster.Equals(targetMonster, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        /// <summary>
        private List<string> GenerateFamilySuggestions(string familyType)
        {
            var suggestions = new List<string>();
            var familyMonsters = _repository.GetAllMonsters()
                .Where(m => m.Type.ToString() == familyType)
                .ToList();

            // Find family monsters with the fewest-ingredient recipes (simplest to breed)
            var breedable = familyMonsters
                .Where(m => m.Breeds.Count > 0)
                .OrderBy(m => m.Breeds.Min(b =>
                    (_typeNames.Contains(b.BaseMonster) ? 0 : 1)
                    + (_typeNames.Contains(b.MateMonster) ? 0 : 1)))
                .Take(3)
                .ToList();

            foreach (var monster in breedable)
            {
                var easiest = monster.Breeds.First();
                suggestions.Add(
                    $"Breed {monster.Name}: {easiest.BaseMonster} + {easiest.MateMonster}");
            }

            var wildOnly = familyMonsters
                .Where(m => m.Breeds.Count == 0)
                .Take(2)
                .ToList();

            foreach (var monster in wildOnly)
            {
                suggestions.Add($"Catch {monster.Name} in the wild.");
            }

            if (suggestions.Count == 0)
                suggestions.Add($"Catch or breed any monster of the {familyType} family.");

            return suggestions;
        }

        /// <summary>
        /// Generates suggestions for how to obtain a missing monster.
        /// Checks if it has any breeding recipes and lists them, otherwise
        /// suggests catching it in the wild.
        /// </summary>
        private List<string> GenerateObtainSuggestions(string monsterName)
        {
            var suggestions = new List<string>();
            var monster = _repository.GetMonsterByName(monsterName);

            if (monster == null)
            {
                suggestions.Add($"'{monsterName}' is not in the database.");
                return suggestions;
            }

            if (monster.Breeds.Count == 0)
            {
                suggestions.Add($"Must be found in the wild or obtained through story/events.");
                return suggestions;
            }

            // Show up to 3 breeding recipes
            var recipes = monster.Breeds.Take(3).ToList();
            foreach (var recipe in recipes)
            {
                suggestions.Add($"Breed: {recipe.BaseMonster} + {recipe.MateMonster} = {monsterName}");
            }

            if (monster.Breeds.Count > 3)
                suggestions.Add($"...and {monster.Breeds.Count - 3} more recipe(s).");

            return suggestions;
        }

        private static bool HasInPool(Dictionary<string, int> pool, string monster)
        {
            return pool.TryGetValue(monster, out var count) && count > 0;
        }

        private static bool ConsumeFromPool(Dictionary<string, int> pool, string monster)
        {
            if (pool.TryGetValue(monster, out var count) && count > 0)
            {
                pool[monster] = count - 1;
                return true;
            }
            return false;
        }

        private static void AddMissing(
            Dictionary<string, MissingSuggestion> missing,
            string monsterName,
            string reason,
            List<string>? suggestions = null)
        {
            if (!missing.ContainsKey(monsterName))
            {
                missing[monsterName] = new MissingSuggestion
                {
                    MonsterName = monsterName,
                    Reason = reason,
                    Suggestions = suggestions ?? []
                };
            }
        }
    }
}
