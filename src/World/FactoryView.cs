using System.Collections.Generic;
using AsteroidFactory.Net;
using AsteroidFactory.Simulation;
using Godot;

namespace AsteroidFactory.World;

/// <summary>
/// Draws the simulation. It only reads sim state; it never changes it.
/// Items on belts are drawn with one MultiMesh, so thousands of items cost one draw call.
/// </summary>
public partial class FactoryView : Node3D
{
    private const int MaxVisibleItems = 20000;

    private Session? _session;
    private readonly Dictionary<int, Node3D> _nodes = new();
    private MultiMesh _items = null!;

    public static Transform3D CellTransform(GridPos cell, Dir facing) =>
        new(Basis.FromEuler(new Vector3(0, -Mathf.Pi / 2 * (int)facing, 0)), CellCenter(cell));

    public static Vector3 CellCenter(GridPos cell) => new(cell.X + 0.5f, 0, cell.Z + 0.5f);

    public void Bind(Session session)
    {
        _session = session;
        var sim = session.Sim!;
        foreach (var b in sim.Buildings) OnAdded(b);
        sim.BuildingAdded += OnAdded;
        sim.BuildingRemoved += OnRemoved;

        _items = new MultiMesh
        {
            TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
            UseColors = true,
            Mesh = new BoxMesh
            {
                Size = new Vector3(0.25f, 0.18f, 0.25f),
                Material = new StandardMaterial3D { VertexColorUseAsAlbedo = true, Roughness = 0.6f },
            },
            InstanceCount = MaxVisibleItems,
            VisibleInstanceCount = 0,
        };
        AddChild(new MultiMeshInstance3D { Name = "Items", Multimesh = _items });
    }

    public override void _ExitTree()
    {
        if (_session?.Sim is { } sim)
        {
            sim.BuildingAdded -= OnAdded;
            sim.BuildingRemoved -= OnRemoved;
        }
    }

    private void OnAdded(Building b)
    {
        var node = BuildingVisuals.Create(b.Kind);
        node.Transform = CellTransform(b.Pos, b.Facing);
        AddChild(node);
        _nodes[b.Id] = node;
    }

    private void OnRemoved(Building b)
    {
        if (_nodes.Remove(b.Id, out var node)) node.QueueFree();
    }

    public override void _Process(double delta)
    {
        if (_session?.Sim is not { } sim) return;

        float frac = _session.TickFraction;
        int n = 0;
        foreach (var b in sim.Buildings)
        {
            switch (b)
            {
                case Conveyor { Carrying: not Item.None } c when n < MaxVisibleItems:
                    // Slide from the back edge (-0.5) to the front edge (+0.5) of the tile.
                    float along = Mathf.Min(c.Progress + frac, Conveyor.TravelTicks) / Conveyor.TravelTicks - 0.5f;
                    var offset = c.Facing.Offset();
                    var pos = CellCenter(c.Pos) + new Vector3(offset.X * along, 0.26f, offset.Z * along);
                    _items.SetInstanceTransform(n, new Transform3D(Basis.Identity, pos));
                    _items.SetInstanceColor(n, BuildingVisuals.ItemColor(c.Carrying));
                    n++;
                    break;
                case Miner m when _nodes.TryGetValue(m.Id, out var node):
                    if (node.GetNodeOrNull<Node3D>("Spinner") is { } spinner && sim.Asteroid.OreAt(m.Pos) != Item.None && m.Buffered == Item.None)
                        spinner.RotateY((float)delta * 6f);
                    break;
            }
        }
        _items.VisibleInstanceCount = n;
    }
}
