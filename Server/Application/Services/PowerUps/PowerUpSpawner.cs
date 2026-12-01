using Bomber.Application.Interfaces;
using Bomber.Application.Publishers;
using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.Events;
using Bomber.Domain.Factories;
using Bomber.Domain.Maps;
using Bomber.Domain.PowerUps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bomber.Application.Services.PowerUps
{
    public abstract class PowerUpSpawner : IGameObserver
    {
        protected Map _map;
        PowerUpManager _powerUpManager;

        public PowerUpSpawner(PowerUpManager powerUpManager, GameEventPublisher publisher, Map map)
        {
            _powerUpManager = powerUpManager;
            _map = map;
            publisher.Subscribe(this);
        }

        public void Update(GameEvent gameEvent)
        {
            TryToSpawn(gameEvent);
        }

        protected void TryToSpawn(GameEvent gameEvent)
        {
            if (!IsEventValid(gameEvent))
                return;

            if(CanSpawn(gameEvent))
            {
                List<GridPosition> positions = GetPositions(gameEvent);

                foreach (var pos in positions)
                {
                    PowerUp powerUp = CreatePowerup(gameEvent, pos);
                    _powerUpManager.AddPowerUp(powerUp);
                }
            }
        }

        protected abstract bool IsEventValid(GameEvent gameEvent);

        protected virtual bool CanSpawn(GameEvent gameEvent)
        {
            return true;
        }

        protected abstract List<GridPosition> GetPositions(GameEvent gameEvent);
        protected abstract PowerUp CreatePowerup(GameEvent gameEvent, GridPosition position);
    }
}
