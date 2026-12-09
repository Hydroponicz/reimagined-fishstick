using System;
using System.Collections.Generic;
using System.IO;

namespace AsteroidFactory.Simulation;

/// <summary>
/// The whole factory, as plain C# with no Godot dependency. It is deterministic:
/// the same starting state plus the same commands on the same ticks gives the same
/// result on every machine. That is what lets 4 players share one huge factory while
/// sending only player commands over the network, never per-item updates.
/// </summary>
public sealed class FactorySim
{
    public const int SaveVersion = 1;

    public Asteroid Asteroid { get; private set; }
    public long Tick { get; private set; }

    private readonly Dictionary<GridPos, Building> _byCell = new();
    private readonly SortedDictionary<int, Building> _byId = new();
    private int _nextId = 1;

    /// <summary>Raised after a building is added or removed, so the view can update.</summary>
    public event Action<Building>? BuildingAdded;
    public event Action<Building>? BuildingRemoved;

    public FactorySim(int seed) => Asteroid = new Asteroid(seed);

    public IEnumerable<Building> Buildings => _byId.Values;
    public int BuildingCount => _byId.Count;

    public Building? GetAt(GridPos p) => _byCell.GetValueOrDefault(p);

    public bool CanPlace(GridPos p, BuildingKind kind)
    {
        if (!Asteroid.InBounds(p) || _byCell.ContainsKey(p)) return false;
        if (kind == BuildingKind.Miner && Asteroid.OreAt(p) == Item.None) return false;
        return true;
    }

    /// <summary>Apply a command. Invalid commands are ignored the same way on every peer.</summary>
    public bool Apply(SimCommand cmd)
    {
        switch (cmd.Type)
        {
            case CommandType.Place:
                if (!CanPlace(cmd.Pos, cmd.Kind)) return false;
                AddBuilding(Create(cmd.Kind), _nextId++, cmd.Pos, cmd.Facing);
                return true;
            case CommandType.Remove:
                if (!_byCell.TryGetValue(cmd.Pos, out var b)) return false;
                _byCell.Remove(b.Pos);
                _byId.Remove(b.Id);
                BuildingRemoved?.Invoke(b);
                return true;
            default:
                return false;
        }
    }

    /// <summary>Advance one tick (1/20 s). Buildings update in Id order, which is identical everywhere.</summary>
    public void Step()
    {
        foreach (var b in _byId.Values) b.Tick(this);
        Tick++;
    }

    private void AddBuilding(Building b, int id, GridPos pos, Dir facing)
    {
        b.Id = id; b.Pos = pos; b.Facing = facing;
        _byCell[pos] = b;
        _byId[id] = b;
        BuildingAdded?.Invoke(b);
    }

    private static Building Create(BuildingKind kind) => kind switch
    {
        BuildingKind.Conveyor => new Conveyor(),
        BuildingKind.Miner => new Miner(),
        BuildingKind.Smelter => new Smelter(),
        BuildingKind.Storage => new Storage(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    // ---- Snapshots: used for save games and for players joining mid-session ----

    public byte[] Save()
    {
        using var ms = new MemoryStream();
        using (var w = new BinaryWriter(ms))
        {
            w.Write(SaveVersion);
            w.Write(Asteroid.Seed);
            w.Write(Tick);
            w.Write(_nextId);
            w.Write(_byId.Count);
            foreach (var b in _byId.Values)
            {
                w.Write(b.Id); w.Write((byte)b.Kind);
                w.Write(b.Pos.X); w.Write(b.Pos.Z); w.Write((byte)b.Facing);
                b.Write(w);
            }
        }
        return ms.ToArray();
    }

    public static FactorySim Load(byte[] data)
    {
        using var r = new BinaryReader(new MemoryStream(data));
        int version = r.ReadInt32();
        if (version != SaveVersion) throw new InvalidDataException($"Unsupported save version {version}");
        var sim = new FactorySim(r.ReadInt32()) { Tick = r.ReadInt64() };
        sim._nextId = r.ReadInt32();
        int count = r.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            int id = r.ReadInt32();
            var b = Create((BuildingKind)r.ReadByte());
            var pos = new GridPos(r.ReadInt32(), r.ReadInt32());
            sim.AddBuilding(b, id, pos, (Dir)r.ReadByte());
            b.Read(r);
        }
        return sim;
    }

    /// <summary>
    /// Cheap fingerprint of the whole state. Host and clients compare it now and then;
    /// a mismatch means a determinism bug (or a stale client that should resync).
    /// </summary>
    public ulong Checksum()
    {
        const ulong prime = 1099511628211UL;
        ulong h = 14695981039346656037UL;
        foreach (byte x in Save()) { h ^= x; h *= prime; }
        return h;
    }
}
