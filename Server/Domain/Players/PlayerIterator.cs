using Bomber.Domain.Common.Interfaces;
using Bomber.Domain.Entities.Bots;
using Bomber.Domain.Enums;

namespace Bomber.Domain.Players;

public sealed class PlayerIterator : IIterator<Player>
{
    private readonly Dictionary<Guid, Player> _players;
    private readonly PlayerIteratorMode _mode;
    private readonly Guid? _excludedPlayerId;
    private Dictionary<Guid, Player>.ValueCollection.Enumerator _enumerator;

    private Player? _current;
    private bool _hasNext;

    public PlayerIterator(
        Dictionary<Guid, Player> players,
        PlayerIteratorMode mode = PlayerIteratorMode.All,
        Guid? excludedPlayerId = null)
    {
        _players = new Dictionary<Guid, Player>(players);
        _mode = mode;
        _excludedPlayerId = excludedPlayerId;
        _enumerator = _players.Values.GetEnumerator();

        Advance();
    }

    public bool HasNext()
    {
        return _hasNext;
    }

    public Player Next()
    {
        if (!_hasNext || _current is null)
            throw new InvalidOperationException("No more players.");

        Player player = _current;

        Advance();

        return player;
    }

    public void Reset()
    {
        _enumerator = _players.Values.GetEnumerator();

        Advance();
    }

    private void Advance()
    {
        _hasNext = false;
        _current = null;

        while (_enumerator.MoveNext())
        {
            Player player = _enumerator.Current;

            if (!Matches(player))
                continue;

            _current = player;
            _hasNext = true;
            return;
        }
    }

    private bool Matches(Player player)
    {
        if (player.Id == _excludedPlayerId)
            return false;

        return _mode switch
        {
            PlayerIteratorMode.All => true,
            PlayerIteratorMode.Alive => player.State == PlayerState.Alive,
            PlayerIteratorMode.Dead => player.State == PlayerState.Dead,
            PlayerIteratorMode.Bots => player is Bot,
            PlayerIteratorMode.Humans => player is not Bot,
            _ => throw new ArgumentOutOfRangeException(nameof(_mode)),
        };
    }
}
