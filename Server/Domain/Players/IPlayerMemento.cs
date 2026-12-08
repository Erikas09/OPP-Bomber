namespace Bomber.Domain.Players;

/// <summary>
/// Memento pattern – siauras (narrow) interfeisas, kurį mato Caretaker.
/// Atskleidžia tik metaduomenis; išsaugotos žaidėjo būsenos (pozicija, statistika)
/// pasiekti negalima – ji laikoma privačioje Player.PlayerMemento klasėje.
/// </summary>
public interface IPlayerMemento
{
    Guid PlayerId { get; }

    DateTime CreatedAt { get; }
}
