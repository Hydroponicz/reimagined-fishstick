using System.Linq;
using System.Text;
using AsteroidFactory.Net;
using AsteroidFactory.Player;
using AsteroidFactory.Simulation;
using Godot;

namespace AsteroidFactory.UI;

/// <summary>Crosshair, selected building, controls and a production readout.</summary>
public partial class Hud : CanvasLayer
{
    private Session _session = null!;
    private Label _info = null!;
    private double _refresh;

    public void Bind(Session session) => _session = session;

    public override void _Ready()
    {
        var crosshair = new Label { Text = "+", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        crosshair.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(crosshair);

        _info = new Label { Position = new Vector2(16, 12) };
        _info.AddThemeFontSizeOverride("font_size", 18);
        _info.AddThemeColorOverride("font_shadow_color", Colors.Black);
        AddChild(_info);
    }

    public override void _Process(double delta)
    {
        if ((_refresh -= delta) > 0) return;
        _refresh = 0.25;

        var sb = new StringBuilder();
        var tool = GetTree().Root.FindChild("BuildTool", true, false) as BuildTool;
        if (tool != null)
            sb.AppendLine($"Building: {tool.Selected}  facing {tool.Facing}   [1-4] choose  [R] rotate  [LMB] place  [RMB] remove");
        sb.AppendLine("[WASD] move  [Space] jump  [Esc] free mouse");

        var sim = _session?.Sim;
        if (sim != null)
        {
            int players = Multiplayer.GetPeers().Length + 1;
            sb.AppendLine($"Players: {players}   Buildings: {sim.BuildingCount}   Tick: {sim.Tick}");
            var totals = sim.Buildings.OfType<Storage>()
                .SelectMany(s => s.Contents)
                .GroupBy(kv => kv.Key)
                .Select(g => $"{g.Key}: {g.Sum(kv => kv.Value)}");
            sb.AppendLine("Stored: " + string.Join("   ", totals));
            if (tool?.TargetCell is { } cell && sim.Asteroid.OreAt(cell) is var ore && ore != Item.None)
                sb.AppendLine($"Looking at {ore} deposit: place a Miner here");
        }
        _info.Text = sb.ToString();
    }
}
