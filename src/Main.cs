using System;
using System.Linq;
using AsteroidFactory.Net;
using AsteroidFactory.Simulation;
using Godot;

namespace AsteroidFactory;

/// <summary>
/// Entry point: a bare-bones main menu (Single player / Host / Join).
/// Command line shortcuts for testing co-op on one machine:
///   godot -- --host            start hosting immediately
///   godot -- --join=127.0.0.1  join immediately
///   godot --headless -- --smoke-test   build a small factory, run it, check output, quit
/// </summary>
public partial class Main : Node
{
    private Control _menu = null!;

    public override void _Ready()
    {
        var args = OS.GetCmdlineUserArgs();
        if (args.Contains("--smoke-test")) { RunSmokeTest(); return; }
        if (args.Contains("--host")) { StartHost(); return; }
        if (args.FirstOrDefault(a => a.StartsWith("--join=")) is { } join) { StartJoin(join["--join=".Length..]); return; }
        BuildMenu();
    }

    private void BuildMenu()
    {
        _menu = new CenterContainer();
        _menu.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(_menu);

        var box = new VBoxContainer { CustomMinimumSize = new Vector2(320, 0) };
        _menu.AddChild(box);
        var title = new Label { Text = "ASTEROID FACTORY", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 36);
        box.AddChild(title);

        var solo = new Button { Text = "Single player" };
        solo.Pressed += StartSolo;
        box.AddChild(solo);

        var host = new Button { Text = $"Host co-op (port {NetConfig.DefaultPort})" };
        host.Pressed += StartHost;
        box.AddChild(host);

        var address = new LineEdit { Text = "127.0.0.1", PlaceholderText = "Host address" };
        box.AddChild(address);
        var join = new Button { Text = "Join" };
        join.Pressed += () => StartJoin(address.Text.Trim());
        box.AddChild(join);
    }

    private Game CreateGame()
    {
        _menu?.QueueFree();
        var game = new Game { Name = "Game" };
        AddChild(game);
        return game;
    }

    private void StartSolo()
    {
        NetConfig.Offline(GetTree());
        CreateGame().StartNew(seed: (int)(Time.GetUnixTimeFromSystem() % int.MaxValue));
    }

    private void StartHost()
    {
        var err = NetConfig.Host(GetTree());
        if (err != Error.Ok) { GD.PushError($"Could not host: {err}"); return; }
        CreateGame().StartNew(seed: (int)(Time.GetUnixTimeFromSystem() % int.MaxValue));
    }

    private void StartJoin(string address)
    {
        var err = NetConfig.Join(GetTree(), address);
        if (err != Error.Ok) { GD.PushError($"Could not join: {err}"); return; }
        CreateGame(); // The world appears when the host's snapshot arrives.
    }

    /// <summary>Headless check that the real game wiring runs: used by CI and by Claude Code.</summary>
    private async void RunSmokeTest()
    {
        NetConfig.Offline(GetTree());
        var game = CreateGame();
        game.StartNew(seed: 42);
        var s = game.Session;
        s.Request(SimCommand.Place(0, new GridPos(6, -6), BuildingKind.Miner, Dir.East));
        for (int x = 7; x <= 8; x++) s.Request(SimCommand.Place(0, new GridPos(x, -6), BuildingKind.Conveyor, Dir.East));
        s.Request(SimCommand.Place(0, new GridPos(9, -6), BuildingKind.Smelter, Dir.East));
        s.Request(SimCommand.Place(0, new GridPos(10, -6), BuildingKind.Conveyor, Dir.East));
        s.Request(SimCommand.Place(0, new GridPos(11, -6), BuildingKind.Storage, Dir.East));

        while (s.Sim!.Tick < Content.TicksPerSecond * 20)
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        var plates = ((Storage)s.Sim.GetAt(new GridPos(11, -6))!).Count(Item.IronPlate);
        GD.Print($"[SmokeTest] tick={s.Sim.Tick} buildings={s.Sim.BuildingCount} ironPlates={plates}");
        GetTree().Quit(plates > 0 && s.Sim.BuildingCount == 6 ? 0 : 1);
    }
}
