# Asteroid Factory: notes for Claude Code

Godot 4.5 (.NET / C#, net8.0) first-person co-op factory game. Design: `docs/GAME_DESIGN.md`.
Art pipeline: `docs/ART_PIPELINE.md`.

## Commands
- Build: `dotnet build AsteroidFactory.csproj`
- Sim unit tests (no Godot needed): `dotnet test tests/Simulation.Tests`
- Headless smoke test of the real game: `godot --headless --path . -- --smoke-test` (exit code 0 = pass).
  Run `godot --headless --path . --import` once first on a fresh checkout.
- Co-op on one machine: `godot --path . -- --host` and `godot --path . -- --join=127.0.0.1`

Run the unit tests and the smoke test after changing anything in `src/`.

## Rules that must not break
- `src/Simulation` is **pure, deterministic C#**: no `using Godot`, no floats in game state,
  no `System.Random` (use `DeterministicRng`), no `DateTime`/timers, no iterating
  `Dictionary`/`HashSet` where order affects results (use `SortedDictionary` or Id order).
  Co-op relies on every peer computing the identical state. Add a test for any new building
  that checks `Checksum()` matches across two sims and survives `Save`/`Load`.
- Players change the factory **only** through `Session.Request(SimCommand)`. Never mutate
  `FactorySim` from views, UI or player code.
- Views (`src/World`) only read sim state.
- RPCs are addressed by node path: keep `/root/Main/Game/Session` and `/root/Main/Game/Players/<peerId>` identical on all peers.
- New `Item`/`BuildingKind` values go at the end (ids are saved). Bump `FactorySim.SaveVersion` when the save format changes.

## Adding a building
1. Add the `BuildingKind`, a `Building` subclass in `src/Simulation/Buildings.cs`, and the
   case in `FactorySim.Create`. Implement `Tick`, `TryAccept`, `Write`, `Read`.
2. Add a placeholder in `BuildingVisuals.CreatePlaceholder` (a Meshy model can replace it later).
3. Add it to the `BuildTool.Hotbar`.
4. Add tests.
