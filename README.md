# Asteroid Factory (working title)

A chill, first-person factory-building game on huge asteroids, for 1–4 players in co-op.
Built with Godot 4.5 (C#). Release target: Steam.

## Getting started
1. Install the **.NET 8 SDK** and **Godot 4.5.x .NET edition** (the "mono"/C# download).
2. Open `project.godot` in Godot and press **Build**, then **Play** (F5).
3. Choose **Single player**, or **Host** on one PC and **Join** from another.
   To test co-op on one PC, run two copies: Debug → Customize Run Instances → 2 instances.

Controls: WASD move, Space jump, mouse look, 1–4 pick a building, R rotate, left click
place, right click remove, Esc frees the mouse.

Try it: put a **Miner** (2) on the grey ore patch near the start, point it east (R),
lay **Conveyors** (1) to a **Smelter** (3), then a conveyor into a **Storage** (4). Watch plates pile up.

## Docs
- [Design doc](docs/GAME_DESIGN.md): pillars, loop, co-op, architecture, roadmap, Steam checklist
- [Art pipeline](docs/ART_PIPELINE.md): Meshy → Blender → Godot
- [CLAUDE.md](CLAUDE.md): build/test commands and rules for working with Claude Code
