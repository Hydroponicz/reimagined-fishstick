using AsteroidFactory.Simulation;
using Godot;

namespace AsteroidFactory.World;

/// <summary>
/// Makes the 3D node for a building. If an imported model exists at
/// res://assets/models/&lt;kind&gt;.glb (e.g. a cleaned-up Meshy export) it is used;
/// otherwise a primitive placeholder is built so the game is always playable.
///
/// Model conventions (see docs/ART_PIPELINE.md): origin at the centre of the footprint
/// on the ground, facing -Z (Godot forward), 1 unit = 1 metre, footprint 1x1 m for now.
/// A child node named "Spinner" is rotated while the machine is working.
/// </summary>
public static class BuildingVisuals
{
    public static Node3D Create(BuildingKind kind)
    {
        var path = $"res://assets/models/{kind.ToString().ToLowerInvariant()}.glb";
        if (ResourceLoader.Exists(path))
            return GD.Load<PackedScene>(path).Instantiate<Node3D>();
        return CreatePlaceholder(kind);
    }

    public static Node3D CreatePlaceholder(BuildingKind kind)
    {
        var root = new Node3D { Name = kind.ToString() };
        switch (kind)
        {
            case BuildingKind.Conveyor:
                root.AddChild(Box(new Vector3(0.9f, 0.15f, 1f), new Vector3(0, 0.075f, 0), new Color(0.25f, 0.27f, 0.3f)));
                root.AddChild(Box(new Vector3(0.15f, 0.02f, 0.4f), new Vector3(0, 0.16f, -0.15f), new Color(0.95f, 0.75f, 0.2f)));
                break;
            case BuildingKind.Miner:
                root.AddChild(Box(new Vector3(0.9f, 0.9f, 0.9f), new Vector3(0, 0.45f, 0), new Color(0.9f, 0.55f, 0.15f)));
                var spinner = new Node3D { Name = "Spinner", Position = new Vector3(0, 1.1f, 0) };
                spinner.AddChild(Box(new Vector3(0.7f, 0.12f, 0.12f), Vector3.Zero, new Color(0.3f, 0.3f, 0.32f)));
                root.AddChild(spinner);
                root.AddChild(Box(new Vector3(0.3f, 0.3f, 0.1f), new Vector3(0, 0.3f, -0.48f), new Color(0.2f, 0.2f, 0.2f)));
                break;
            case BuildingKind.Smelter:
                root.AddChild(Box(new Vector3(0.95f, 1.2f, 0.95f), new Vector3(0, 0.6f, 0), new Color(0.55f, 0.3f, 0.25f)));
                root.AddChild(Box(new Vector3(0.4f, 0.3f, 0.05f), new Vector3(0, 0.4f, -0.49f), new Color(1f, 0.5f, 0.1f), emissive: true));
                break;
            case BuildingKind.Storage:
                root.AddChild(Box(new Vector3(0.95f, 0.8f, 0.95f), new Vector3(0, 0.4f, 0), new Color(0.35f, 0.45f, 0.6f)));
                break;
        }
        return root;
    }

    public static Color ItemColor(Item item) => item switch
    {
        Item.IronOre => new Color(0.45f, 0.4f, 0.42f),
        Item.CopperOre => new Color(0.75f, 0.45f, 0.25f),
        Item.IronPlate => new Color(0.8f, 0.82f, 0.85f),
        Item.CopperPlate => new Color(0.95f, 0.6f, 0.35f),
        _ => Colors.Magenta,
    };

    private static MeshInstance3D Box(Vector3 size, Vector3 pos, Color color, bool emissive = false) => new()
    {
        Mesh = new BoxMesh { Size = size },
        Position = pos,
        MaterialOverride = new StandardMaterial3D
        {
            AlbedoColor = color,
            Roughness = 0.8f,
            EmissionEnabled = emissive,
            Emission = color,
            EmissionEnergyMultiplier = emissive ? 2f : 0f,
        },
    };
}
