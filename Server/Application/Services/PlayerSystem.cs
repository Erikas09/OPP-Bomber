using Bomber.Application.Services.PowerUps;
using Bomber.Domain.Bombs;
using Bomber.Domain.Common;
using Bomber.Domain.Common.Interfaces;
using Bomber.Domain.Entities.Bots;
using Bomber.Domain.Enums;
using Bomber.Domain.Maps;
using Bomber.Domain.Maps.TileTypes.Visitors;
using Bomber.Domain.Players;

namespace Bomber.Application.Services
{
    public sealed class PlayerSystem
    {
        private static readonly SurfaceMovementVisitor SurfaceVisitor = new();

        private readonly Lock _lock = new();

        private readonly Dictionary<Guid, Player> _players = [];
        readonly Map _map;
        PowerUpManager _powerUpManager;
        private readonly PlayerCheckpointCaretaker _checkpoints = new();

        public Dictionary<Guid, Player> AllPlayers => _players;
        public int PlayerCount => _players.Count;

        bool matchOver = false;

        public PlayerSystem(Map map, PowerUpManager powerUpManager)
        {
            _map = map;
            _powerUpManager = powerUpManager;
        }

        public void SpawnBots(List<SpawnPoint> spawnPoints)
        {
            for (int i = 0; i < spawnPoints.Count; i++)
            {
                Position position = Map.GridToWorldPosition(spawnPoints[i].Position, Player.PlayerSize);

                Bot bot;

                if (i == 0)
                    bot = BotManager.Instance.CreateHunter(position);
                else
                    bot = BotManager.Instance.CreateDefender(position);

                AddPlayer(bot);
            }
        }

        public void AddPlayer(Guid playerId, string playerName, SpawnPoint spawnPoint)
        {
            lock (_lock)
            {
                if (_players.ContainsKey(playerId))
                    return;

                Position position = Map.GridToWorldPosition(spawnPoint.Position, Player.PlayerSize);

                Player player = new(
                    playerId,
                    playerName,
                    position,
                    lives: 3,
                    bombLimit: 1,
                    explosionRadius: 1,
                    speed: 120f);

                _players.Add(playerId, player);
                player.OnDeath += CheckForWinner;
                player.OnLifeLost += _checkpoints.Restore;
                _checkpoints.Save(player);
            }
        }

        public void AddPlayer(Player player)
        {
            _players.Add(player.Id, player);
            player.OnDeath += CheckForWinner;
            if (player is not Bot)
                player.OnLifeLost += _checkpoints.Restore;
            _checkpoints.Save(player);
        }

        public void RemovePlayer(Guid playerId, bool checkForWinner = true)
        {
            lock (_lock)
            {
                if (!_players.Remove(playerId, out Player? player))
                    return;

                player.OnDeath -= CheckForWinner;
                player.OnLifeLost -= _checkpoints.Restore;
                _checkpoints.Forget(playerId);

                if (checkForWinner)
                    CheckForWinner();
            }
        }

        public void ResetWinnerState()
        {
            lock (_lock)
            {
                matchOver = false;

                foreach (Player player in _players.Values)
                    player.IsWinner = false;
            }
        }

        public void ResetCheckpoints()
        {
            lock (_lock)
            {
                _checkpoints.Clear();

                foreach (Player player in _players.Values)
                    _checkpoints.Save(player);
            }
        }

        void CheckForWinner()
        {
            if (matchOver)
                return;

            List<Player> alivePlayers = GetAlivePlayers();

            if (alivePlayers.Count == 1)
            {
                alivePlayers[0].IsWinner = true;
                matchOver = true;
            }
        }

        List<Player> GetAlivePlayers()
        {
            List<Player> players = [];
            IIterator<Player> iterator = CreatePlayerIterator(PlayerIteratorMode.Alive);

            while (iterator.HasNext())
                players.Add(iterator.Next());

            return players;
        }

        public void SetPlayerInput(Guid playerId, PlayerInput input)
        {
            if (_players.TryGetValue(playerId, out Player? value))
                value.SetInput(input);
        }

