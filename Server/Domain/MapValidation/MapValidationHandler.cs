using System;
using System.Collections.Generic;
using System.Text;
using Bomber.Domain.Maps;

namespace Bomber.Domain.MapValidation
{
    public abstract class MapValidationHandler
    {
        private MapValidationHandler? next;
        public MapValidationHandler setNext(MapValidationHandler next)
        {
            this.next = next;
            return next;
        }

        public abstract bool Validate(Map map, int expectedPlayers);

        public bool Handle(Map map, int expectedPlayers)
        {
            if (!Validate(map, expectedPlayers))
                return false;

            if (next == null)
                return true;

            return next.Handle(map, expectedPlayers);
        }
    }
}
