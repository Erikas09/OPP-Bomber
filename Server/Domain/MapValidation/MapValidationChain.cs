using System;
using System.Collections.Generic;
using System.Text;
using Bomber.Domain.Maps;

namespace Bomber.Domain.MapValidation
{
    public class MapValidationChain
    {
        private readonly MapValidationHandler first;

        public MapValidationChain()
        {
            var tileIntegrity = new MapTileIntegrityHandler();
            var spawnCount = new SpawnPointCountHandler();
            var spawnOverlap = new SpawnPointOverlapHandler();
            var spawnWalkability = new SpawnPointWalkabilityHandler();

            tileIntegrity.setNext(spawnCount).setNext(spawnOverlap).setNext(spawnWalkability);

            first = tileIntegrity;
        }

        public bool Validate(Map map, int expectedPlayers)
        {
            return first.Handle(map, expectedPlayers);
        }
    }
}
