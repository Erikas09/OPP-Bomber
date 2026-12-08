using Bomber.Domain.Bombs;
using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.PowerUps;

namespace Bomber.Domain.Players;

public class Player
{
    public const float PlayerSize = 30f;

    private readonly int _initialLives;
    private readonly int _initialBombLimit;
    private readonly int _initialExplosionRadius;
    private readonly float _initialSpeed;

    public Guid Id { get; }

    public string Name { get; private set; }

    public Position Position { get; private set; }

    public int Lives { get; private set; }

    public int BombLimit { get; private set; }

    public int ExplosionRadius { get; private set; }

    public float Speed { get; private set; }

    public PlayerState State { get; private set; }
    public PlayerInput Input { get; private set; }
    public float VelocityX { get; set; }
    public float VelocityY { get; set; }

    public Direction MoveDirection { get; private set; } = Direction.Down;
    public bool IsMoving { get; private set; } = false;
    public bool IsWinner { get; set; } = false;

    public event Action OnDeath;

    /// <summary>Iškviečiamas, kai žaidėjas praranda gyvybę, bet dar lieka gyvas.</summary>
    public event Action<Player> OnLifeLost;

    public Player(
        Guid id,
        string name,
        Position position,
        int lives,
        int bombLimit,
        int explosionRadius,
        float speed)
    {

        Id = id;
        Name = name;
        Position = position;

        _initialLives = lives;
        _initialBombLimit = bombLimit;
        _initialExplosionRadius = explosionRadius;
        _initialSpeed = speed;

        Lives = lives;
        BombLimit = bombLimit;
        ExplosionRadius = explosionRadius;
        Speed = speed;

        State = PlayerState.Alive;
        Input = PlayerInput.None;

        OnDeath = () => { };
        OnLifeLost = _ => { };
    }

    public void Reset(Position position)
    {
        Position = position;
        Lives = _initialLives;
        BombLimit = _initialBombLimit;
        ExplosionRadius = _initialExplosionRadius;
        Speed = _initialSpeed;
        State = PlayerState.Alive;
        Input = PlayerInput.None;
        VelocityX = 0f;
        VelocityY = 0f;
        MoveDirection = Direction.Down;
        IsMoving = false;
        IsWinner = false;
    }

    public void SetInput(PlayerInput input)
    {
        Input = input;
        IsMoving = true;

        if (input.Up)
            MoveDirection = Direction.Up;
        else if (input.Down)
            MoveDirection = Direction.Down;
        else if (input.Left)
            MoveDirection = Direction.Left;
        else if (input.Right)
            MoveDirection = Direction.Right;
        else
            IsMoving = false;
    }

    public void MoveTo(Position position)
    {
        if (State == PlayerState.Dead)
            return;

        Position = position;
    }
    public void TakeDamage()
    {
        if (State == PlayerState.Dead)
            return;

        Lives--;

        if (Lives <= 0)
        {
            Lives = 0;
            State = PlayerState.Dead;
            OnDeath?.Invoke();
            return;
        }

        OnLifeLost?.Invoke(this);
    }

    // ===== Memento (Originator) =====

    /// <summary>Sukuria checkpoint'ą – momentinę žaidėjo būsenos kopiją.</summary>
    public IPlayerMemento SaveCheckpoint()
    {
        return new PlayerMemento(Id, Position, MoveDirection, BombLimit, ExplosionRadius, Speed);
    }

    /// <summary>
    /// Atkuria būseną iš checkpoint'o. Gyvybės (Lives) ir State neatkuriami –
    /// prarasta gyvybė lieka prarasta, grąžinama tik vieta ir statistika.
    /// </summary>
    public void RestoreCheckpoint(IPlayerMemento memento)
    {
        if (memento is not PlayerMemento snapshot || snapshot.PlayerId != Id)
            throw new ArgumentException("Checkpoint does not belong to this player.", nameof(memento));

        if (State == PlayerState.Dead)
            return;

        Position = snapshot.Position;
        MoveDirection = snapshot.MoveDirection;
        BombLimit = snapshot.BombLimit;
        ExplosionRadius = snapshot.ExplosionRadius;
        Speed = snapshot.Speed;

        VelocityX = 0f;
        VelocityY = 0f;
    }

    /// <summary>
    /// Memento – privati įdėtinė klasė. Jos laukus mato tik Player (Originator);
    /// visi kiti (Caretaker) ją mato tik per IPlayerMemento.
    /// </summary>
    private sealed class PlayerMemento : IPlayerMemento
    {
        public Guid PlayerId { get; }
        public DateTime CreatedAt { get; }

        public Position Position { get; }
        public Direction MoveDirection { get; }
        public int BombLimit { get; }
        public int ExplosionRadius { get; }
        public float Speed { get; }

        public PlayerMemento(
            Guid playerId,
            Position position,
            Direction moveDirection,
            int bombLimit,
            int explosionRadius,
            float speed)
        {
            PlayerId = playerId;
            CreatedAt = DateTime.UtcNow;
            Position = position;
            MoveDirection = moveDirection;
            BombLimit = bombLimit;
            ExplosionRadius = explosionRadius;
            Speed = speed;
        }
    }

    public void SetSpeed(float speed)
    {
        this.Speed = speed;
    }
    public float GetSpeed()
    {
        return this.Speed;
    }
    public void SetExplosionRadius(int radius)
    {
        this.ExplosionRadius = radius;
    }
    public int GetExplosionRadius()
    {
        return this.ExplosionRadius;
    }
    public void SetBombLimit(int limit)
    {
        this.BombLimit = limit;
    }
    public int GetBombLimit()
    {
        return this.BombLimit;
    }

    public bool HasPiercingBombs { get; set; }
    public bool HasMegaBlastBombs { get; set; }
    public bool HasRemoteDetonationBombs { get; set; }

    public bool TogglePiercingBombs() => HasPiercingBombs = !HasPiercingBombs;
    public bool ToggleMegaBlastBombs() => HasMegaBlastBombs = !HasMegaBlastBombs;
    public bool ToggleRemoteDetonationBombs() => HasRemoteDetonationBombs = !HasRemoteDetonationBombs;

    /// <summary>
    /// Composes a bomb wrapped with all decorators currently active for this player.
    /// Supports 3+ decorator layers (Piercing, MegaBlast, RemoteDetonation).
    /// </summary>
    public IBomb CreateDecoratedBomb(Guid bombId, GridPosition position)
    {
        // Base concrete component
        IBomb bomb = new Bomb(
            bombId,
            Id,
            position,
            ExplosionRadius,
            fuseSeconds: 3);

        // Decorator Layer 1: Piercing
        if (HasPiercingBombs)
        {
            bomb = new PiercingBombDecorator(bomb);
        }

        // Decorator Layer 2: Mega Blast (doubles the blast radius)
        if (HasMegaBlastBombs)
        {
            bomb = new MegaBlastBombDecorator(bomb, multiplier: 2);
        }

        // Decorator Layer 3: Remote Detonation (disables fuse timer, detonates on command)
        if (HasRemoteDetonationBombs)
        {
            bomb = new RemoteDetonationBombDecorator(bomb);
        }

        return bomb;
    }

    public bool PickUpPowerUp(PowerUp powerUp)
    {
        return powerUp.ApplyEffect(this);
    }
}