        public List<Player> GetPlayers()
        {
            lock (_lock)
                return [.. _players.Values];
        }

        public IIterator<Player> CreatePlayerIterator(PlayerIteratorMode mode = PlayerIteratorMode.All)
        {
            lock (_lock)
                return new PlayerIterator(_players, mode);
        }

        public void Update(float deltaTime)
        {
            IIterator<Player> iterator = CreatePlayerIterator(PlayerIteratorMode.Alive);

            while (iterator.HasNext())
            {
                Player player = iterator.Next();

                if (!matchOver)
                    UpdatePlayer(player, player.Input, deltaTime);
            }
        }

        public void UpdateCheckpoints(float deltaTime, IReadOnlyCollection<IBomb> bombs)
        {
            if (matchOver)
                return;

            _checkpoints.Update(deltaTime, GetAlivePlayers(), bombs);
        }

        private void UpdatePlayer(Player player, PlayerInput input, float deltaTime)
        {
            float movementX = 0f;
            float movementY = 0f;

            if (input.Up)
                movementY -= 1f;

            if (input.Down)
                movementY += 1f;

            if (input.Left)
                movementX -= 1f;

            if (input.Right)
                movementX += 1f;

            float length = MathF.Sqrt(
                movementX * movementX +
                movementY * movementY);

            if (length > 0f)
            {
                movementX /= length;
                movementY /= length;
            }

            GridPosition playerPos = Map.WorldToGridPosition(player.Position, Player.PlayerSize);
            SurfaceMovement surface = _map.GetTileType(playerPos).Accept(SurfaceVisitor);
            float walkingSpeedModifier = surface.SpeedModifier;

            if (surface.Mode == MovementMode.Normal)
            {
                float distance = player.Speed * deltaTime * walkingSpeedModifier;

                movementX *= distance;
                movementY *= distance;
            }
            else if (surface.Mode == MovementMode.Sliding)
            {
                float targetVelocityX = movementX * player.Speed * walkingSpeedModifier;
                float targetVelocityY = movementY * player.Speed * walkingSpeedModifier;

                float maxDelta = 2 * deltaTime;
                player.VelocityX = MoveToward(player.VelocityX, targetVelocityX, maxDelta * player.Speed);
                player.VelocityY = MoveToward(player.VelocityY, targetVelocityY, maxDelta * player.Speed);

                movementX = player.VelocityX * deltaTime;
                movementY = player.VelocityY * deltaTime;
            }

            if (player is Bot bot)
            {
                Position? target = bot.GetMovementTarget();

                if (target is Position position)
                {
                    movementX = LimitBotMovement(movementX, position.X - player.Position.X, input.Left || input.Right);
                    movementY = LimitBotMovement(movementY, position.Y - player.Position.Y, input.Up || input.Down);
                }
                else
                {
                    movementX = 0f;
                    movementY = 0f;
                }

                if (movementX == 0f)
                    player.VelocityX = 0f;

                if (movementY == 0f)
                    player.VelocityY = 0f;
            }

            Position horizontalPosition = new(
                player.Position.X + movementX,
                player.Position.Y);

            if (_map.IsWalkable(horizontalPosition, Player.PlayerSize))
            {
                player.MoveTo(horizontalPosition);
            }
            else
                player.VelocityX = 0f;

            Position verticalPosition = new(
                player.Position.X,
                player.Position.Y + movementY);

            if (_map.IsWalkable(verticalPosition, Player.PlayerSize))
            {
                player.MoveTo(verticalPosition);
            }
            else
                player.VelocityY = 0f;

            _powerUpManager.CollectPowerUps(player, playerPos);
        }

        static float LimitBotMovement(float movement, float remaining, bool hasInput)
        {
            if (!hasInput || movement * remaining <= 0f)
                return 0f;

            return Math.Clamp(movement, Math.Min(0f, remaining), Math.Max(0f, remaining));
        }

        static float MoveToward(float current, float target, float maxDelta)
        {
            float diff = target - current;
            if (MathF.Abs(diff) <= maxDelta)
                return target;
            return current + MathF.Sign(diff) * maxDelta;
        }
    }
}
