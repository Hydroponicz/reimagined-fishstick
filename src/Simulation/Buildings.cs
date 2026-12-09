using System.Collections.Generic;
using System.IO;

namespace AsteroidFactory.Simulation;

/// <summary>
/// Base class for everything placed on the grid. Buildings must be deterministic:
/// integer maths only, no randomness, no wall-clock time, no Godot calls.
/// </summary>
public abstract class Building
{
    public int Id { get; internal set; }
    public GridPos Pos { get; internal set; }
    public Dir Facing { get; internal set; }
    public abstract BuildingKind Kind { get; }

    public GridPos Front => Pos.Step(Facing);

    /// <summary>Runs once per simulation tick, in ascending Id order.</summary>
    public virtual void Tick(FactorySim sim) { }

    /// <summary>Offer an item arriving from <paramref name="from"/>. Return true to take it.</summary>
    public virtual bool TryAccept(Item item, Dir from) => false;

    public virtual void Write(BinaryWriter w) { }
    public virtual void Read(BinaryReader r) { }

    /// <summary>Helper: hand an item to whatever building sits in front of this one.</summary>
    protected bool PushForward(FactorySim sim, Item item)
    {
        var target = sim.GetAt(Front);
        return target != null && target.TryAccept(item, Facing.Opposite());
    }
}

/// <summary>Moves one item at a time along its facing direction.</summary>
public sealed class Conveyor : Building
{
    /// <summary>Ticks for an item to cross one tile (20 ticks = 1 second).</summary>
    public const int TravelTicks = 10;

    public override BuildingKind Kind => BuildingKind.Conveyor;
    public Item Carrying { get; private set; }
    /// <summary>0..TravelTicks; used by the renderer to place the item along the belt.</summary>
    public int Progress { get; private set; }

    public override void Tick(FactorySim sim)
    {
        if (Carrying == Item.None) return;
        if (Progress < TravelTicks) { Progress++; return; }
        if (PushForward(sim, Carrying)) { Carrying = Item.None; Progress = 0; }
    }

    public override bool TryAccept(Item item, Dir from)
    {
        if (Carrying != Item.None || from == Facing) return false;
        Carrying = item;
        Progress = 0;
        return true;
    }

    public override void Write(BinaryWriter w) { w.Write((ushort)Carrying); w.Write(Progress); }
    public override void Read(BinaryReader r) { Carrying = (Item)r.ReadUInt16(); Progress = r.ReadInt32(); }
}

/// <summary>Extracts ore from the deposit under it and outputs to its front.</summary>
public sealed class Miner : Building
{
    public const int TicksPerOre = 40;

    public override BuildingKind Kind => BuildingKind.Miner;
    public int Timer { get; private set; }
    public Item Buffered { get; private set; }

    public override void Tick(FactorySim sim)
    {
        if (Buffered != Item.None)
        {
            if (PushForward(sim, Buffered)) Buffered = Item.None;
            return;
        }
        var ore = sim.Asteroid.OreAt(Pos);
        if (ore == Item.None) return;
        if (++Timer >= TicksPerOre) { Timer = 0; Buffered = ore; }
    }

    public override void Write(BinaryWriter w) { w.Write(Timer); w.Write((ushort)Buffered); }
    public override void Read(BinaryReader r) { Timer = r.ReadInt32(); Buffered = (Item)r.ReadUInt16(); }
}

/// <summary>Turns ore into plates. Accepts from any side except its output side.</summary>
public sealed class Smelter : Building
{
    public const int MaxInput = 10;

    public override BuildingKind Kind => BuildingKind.Smelter;
    public Item InputItem { get; private set; }
    public int InputCount { get; private set; }
    public Item OutputItem { get; private set; }
    public int OutputCount { get; private set; }
    public int Progress { get; private set; }

    public bool IsWorking => Progress > 0;

    public override bool TryAccept(Item item, Dir from)
    {
        if (from == Facing || !Content.SmeltingByInput.ContainsKey(item)) return false;
        if (InputCount > 0 && item != InputItem) return false;
        if (InputCount >= MaxInput) return false;
        InputItem = item;
        InputCount++;
        return true;
    }

    public override void Tick(FactorySim sim)
    {
        if (OutputCount > 0 && PushForward(sim, OutputItem))
        {
            if (--OutputCount == 0) OutputItem = Item.None;
        }

        if (InputCount == 0 || !Content.SmeltingByInput.TryGetValue(InputItem, out var recipe)) return;
        if (InputCount < recipe.InputCount) return;
        if (OutputCount > 0 && OutputItem != recipe.Output) return;
        if (OutputCount + recipe.OutputCount > MaxInput) return;

        if (++Progress >= recipe.Ticks)
        {
            Progress = 0;
            InputCount -= recipe.InputCount;
            if (InputCount == 0) InputItem = Item.None;
            OutputItem = recipe.Output;
            OutputCount += recipe.OutputCount;
        }
    }

    public override void Write(BinaryWriter w)
    {
        w.Write((ushort)InputItem); w.Write(InputCount);
        w.Write((ushort)OutputItem); w.Write(OutputCount); w.Write(Progress);
    }

    public override void Read(BinaryReader r)
    {
        InputItem = (Item)r.ReadUInt16(); InputCount = r.ReadInt32();
        OutputItem = (Item)r.ReadUInt16(); OutputCount = r.ReadInt32(); Progress = r.ReadInt32();
    }
}

/// <summary>Accepts anything from any side. The end of the line for now.</summary>
public sealed class Storage : Building
{
    public override BuildingKind Kind => BuildingKind.Storage;
    public SortedDictionary<Item, int> Contents { get; } = new();

    public override bool TryAccept(Item item, Dir from)
    {
        Contents[item] = Contents.GetValueOrDefault(item) + 1;
        return true;
    }

    public int Count(Item item) => Contents.GetValueOrDefault(item);

    public override void Write(BinaryWriter w)
    {
        w.Write(Contents.Count);
        foreach (var (item, n) in Contents) { w.Write((ushort)item); w.Write(n); }
    }

    public override void Read(BinaryReader r)
    {
        Contents.Clear();
        int count = r.ReadInt32();
        for (int i = 0; i < count; i++) Contents[(Item)r.ReadUInt16()] = r.ReadInt32();
    }
}
