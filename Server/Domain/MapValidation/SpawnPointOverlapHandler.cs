using Bomber.Domain.Common;
using Bomber.Domain.Maps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bomber.Domain.MapValidation
{
    internal class SpawnPointOverlapHandler : MapValidationHandler
    {
        public override bool Validate(Map map, int expectedPlayers)
        {
            var positions = new HashSet<GridPosition>();
            var playerIds = new HashSet<int>();

            foreach(var spawn in map.SpawnPoints)
            {
                if (!positions.Add(spawn.Position))
                    return false;

                if (!playerIds.Add(spawn.PlayerIndex))
                    return false;
            }

            return true;
        }
    }
}
