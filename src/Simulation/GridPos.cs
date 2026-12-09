using System;

namespace AsteroidFactory.Simulation;

/// <summary>Direction on the build grid. North is -Z, matching Godot's forward.</summary>
public enum Dir : byte { North = 0, East = 1, South = 2, West = 3 }

public static class DirExt
{
    public static Dir RotateCw(this Dir d) => (Dir)(((int)d + 1) & 3);
    public static Dir Opposite(this Dir d) => (Dir)(((int)d + 2) & 3);

    public static GridPos Offset(this Dir d) => d switch
    {
        Dir.North => new GridPos(0, -1),
        Dir.East => new GridPos(1, 0),
        Dir.South => new GridPos(0, 1),
        _ => new GridPos(-1, 0),
    };
}

/// <summary>A cell on the asteroid's build grid. One cell is one metre.</summary>
public readonly record struct GridPos(int X, int Z)
{
    public static GridPos operator +(GridPos a, GridPos b) => new(a.X + b.X, a.Z + b.Z);
    public GridPos Step(Dir d) => this + d.Offset();
    public override string ToString() => $"({X},{Z})";
}
