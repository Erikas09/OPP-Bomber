using Bomber.Application.Publishers;
using Bomber.Domain.Common;
using Bomber.Domain.Common.Interfaces;
using Bomber.Domain.Events;
using Bomber.Domain.Maps;
using Bomber.Domain.Players;
using Bomber.Domain.PowerUps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bomber.Application.Services.PowerUps
{
    public class PowerUpManager
    {
        Map _map;
        GameEventPublisher _publisher;

        List<PowerUp> _powerUps;
        List<PowerUpSpawner> spawners = new();

        public PowerUpManager(Map map, GameEventPublisher publisher)
        {
            _map = map;
            _publisher = publisher;

            spawners.Add(new WallDestroyPowerUpSpawner(this, publisher, map));
            spawners.Add(new DuplicationPowerUpSpawner(this, publisher, map));

            _powerUps = new();
        }

        public void Reset()
        {
            _powerUps.Clear();
        }

        public IIterator<PowerUp> CreatePowerUpIterator()
        {
            return new PowerUpIterator([.. _powerUps]);
        }

        public List<PowerUp> GetPowerUps()
        {
            return _powerUps;
        }

        public PowerUp? GetPowerUpByPosition(GridPosition position)
        {
            foreach (PowerUp powerUp in _powerUps)
            {
                if (powerUp.position_x == position.X && powerUp.position_y == position.Y)
                    return powerUp;
            }

            return null;
        }

        public void RemovePowerUp(GridPosition position)
        {
            PowerUp? powerUp = GetPowerUpByPosition(position);

            if (powerUp is not null)
                _powerUps.Remove(powerUp);
        }

        public void AddPowerUp(PowerUp powerUp)
        {
            _powerUps.Add(powerUp);
        }

        public void CollectPowerUps(Player player, GridPosition position)
        {
            PowerUp? powerUp = GetPowerUpByPosition(position);

            if (powerUp is not null)
            {
                if (player.PickUpPowerUp(powerUp) == true)
                    RemovePowerUp(position);

                PowerUpPickupEvent powerUpPickupEvent = new(Guid.NewGuid(), DateTimeOffset.Now, player.Id, position, powerUp);
                _publisher.Notify(powerUpPickupEvent);
            }
        }
    }
}
