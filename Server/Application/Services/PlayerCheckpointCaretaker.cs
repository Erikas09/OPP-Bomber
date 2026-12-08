using Bomber.Domain.Bombs;
using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.Maps;
using Bomber.Domain.Players;

namespace Bomber.Application.Services
{
    /// <summary>
    /// Memento pattern – Caretaker.
    /// Kas CheckpointIntervalSeconds sekundžių (atskirai kiekvienam) išsaugo kiekvieno gyvo žaidėjo checkpoint'ą
    /// (tik jei jis stovi saugioje vietoje – ne bombos sprogimo zonoje),
    /// o žaidėjui praradus gyvybę – grąžina jį į paskutinį checkpoint'ą.
    /// Caretaker laiko tik IPlayerMemento ir negali nei skaityti, nei keisti išsaugotos būsenos.
    /// </summary>
    public sealed class PlayerCheckpointCaretaker
    {
        public const float CheckpointIntervalSeconds = 7f;

        private readonly Dictionary<Guid, IPlayerMemento> _checkpoints = [];
        private readonly Dictionary<Guid, float> _timeSinceLastSave = [];

        public void Update(float deltaTime, IEnumerable<Player> players, IReadOnlyCollection<IBomb> bombs)
        {
            foreach (Player player in players)
            {
                float elapsed = _timeSinceLastSave.GetValueOrDefault(player.Id) + deltaTime;
                _timeSinceLastSave[player.Id] = elapsed;

                // Praėjus intervalui saugoma, kai tik žaidėjas atsiduria saugioje vietoje.
                if (elapsed >= CheckpointIntervalSeconds && !IsInBombRange(player, bombs))
                    Save(player);
            }
        }

        public void Save(Player player)
        {
            if (player.State != PlayerState.Alive)
                return;

            _checkpoints[player.Id] = player.SaveCheckpoint();
            _timeSinceLastSave[player.Id] = 0f;
        }

        // Atsargus patikrinimas: ta pati eilutė/stulpelis bombos spinduliu (sienos ignoruojamos).
        static bool IsInBombRange(Player player, IReadOnlyCollection<IBomb> bombs)
        {
            GridPosition cell = Map.WorldToGridPosition(player.Position, Player.PlayerSize);

            foreach (IBomb bomb in bombs)
            {
                int dx = Math.Abs(cell.X - bomb.Position.X);
                int dy = Math.Abs(cell.Y - bomb.Position.Y);

                if ((dx == 0 && dy <= bomb.Radius) || (dy == 0 && dx <= bomb.Radius))
                    return true;
            }

            return false;
        }

        public void Restore(Player player)
        {
            if (_checkpoints.TryGetValue(player.Id, out IPlayerMemento? checkpoint))
                player.RestoreCheckpoint(checkpoint);
        }

        public void Forget(Guid playerId)
        {
            _checkpoints.Remove(playerId);
            _timeSinceLastSave.Remove(playerId);
        }

        public void Clear()
        {
            _checkpoints.Clear();
            _timeSinceLastSave.Clear();
        }
    }
}
