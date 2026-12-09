using System;
using System.Collections.Generic;
using System.IO;
using AsteroidFactory.Simulation;
using Godot;

namespace AsteroidFactory.Net;

/// <summary>
/// Owns the factory simulation and keeps it identical on every peer.
///
/// How it works ("host-driven lockstep"):
///  1. A player who wants to build sends a <see cref="SimCommand"/> to the host.
///  2. Every tick the host applies the queued commands, steps the sim, and broadcasts
///     "tick N: these commands". Clients do exactly the same on receipt.
///  3. A joining player gets one full snapshot, then follows the tick stream.
/// Network traffic is tiny and does not grow with factory size, so the factory can.
///
/// Single player uses the same path with Godot's offline peer, where we are always the host.
/// </summary>
public partial class Session : Node
{
    private const double TickSeconds = 1.0 / Content.TicksPerSecond;
    private const int ChecksumEveryTicks = 100;

    public FactorySim? Sim { get; private set; }
    public event Action<FactorySim>? SimReady;

    /// <summary>0..1 progress toward the next tick, for smooth rendering between ticks.</summary>
    public float TickFraction => (float)(_accumulator / TickSeconds);

    private readonly List<SimCommand> _pending = new();
    private readonly List<(long Tick, byte[] Commands)> _bufferedBeforeSnapshot = new();
    private double _accumulator;

    private bool IsHost => Multiplayer.IsServer();

    /// <summary>Host / single player: create a fresh asteroid (or load a save).</summary>
    public void StartAsHost(FactorySim sim)
    {
        Sim = sim;
        Multiplayer.PeerConnected += OnPeerConnected;
        SimReady?.Invoke(sim);
    }

    /// <summary>Ask for a change to the factory. Safe to call on any peer.</summary>
    public void Request(SimCommand cmd)
    {
        if (IsHost) _pending.Add(cmd with { PlayerId = Multiplayer.GetUniqueId() });
        else RpcId(1, MethodName.SubmitCommand, cmd.ToBytes());
    }

    public override void _Process(double delta)
    {
        if (Sim == null || !IsHost) return;
        _accumulator += delta;
        int steps = 0;
        while (_accumulator >= TickSeconds && steps < 5)
        {
            _accumulator -= TickSeconds;
            HostStep();
            steps++;
        }
        if (steps == 5) _accumulator = 0; // Way behind (e.g. a hitch): drop time rather than spiral.
    }

    private void HostStep()
    {
        var sim = Sim!;
        long tick = sim.Tick;
        var commands = _pending.ToArray();
        _pending.Clear();
        foreach (var c in commands) sim.Apply(c);
        sim.Step();

        if (Multiplayer.GetPeers().Length == 0) return;
        Rpc(MethodName.ReceiveTick, tick, Pack(commands));
        if (sim.Tick % ChecksumEveryTicks == 0)
            Rpc(MethodName.VerifyChecksum, sim.Tick, unchecked((long)sim.Checksum()));
    }

    private void OnPeerConnected(long id)
    {
        GD.Print($"[Session] Peer {id} joined, sending snapshot at tick {Sim!.Tick}");
        RpcId(id, MethodName.ReceiveSnapshot, Sim.Save());
    }

    // ---- RPCs. Reliable + ordered, so ticks always arrive in sequence. ----

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void SubmitCommand(byte[] data)
    {
        if (!IsHost) return;
        _pending.Add(SimCommand.FromBytes(data) with { PlayerId = Multiplayer.GetRemoteSenderId() });
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void ReceiveSnapshot(byte[] data)
    {
        Sim = FactorySim.Load(data);
        GD.Print($"[Session] Snapshot loaded at tick {Sim.Tick} with {Sim.BuildingCount} buildings");
        foreach (var (tick, commands) in _bufferedBeforeSnapshot) ApplyTick(tick, commands);
        _bufferedBeforeSnapshot.Clear();
        SimReady?.Invoke(Sim);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void ReceiveTick(long tick, byte[] commands)
    {
        if (Sim == null) _bufferedBeforeSnapshot.Add((tick, commands));
        else ApplyTick(tick, commands);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void VerifyChecksum(long tick, long checksum)
    {
        if (Sim == null || Sim.Tick != tick) return;
        if (unchecked((long)Sim.Checksum()) != checksum)
            GD.PushError($"[Session] DESYNC at tick {tick}. The sim is not deterministic somewhere.");
    }

    private void ApplyTick(long tick, byte[] commands)
    {
        var sim = Sim!;
        if (tick < sim.Tick) return; // Already included in the snapshot.
        if (tick > sim.Tick) GD.PushError($"[Session] Missed ticks: at {sim.Tick}, got {tick}");
        foreach (var c in Unpack(commands)) sim.Apply(c);
        sim.Step();
    }

    private static byte[] Pack(SimCommand[] commands)
    {
        if (commands.Length == 0) return Array.Empty<byte>();
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms))
        {
            w.Write(commands.Length);
            foreach (var c in commands) c.Write(w);
        }
        return ms.ToArray();
    }

    private static IEnumerable<SimCommand> Unpack(byte[] data)
    {
        if (data.Length == 0) yield break;
        using var r = new BinaryReader(new MemoryStream(data));
        int n = r.ReadInt32();
        for (int i = 0; i < n; i++) yield return SimCommand.Read(r);
    }
}
