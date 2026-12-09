using AsteroidFactory.Net;
using AsteroidFactory.Simulation;
using AsteroidFactory.World;
using Godot;

namespace AsteroidFactory.Player;

/// <summary>
/// Look at a grid cell, see a ghost of the building, click to place.
/// 1-4 choose the building, R rotates, left click places, right click removes.
/// Placement goes through the Session, so it works the same in single player and co-op.
/// </summary>
public partial class BuildTool : Node3D
{
    public const float Reach = 12f;
    private static readonly BuildingKind[] Hotbar =
        { BuildingKind.Conveyor, BuildingKind.Miner, BuildingKind.Smelter, BuildingKind.Storage };

    public BuildingKind Selected { get; private set; } = BuildingKind.Conveyor;
    public Dir Facing { get; private set; } = Dir.North;
    public GridPos? TargetCell { get; private set; }

    private Session _session = null!;
    private Node3D _ghost = null!;
    private StandardMaterial3D _ghostMaterial = null!;

    public override void _Ready()
    {
        _session = GetTree().Root.GetNode<Session>("Main/Game/Session");
        _ghostMaterial = new StandardMaterial3D
        {
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
        };
        RebuildGhost();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false } key && key.Keycode >= Key.Key1 && key.Keycode <= Key.Key4)
        {
            Selected = Hotbar[key.Keycode - Key.Key1];
            RebuildGhost();
        }
        else if (@event.IsActionPressed("rotate_building"))
        {
            Facing = Facing.RotateCw();
        }
        else if (Input.MouseMode == Input.MouseModeEnum.Captured && TargetCell is { } cell)
        {
            if (@event.IsActionPressed("place")) _session.Request(SimCommand.Place(0, cell, Selected, Facing));
            else if (@event.IsActionPressed("remove")) _session.Request(SimCommand.Remove(0, cell));
        }
    }

    public override void _Process(double delta)
    {
        TargetCell = FindTargetCell();
        var sim = _session.Sim;
        if (TargetCell is not { } cell || sim == null)
        {
            _ghost.Visible = false;
            return;
        }

        _ghost.Visible = true;
        _ghost.GlobalTransform = FactoryView.CellTransform(cell, Facing);
        bool ok = sim.CanPlace(cell, Selected);
        _ghostMaterial.AlbedoColor = ok ? new Color(0.3f, 1f, 0.5f, 0.4f) : new Color(1f, 0.3f, 0.3f, 0.4f);
    }

    /// <summary>Intersect the view ray with the ground plane (y = 0).</summary>
    private GridPos? FindTargetCell()
    {
        var origin = GlobalPosition;
        var dir = -GlobalBasis.Z;
        if (dir.Y > -0.02f) return null;
        float t = -origin.Y / dir.Y;
        if (t > Reach) return null;
        var hit = origin + dir * t;
        return new GridPos(Mathf.FloorToInt(hit.X), Mathf.FloorToInt(hit.Z));
    }

    private void RebuildGhost()
    {
        _ghost?.QueueFree();
        _ghost = BuildingVisuals.CreatePlaceholder(Selected);
        _ghost.TopLevel = true;
        foreach (var mesh in _ghost.FindChildren("*", nameof(MeshInstance3D), true, false))
        {
            var mi = (MeshInstance3D)mesh;
            mi.MaterialOverride = _ghostMaterial;
            mi.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        }
        AddChild(_ghost);
    }
}
