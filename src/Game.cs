using AsteroidFactory.Net;
using AsteroidFactory.Simulation;
using AsteroidFactory.UI;
using AsteroidFactory.World;
using Godot;

namespace AsteroidFactory;

/// <summary>
/// One play session on one asteroid. The node path (/root/Main/Game/...) must be the same
/// on every peer, because RPCs are addressed by node path.
/// </summary>
public partial class Game : Node3D
{
    public Session Session { get; private set; } = null!;
    private Node3D _players = null!;

    public override void _Ready()
    {
        Session = new Session { Name = "Session" };
        AddChild(Session);
        _players = new Node3D { Name = "Players" };
        AddChild(_players);

        Session.SimReady += OnSimReady;
        Multiplayer.PeerConnected += id => SpawnPlayer((int)id);
        Multiplayer.PeerDisconnected += id => _players.GetNodeOrNull(id.ToString())?.QueueFree();
        Multiplayer.ServerDisconnected += () => GetTree().ReloadCurrentScene();
    }

    /// <summary>Host / single player entry point.</summary>
    public void StartNew(int seed) => Session.StartAsHost(new FactorySim(seed));

    private void OnSimReady(FactorySim sim)
    {
        var asteroid = new AsteroidView { Name = "Asteroid" };
        AddChild(asteroid);
        asteroid.Build(sim.Asteroid);

        var factory = new FactoryView { Name = "Factory" };
        AddChild(factory);
        factory.Bind(Session);

        var hud = new Hud { Name = "Hud" };
        hud.Bind(Session);
        AddChild(hud);

        SpawnPlayer(Multiplayer.GetUniqueId());
    }

    private void SpawnPlayer(int peerId)
    {
        if (_players.HasNode(peerId.ToString())) return;
        var player = new Player.Player { Name = peerId.ToString() };
        player.SetMultiplayerAuthority(peerId);
        // Spread spawn points so co-op players do not land inside each other.
        player.Position = new Vector3((peerId % 4) * 1.5f - 2f, 1f, 3f);
        _players.AddChild(player);
    }
}
