using Bomber.Domain.Common;
using Bomber.Domain.Maps;

namespace Bomber.Domain.Entities.Bots
{
    public class BotStrategy
    {
        protected BotManager Manager => BotManager.Instance;
        protected Bot CurrentBot { private set; get; }

        private const float TILE_SIZE = 40f;
        private const float BOT_SIZE = 30f;
        private const float TILE_REACH_DISTANCE = 0.001f;

        private const float PATH_UPDATE_TIME = 1f;

        float pathUpdateTimer;

        BotPathIterator path = new(new Stack<GridPosition>());

        GridPosition currentGrid;
        GridPosition targetGrid;
        GridPosition nextGrid;

        public BotStrategy()
        {
            CurrentBot = null!;
            currentGrid = new(-1, -1);
            targetGrid = new(-1, -1);
            nextGrid = new(-1, -1);
        }

        public void SetBot(Bot bot)
        {
            CurrentBot = bot;
        }

        // Finish moving to the next tile center when changing strategies. Otherwise
        // every new strategy pulls a bot back toward the center of its current tile.
        public void ContinueMovementTowards(Position? previousTarget)
        {
            if (previousTarget is not Position target)
                return;

            GridPosition grid = GetGridPosition(CurrentBot.Position);
            Position center = Map.GridToWorldPosition(grid, BOT_SIZE);
            float dx = target.X - CurrentBot.Position.X;
            float dy = target.Y - CurrentBot.Position.Y;

            if (Math.Abs(dx) > TILE_REACH_DISTANCE)
            {
                if ((dx > 0 && CurrentBot.Position.X >= center.X - TILE_REACH_DISTANCE) ||
                    (dx < 0 && CurrentBot.Position.X <= center.X + TILE_REACH_DISTANCE))
                    grid = new(grid.X + Math.Sign(dx), grid.Y);
            }
            else if (Math.Abs(dy) > TILE_REACH_DISTANCE)
            {
                if ((dy > 0 && CurrentBot.Position.Y >= center.Y - TILE_REACH_DISTANCE) ||
                    (dy < 0 && CurrentBot.Position.Y <= center.Y + TILE_REACH_DISTANCE))
                    grid = new(grid.X, grid.Y + Math.Sign(dy));
            }
            else
                return;

            if (Manager.GameMap.IsWalkable(grid))
                nextGrid = grid;
        }

        public virtual void Update(float deltaTime)
        {
            if (CurrentBot.IsWinner)
            {
                ClearPath();
                Stop();
                return;
            }

            currentGrid = GetGridPosition(CurrentBot.Position);
            pathUpdateTimer -= deltaTime;

            if (!FindTarget(out GridPosition target))
            {
                ClearPath();
                targetGrid = new(-1, -1);
                Stop();
                return;
            }

            GridPosition newTargetGrid = target;

            bool targetMoved = newTargetGrid.X != targetGrid.X || newTargetGrid.Y != targetGrid.Y;
            bool hasWaypoint = nextGrid.X >= 0 && nextGrid.Y >= 0;
            bool pathBlocked = hasWaypoint && !IsSegmentWalkable(currentGrid, nextGrid);

            bool needsPath = targetMoved || pathUpdateTimer <= 0f || pathBlocked;

            bool waypointReached = hasWaypoint && IsAtGridCenter(nextGrid);
            bool canReplan = !hasWaypoint || pathBlocked || waypointReached ||
                (targetMoved && IsAtGridCenter(currentGrid));

            if (needsPath && canReplan)
            {
                UpdatePath(newTargetGrid);
                pathUpdateTimer = PATH_UPDATE_TIME;
            }

            Move();
        }

        public virtual float GetWeight()
        {
            return 0f;
        }

        protected virtual bool FindTarget(out GridPosition position)
        {
            position = new(-1, -1);
            return false;
        }

        void UpdatePath(GridPosition newTargetGrid)
        {
            currentGrid = GetGridPosition(CurrentBot.Position);
            targetGrid = newTargetGrid;

            if (!Manager.GameMap.IsWalkable(currentGrid) || !Manager.GameMap.IsWalkable(targetGrid))
            {
                ClearPath();
                return;
            }

            Stack<GridPosition> newPath = Manager.FindPath(currentGrid, targetGrid);

            if (newPath.Count == 0)
            {
                ClearPath();
                return;
            }

            path = new BotPathIterator(newPath);

            nextGrid = currentGrid;
        }

        bool IsSegmentWalkable(GridPosition start, GridPosition end)
        {
            if (start.X != end.X && start.Y != end.Y)
                return false;

            int dx = Math.Sign(end.X - start.X);
            int dy = Math.Sign(end.Y - start.Y);

            GridPosition position = start;

            while (true)
            {
                if (!Manager.GameMap.IsWalkable(position))
                    return false;

                if (position == end)
                    return true;

                position = new(position.X + dx, position.Y + dy);
            }
        }

        bool IsAtGridCenter(GridPosition position)
        {
            Position world = Map.GridToWorldPosition(position, BOT_SIZE);

            return Math.Abs(world.X - CurrentBot.Position.X) <= TILE_REACH_DISTANCE &&
                Math.Abs(world.Y - CurrentBot.Position.Y) <= TILE_REACH_DISTANCE;
        }

        public Position? GetMovementTarget()
        {
            if (nextGrid.X < 0 || nextGrid.Y < 0)
                return null;

            return Map.GridToWorldPosition(nextGrid, BOT_SIZE);
        }

        void ClearPath()
        {
            path = new BotPathIterator(new Stack<GridPosition>());
            nextGrid = new(-1, -1);
        }

        public List<GridPosition> GetRemainingPath()
        {
            List<GridPosition> positions = [];

            if (nextGrid.X >= 0 && nextGrid.Y >= 0)
                positions.Add(nextGrid);

            BotPathIterator iterator = path.Fork();

            while (iterator.HasNext())
                positions.Add(iterator.Next());

            return positions;
        }

        void Move()
        {
            while (nextGrid.X < 0 || nextGrid.Y < 0 || IsAtGridCenter(nextGrid))
            {
                if (!path.HasNext())
                {
                    nextGrid = new(-1, -1);
                    Stop();
                    return;
                }

                nextGrid = path.Next();
            }

            Position nextWorld = Map.GridToWorldPosition(nextGrid, BOT_SIZE);

            float dirX = nextWorld.X - CurrentBot.Position.X;
            float dirY = nextWorld.Y - CurrentBot.Position.Y;

            if (dirY < -TILE_REACH_DISTANCE)
                CurrentBot.SetInput(new(true, false, false, false));
            else if (dirY > TILE_REACH_DISTANCE)
                CurrentBot.SetInput(new(false, true, false, false));
            else if (dirX < -TILE_REACH_DISTANCE)
                CurrentBot.SetInput(new(false, false, true, false));
            else if (dirX > TILE_REACH_DISTANCE)
                CurrentBot.SetInput(new(false, false, false, true));
        }

        void Stop()
        {
            CurrentBot.VelocityX = 0f;
            CurrentBot.VelocityY = 0f;
            CurrentBot.SetInput(new(false, false, false, false));
        }

        private GridPosition GetGridPosition(Position pos)
        {
            float centerX = pos.X + BOT_SIZE / 2f;
            float centerY = pos.Y + BOT_SIZE / 2f;

            int gridX = (int)(centerX / TILE_SIZE);
            int gridY = (int)(centerY / TILE_SIZE);

            return new GridPosition(gridX, gridY);
        }
    }
}
