using Bomber.Application.Mediators;
using Bomber.Application.Publishers;
using Bomber.Application.Services.PowerUps;
using Bomber.Domain.Entities.Bots;
using Bomber.Domain.Maps;
using Bomber.Domain.Maps.TileTypes;
using Bomber.Domain.MapValidation;
using Bomber.Domain.Players;
using Bomber.Domain.PowerUps;

namespace Bomber.Application.Services;

public sealed class GameFacadeFactory
{
    private readonly GameEventPublisher _eventPublisher;

    Map _map;
    PlayerSystem _players;
    BombSystem _bombs;
    PowerUpManager _powerUps;

    public GameFacadeFactory(GameEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;

        _map = Map.CreateTestMap(Map.MapType.Classic);

        Console.WriteLine(
            $"[Flyweight] {_map.Width * _map.Height} map tiles share {TileTypeFactory.CachedCount} tile type objects");

        _powerUps = new PowerUpManager(_map, _eventPublisher);
        _players = new PlayerSystem(_map, _powerUps);

        var validationChain = new MapValidationChain();

        var expectedPlayers = _players.AllPlayers.Count;

        if (!validationChain.Validate(_map, expectedPlayers))
        {
            throw new InvalidOperationException("Map validation failed");
        }

        IBombMediator mediator = new BombMediator(_players, _map, _eventPublisher);
        _bombs = new BombSystem(_map, mediator);

        BotManager.Initialize(_map, _players.AllPlayers);
    }

    public GameFacade Create()
    {
        var game = new GameFacade(_map, _players, _bombs, _powerUps);

        BotManager.Instance.OnBombRequest += id => game.PlaceBomb(id, out _);
        BotManager.Instance.GetBombList = game.GetBombs;
        BotManager.Instance.GetPowerUpList = game.GetPowerUps;
        game.SetGame();

        return game;
    }
}