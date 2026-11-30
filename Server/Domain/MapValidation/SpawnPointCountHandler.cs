using Bomber.Domain.Maps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bomber.Domain.MapValidation
{
    internal class SpawnPointCountHandler : MapValidationHandler
    {
        public override bool Validate(Map map, int expectedPlayers)
        {
            return map.SpawnPoints.Count >= expectedPlayers;
        }
    }
}
