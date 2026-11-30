using Bomber.Domain.Maps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bomber.Domain.MapValidation
{
    internal class MapTileIntegrityHandler : MapValidationHandler
    {
        public override bool Validate(Map map, int expectedPlayers)
        {
            var iterator = map.CreateMapTileIterator();

            while(iterator.HasNext())
            {
                var tile = iterator.Next();

                if (tile == null)
                    return false;
            }

            return true;
        }
    }
}
