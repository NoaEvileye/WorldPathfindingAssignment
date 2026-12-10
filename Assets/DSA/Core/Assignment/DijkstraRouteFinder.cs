using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontierDispatch.Core
{
    // Assignment Phase 4.

    /// <summary>
    /// Finds minimum-total-cost routes through a Frontier Dispatch world
    /// using Dijkstra's shortest-path algorithm.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// It should eventually use the student's prepared world representation
    /// and MinPriorityQueue implementation.
    /// </summary>
    /// 

    public sealed class DijkstraRouteFinder
    {
        private readonly WorldData _world;

        /// <summary>
        /// Constructor. Creates a route finder operating on the supplied world.
        /// </summary>
        /// 




        public DijkstraRouteFinder(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
        }

        /// <summary>
        /// Finds a minimum-total-travel-cost route from the start location
        /// to the goal location.
        ///
        /// A successful RouteResult should contain the route as location IDs,
        /// including both the start and goal locations.
        /// </summary>
        public RouteResult FindRoute(int startLocationId, int goalLocationId)
        {
            // TODO: implement Dijkstra using your prepared world representation
            // and MinPriorityQueue<T>.

            if (!_world._LocationsByID.ContainsKey(startLocationId) || !_world._LocationsByID.ContainsKey(goalLocationId))
            {
                return RouteResult.NotFound(0);
            }

            if (startLocationId == goalLocationId)
            {
                return RouteResult.Success(new List<int> { startLocationId }, 0, 0);
            }

            var frontier = new MinPriorityQueue<int>();
            var bestCost = new Dictionary<int, int>();
            var cameFrom = new Dictionary<int, int>();
            bestCost[startLocationId] = 0;
            frontier.Enqueue(startLocationId, 0);

            int expandedNodes = 0;

            while (frontier.Count > 0)
            {

                var priority = frontier.PeekPriority();
                var entry = frontier.Dequeue();

                if (bestCost[entry] > priority)
                {
                    continue; // stale queue entry: a cheaper route was discovered later
                }

                ++expandedNodes;

                if (entry == goalLocationId)
                {
                    return BuildSuccess(startLocationId, goalLocationId, bestCost[entry], expandedNodes, cameFrom);
                }

                foreach (var connection in _world.GetOutgoingConnections(entry))
                {
                    int candidate = checked(bestCost[entry] + connection.TravelCost);

                    if (!bestCost.TryGetValue(connection.ToLocationId, out int known) || candidate < known)
                    {
                        bestCost[connection.ToLocationId] = candidate;
                        cameFrom[connection.ToLocationId] = entry;
                        frontier.Enqueue(connection.ToLocationId, candidate);
                    }
                }
            }

            return RouteResult.NotFound(expandedNodes);


        }

        private static RouteResult BuildSuccess(
            int start,
            int goal,
            int totalCost,
            int expandedNodes,
            Dictionary<int, int> cameFrom)
        {
            var reversed = new List<int>();
            int current = goal;
            reversed.Add(current);

            while (current != start)
            {
                current = cameFrom[current];
                reversed.Add(current);
            }

            reversed.Reverse();
            return RouteResult.Success(reversed, totalCost, expandedNodes);
        }


    }
}
