using Bomber.Domain.Common;
using Bomber.Domain.Enums;
using Bomber.Domain.PowerUps;

namespace Bomber.Domain.Events;

public sealed record PowerUpPickupEvent(
    Guid Id,
    DateTimeOffset OccurredAt,
    Guid PlayerId,
    GridPosition Position,
    PowerUp PowerUp)
    : GameEvent(Id, OccurredAt);
