using Bomber.Application.Publishers;
using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.Events;
using Bomber.Domain.Factories;
using Bomber.Domain.Maps;
using Bomber.Domain.PowerUps;
using System.Collections.Generic;

namespace Bomber.Application.Services.PowerUps
{
    public class WallDestroyPowerUpSpawner : PowerUpSpawner
    {
        public WallDestroyPowerUpSpawner(PowerUpManager manager, GameEventPublisher publisher, Map map) : base(manager, publisher, map) 
        {

        }

        protected override bool IsEventValid(GameEvent gameEvent)
        {
            return gameEvent is WallDestroyedEvent;
        }

        protected override bool CanSpawn(GameEvent gameEvent)
        {
            return true;
        }

        protected override List<GridPosition> GetPositions(GameEvent gameEvent)
        {
            if (gameEvent is WallDestroyedEvent wallDestroyEvent)
                return new() { wallDestroyEvent.Position };

            return new();
        }

        protected override PowerUp CreatePowerup(GameEvent gameEvent, GridPosition position)
        {
            int num = Random.Shared.Next(1, 3);

            PowerUpType type =
                num switch
                {
                    1 => PowerUpType.ExtraBomb,
                    2 => PowerUpType.BlastRadius,
                    3 => PowerUpType.Speed,
                    _ => throw new InvalidOperationException(),
                };

            return PowerUpFactory.CreatePowerUp(type, position);
        }
    }
}
