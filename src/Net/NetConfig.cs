using Godot;

namespace AsteroidFactory.Net;

/// <summary>
/// Creates the network transport. ENet (direct IP) is used for development and LAN.
/// For the Steam release, swap in a Steam relay peer here (see docs/GAME_DESIGN.md,
/// "Networking"): everything else talks to Godot's MultiplayerAPI and will not change.
/// </summary>
public static class NetConfig
{
    public const int DefaultPort = 24750;
    public const int MaxPlayers = 4;

    public static Error Host(SceneTree tree, int port = DefaultPort)
    {
        var peer = new ENetMultiplayerPeer();
        var err = peer.CreateServer(port, MaxPlayers - 1);
        if (err == Error.Ok) tree.GetMultiplayer().MultiplayerPeer = peer;
        return err;
    }

    public static Error Join(SceneTree tree, string address, int port = DefaultPort)
    {
        var peer = new ENetMultiplayerPeer();
        var err = peer.CreateClient(address, port);
        if (err == Error.Ok) tree.GetMultiplayer().MultiplayerPeer = peer;
        return err;
    }

    public static void Offline(SceneTree tree) =>
        tree.GetMultiplayer().MultiplayerPeer = new OfflineMultiplayerPeer();
}
