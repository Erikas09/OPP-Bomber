using Bomber.Domain.Maps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bomber.Domain.MapValidation
{
    internal class SpawnPointWalkabilityHandler : MapValidationHandler
    {
        public override bool Validate(Map map, int expectedPlayers)
        {
            foreach(var spawn in map.SpawnPoints)
            {
                if (!map.IsWalkable(spawn.Position))
                    return false;      
            }
            
            return true;
        }
    }
}
