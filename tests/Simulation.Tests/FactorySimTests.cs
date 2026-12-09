using AsteroidFactory.Simulation;
using Xunit;

public class FactorySimTests
{
    // Asteroid guarantees an iron deposit centred on (6,-6) and copper on (-8,-4).
    private static readonly GridPos IronSpot = new(6, -6);

    private static FactorySim BuildIronLine(int seed = 42)
    {
        var sim = new FactorySim(seed);
        // Miner -> 2 conveyors -> smelter -> conveyor -> storage, all flowing east.
        Assert.True(sim.Apply(SimCommand.Place(1, IronSpot, BuildingKind.Miner, Dir.East)));
        Assert.True(sim.Apply(SimCommand.Place(1, new(7, -6), BuildingKind.Conveyor, Dir.East)));
        Assert.True(sim.Apply(SimCommand.Place(1, new(8, -6), BuildingKind.Conveyor, Dir.East)));
        Assert.True(sim.Apply(SimCommand.Place(1, new(9, -6), BuildingKind.Smelter, Dir.East)));
        Assert.True(sim.Apply(SimCommand.Place(1, new(10, -6), BuildingKind.Conveyor, Dir.East)));
        Assert.True(sim.Apply(SimCommand.Place(1, new(11, -6), BuildingKind.Storage, Dir.East)));
        return sim;
    }

    [Fact]
    public void Miner_needs_ore_underneath()
    {
        var sim = new FactorySim(42);
        Assert.Equal(Item.IronOre, sim.Asteroid.OreAt(IronSpot));
        Assert.False(sim.Apply(SimCommand.Place(1, new(0, 0), BuildingKind.Miner, Dir.North)));
    }

    [Fact]
    public void Cannot_place_on_occupied_cell()
    {
        var sim = new FactorySim(1);
        Assert.True(sim.Apply(SimCommand.Place(1, new(0, 0), BuildingKind.Conveyor, Dir.North)));
        Assert.False(sim.Apply(SimCommand.Place(2, new(0, 0), BuildingKind.Storage, Dir.North)));
    }

    [Fact]
    public void Production_line_makes_plates()
    {
        var sim = BuildIronLine();
        for (int i = 0; i < Content.TicksPerSecond * 60; i++) sim.Step();
        var storage = (Storage)sim.GetAt(new(11, -6))!;
        // One ore every 2 s and smelting takes 2 s, so roughly 28 plates in a minute.
        Assert.InRange(storage.Count(Item.IronPlate), 20, 30);
    }

    [Fact]
    public void Same_commands_give_same_state_on_every_peer()
    {
        var a = BuildIronLine();
        var b = BuildIronLine();
        for (int i = 0; i < 500; i++) { a.Step(); b.Step(); }
        Assert.Equal(a.Checksum(), b.Checksum());
    }

    [Fact]
    public void Snapshot_round_trip_keeps_simulating_identically()
    {
        var host = BuildIronLine();
        for (int i = 0; i < 333; i++) host.Step();

        // A player joins mid-game and receives a snapshot.
        var client = FactorySim.Load(host.Save());
        Assert.Equal(host.Checksum(), client.Checksum());

        for (int i = 0; i < 500; i++) { host.Step(); client.Step(); }
        Assert.Equal(host.Checksum(), client.Checksum());
    }

    [Fact]
    public void Commands_survive_serialization()
    {
        var cmd = SimCommand.Place(3, new(-5, 12), BuildingKind.Smelter, Dir.West);
        Assert.Equal(cmd, SimCommand.FromBytes(cmd.ToBytes()));
    }

    [Fact]
    public void Removing_a_building_frees_the_cell()
    {
        var sim = BuildIronLine();
        Assert.True(sim.Apply(SimCommand.Remove(2, new(8, -6))));
        Assert.Null(sim.GetAt(new(8, -6)));
        Assert.True(sim.Apply(SimCommand.Place(2, new(8, -6), BuildingKind.Conveyor, Dir.East)));
    }
}
