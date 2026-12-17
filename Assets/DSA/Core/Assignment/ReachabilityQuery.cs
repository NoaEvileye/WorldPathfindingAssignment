using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 5. Adapt shortest-path reasoning to a travel-cost budget.

    /// <summary>
    /// Finds locations that can be reached from a starting location without
    /// exceeding a maximum total travel cost.
    ///
    /// This is an adaptation of shortest-path reasoning: instead of searching
    /// for one goal, the query determines the cheapest known cost to every
    /// location that fits within the supplied budget.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    ///
    /// What do we mean by "query"? In this context, a query is simply a one-time search for information.
    /// </summary>
    public sealed class ReachabilityQuery
    {
        private readonly WorldData _world;

        /// <summary>
        /// Creates a reachability query operating on the supplied world.
        /// </summary>
        public ReachabilityQuery(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
        }

        /// <summary>
        /// Returns reachable location IDs mapped to their cheapest known
        /// travel cost from the starting location.
        ///
        /// Only locations whose cheapest cost is within maxTravelCost should
        /// be included. The starting location has cost 0.
        /// </summary>
        public IReadOnlyDictionary<int, int> FindReachable(int startLocationId, int maxTravelCost)
        {

            if (!_world._LocationsByID.ContainsKey(startLocationId))
            {
                throw new InvalidOperationException("Bye :3");
            }

            if (maxTravelCost < 0)
            {
                throw new InvalidOperationException("Hi :3");
            }

            var frontier = new MinPriorityQueue<int>();
            var bestCost = new Dictionary<int, int>();
            bestCost[startLocationId] = 0;
            frontier.Enqueue(startLocationId, 0);

            while (frontier.Count > 0)
            {
                var priority = frontier.PeekPriority();
                var entry = frontier.Dequeue();

                if (bestCost[entry] > priority)
                {
                    continue; // stale queue entry: a cheaper route was discovered later
                }

                foreach (var connection in _world.GetOutgoingConnections(entry))
                {
                    
                    int candidate = checked(bestCost[entry] + connection.TravelCost);

                    if (candidate <= maxTravelCost && (!bestCost.TryGetValue(connection.ToLocationId, out int known) || candidate < known))
                    {
                        bestCost[connection.ToLocationId] = candidate;
                        frontier.Enqueue(connection.ToLocationId, candidate);
                    }
                }
            }

            return bestCost;

        }
    
    }
}
