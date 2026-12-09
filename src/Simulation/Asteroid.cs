namespace AsteroidFactory.Simulation;

/// <summary>
/// Deterministic description of an asteroid's surface: size and ore deposits.
/// Generated from a seed so every peer builds the identical asteroid.
/// </summary>
public sealed class Asteroid
{
    public int Seed { get; }
    /// <summary>Half-size of the buildable area in cells. The grid runs from -Radius to +Radius.</summary>
    public int Radius { get; }

    private readonly (int X, int Z, int R, Item Ore)[] _deposits;

    public Asteroid(int seed, int radius = 64)
    {
        Seed = seed;
        Radius = radius;
        var rng = new DeterministicRng((uint)seed);
        var deposits = new (int, int, int, Item)[8];
        for (int i = 0; i < deposits.Length; i++)
        {
            // Keep the first iron patch near the landing site so new players find it fast.
            int x = i == 0 ? 6 : rng.Range(-radius + 8, radius - 8);
            int z = i == 0 ? -6 : rng.Range(-radius + 8, radius - 8);
            int r = rng.Range(3, 7);
            var ore = i % 3 == 2 ? Item.CopperOre : Item.IronOre;
            if (i == 1) { x = -8; z = -4; ore = Item.CopperOre; }
            deposits[i] = (x, z, r, ore);
        }
        _deposits = deposits;
    }

    public bool InBounds(GridPos p) => p.X >= -Radius && p.X <= Radius && p.Z >= -Radius && p.Z <= Radius;

    public Item OreAt(GridPos p)
    {
        foreach (var (x, z, r, ore) in _deposits)
        {
            int dx = p.X - x, dz = p.Z - z;
            if (dx * dx + dz * dz <= r * r) return ore;
        }
        return Item.None;
    }

    public System.Collections.Generic.IEnumerable<(int X, int Z, int R, Item Ore)> Deposits => _deposits;
}

/// <summary>Small xorshift RNG. Never use System.Random in the sim: its output is not guaranteed stable.</summary>
public struct DeterministicRng
{
    private uint _state;
    public DeterministicRng(uint seed) => _state = seed == 0 ? 0x9E3779B9u : seed;

    public uint Next()
    {
        _state ^= _state << 13;
        _state ^= _state >> 17;
        _state ^= _state << 5;
        return _state;
    }

    /// <summary>Inclusive min, exclusive max.</summary>
    public int Range(int min, int max) => min + (int)(Next() % (uint)(max - min));
}
