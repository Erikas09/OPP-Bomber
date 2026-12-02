using Bomber.Domain.Common;
using Bomber.Domain.Common.Interfaces;

namespace Bomber.Domain.Entities.Bots;

public sealed class BotPathIterator : IIterator<GridPosition>
{
    private readonly GridPosition[] _positions;
    private int _index;

    public BotPathIterator(Stack<GridPosition> path)
    {
        _positions = path.ToArray();
    }

    private BotPathIterator(GridPosition[] positions, int index)
    {
        _positions = positions;
        _index = index;
    }

    public bool HasNext()
    {
        return _index < _positions.Length;
    }

    public GridPosition Next()
    {
        if (!HasNext())
            throw new InvalidOperationException("No more path positions.");

        GridPosition position = _positions[_index];
        _index++;

        return position;
    }

    public void Reset()
    {
        _index = 0;
    }

    public BotPathIterator Fork()
    {
        return new BotPathIterator(_positions, _index);
    }
}
