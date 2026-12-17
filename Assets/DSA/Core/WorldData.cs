using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    public sealed class WorldData
    {
        private readonly Location[] _locations;
        private readonly Connection[] _connections;
        public Dictionary<int, Location> _LocationsByID = new();
        public Dictionary<int, List<Connection>> _ConnectionsByID = new();


        public WorldData(IEnumerable<Location> locations, IEnumerable<Connection> connections)
        {
            if (locations == null) throw new ArgumentNullException(nameof(locations));
            if (connections == null) throw new ArgumentNullException(nameof(connections));



            _locations = new List<Location>(locations).ToArray();
            _connections = new List<Connection>(connections).ToArray();

            for (int i = 0; i < _locations.Length; ++i)
            {
                _LocationsByID.Add(_locations[i].Id, _locations[i]);

            }

            if (_connections.Length > 0)
            {
                for (int i = 0; i < _connections.Length; ++i)
                {
                    if (_ConnectionsByID.ContainsKey(_connections[i].FromLocationId))
                    {
                        _ConnectionsByID[_connections[i].FromLocationId].Add(_connections[i]);
                    }
                    else
                    {
                        List<Connection> NewFromLocationGroup = new()
                        {
                            _connections[i]
                        };
                        _ConnectionsByID.Add(_connections[i].FromLocationId, NewFromLocationGroup);
                    }




                }
            }
            else
            {
                List<Connection> NewFromLocationGroup = new();
                _ConnectionsByID.Equals(NewFromLocationGroup);
            }

            //_LocationsByID.Add(_connections[i].FromLocationId, _connections[i]);
        }

        public IReadOnlyList<Location> Locations => _locations;
        public IReadOnlyList<Connection> Connections => _connections;

        public List<Connection> GetOutgoingConnections(int currentId) => _ConnectionsByID[currentId];
    }
}
