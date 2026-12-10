using Bomber.Domain.Common;
using Bomber.Domain.Common.Interfaces;

namespace Bomber.Domain.Entities.Bots;

public sealed class BotPathIterator : IIterator<GridPosition>
{
    private readonly Stack<GridPosition> _path;
    private Stack<GridPosition>.Enumerator _enumerator;

    private GridPosition? _previous;
    private GridPosition? _next;

    public BotPathIterator(Stack<GridPosition> path)
    {
        _path = path;
        Reset();
    }

    private BotPathIterator(BotPathIterator iterator)
    {
        _path = iterator._path;
        _enumerator = iterator._enumerator;
        _previous = iterator._previous;
        _next = iterator._next;
    }

    public bool HasNext()
    {
        return _next is not null;
    }

    public GridPosition Next()
    {
        if (_previous is null || _next is null)
            throw new InvalidOperationException("No more path positions.");

        GridPosition position = _next;

        int dx = position.X - _previous.X;
        int dy = position.Y - _previous.Y;

        Advance();

        while (_next is not null &&
            _next.X - position.X == dx &&
            _next.Y - position.Y == dy)
        {
            position = _next;
            Advance();
        }

        _previous = position;

        return position;
    }

    public void Reset()
    {
        _enumerator = _path.GetEnumerator();

        _previous = _enumerator.MoveNext() ? _enumerator.Current : null;
        Advance();
    }

    private void Advance()
    {
        _next = _enumerator.MoveNext() ? _enumerator.Current : null;
    }

    public BotPathIterator Fork()
    {
        return new BotPathIterator(this);
    }
}
