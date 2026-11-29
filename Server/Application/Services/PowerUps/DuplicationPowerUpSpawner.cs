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
    public class DuplicationPowerUpSpawner : PowerUpSpawner
    {
        public DuplicationPowerUpSpawner(PowerUpManager manager, GameEventPublisher publisher, Map map) : base(manager, publisher, map)
        {

        }

        protected override bool IsEventValid(GameEvent gameEvent)
        {
            return gameEvent is PowerUpPickupEvent;
        }

        protected override bool CanSpawn(GameEvent gameEvent)
        {
            return Random.Shared.NextDouble() < 0.25;
        }

        protected override List<GridPosition> GetPositions(GameEvent gameEvent)
        {
            return new() { _map.GetRandomValidPosition() };
        }

        protected override PowerUp CreatePowerup(GameEvent gameEvent, GridPosition position)
        {
            if(gameEvent is PowerUpPickupEvent powerUpPickupEvent)
            {
                PowerUpPrototype clonedPowerUp = powerUpPickupEvent.PowerUp.Clone();
                if (clonedPowerUp is PowerUp newPowerUp)
                {
                    newPowerUp.Move(position);
                    return newPowerUp;
                }
            }

            return new SpeedPowerUp();
        }
    }
}
