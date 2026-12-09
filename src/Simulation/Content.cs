using System.Collections.Generic;

namespace AsteroidFactory.Simulation;

/// <summary>Item ids. 0 means "no item". Append new items at the end: ids are saved to disk.</summary>
public enum Item : ushort
{
    None = 0,
    IronOre = 1,
    CopperOre = 2,
    IronPlate = 3,
    CopperPlate = 4,
}

public enum BuildingKind : byte
{
    Conveyor = 1,
    Miner = 2,
    Smelter = 3,
    Storage = 4,
}

public sealed record Recipe(Item Input, int InputCount, Item Output, int OutputCount, int Ticks);

/// <summary>Static game data. Later this can move to resource files so it is easy to tweak.</summary>
public static class Content
{
    public const int TicksPerSecond = 20;

    public static readonly Dictionary<Item, Recipe> SmeltingByInput = new()
    {
        [Item.IronOre] = new Recipe(Item.IronOre, 1, Item.IronPlate, 1, Ticks: 40),
        [Item.CopperOre] = new Recipe(Item.CopperOre, 1, Item.CopperPlate, 1, Ticks: 40),
    };

    /// <summary>Footprint in cells (width along X, depth along Z) before rotation.</summary>
    public static (int W, int D) Footprint(BuildingKind kind) => kind switch
    {
        BuildingKind.Conveyor => (1, 1),
        BuildingKind.Miner => (1, 1),
        BuildingKind.Smelter => (1, 1),
        BuildingKind.Storage => (1, 1),
        _ => (1, 1),
    };
}
