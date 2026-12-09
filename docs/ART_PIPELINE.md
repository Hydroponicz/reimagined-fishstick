# Art pipeline: Meshy → Blender → Godot

## What to use Meshy for
**Good fit:** machines and their parts, props (crates, antennas, pipes), rocks and boulders,
the ship, decorative clutter, the astronaut (Meshy can also rig and animate humanoids).

**Poor fit, do another way:**
- Belts, rails, foundations, walls: must be exact sizes and tile perfectly. Model in Blender
  (simple boxes) or kitbash from Meshy parts.
- Terrain/asteroid surfaces: procedural in code (`AsteroidView.cs`).
- UI icons: render icons from the 3D models in Godot so they always match.

## Generating
1. Write a **style prompt suffix** once and reuse it on every prompt, so assets match. Example:
   `..., chunky stylized sci-fi industrial machine, simple bold shapes, clean hard surfaces, game asset, no background`.
2. Prefer image-to-3D from a consistent concept image when text-to-3D drifts.
3. Ask for low poly / use Meshy's remesh option. Budget: belt items < 300 tris, machines
   2–8k tris, hero ship / astronaut 10–20k.
4. Log every generation you keep in `docs/ai_asset_log.md` (prompt, date, what you changed).
   You need this for Steam's AI disclosure and it helps reproduce the style.

## Cleaning up (Blender)
1. Scale: **1 unit = 1 metre**. A 1×1 machine fits in a 1 m square footprint.
2. Origin at the **centre of the footprint, on the ground**.
3. The machine's **output side faces -Z in Godot**. glTF models usually face +Z, so if it
   comes in backwards, rotate 180° around up before export.
4. **Split moving parts into separate, named objects.** The game rotates a child named
   `Spinner` while a machine works. Add more names as features need them (`Light`, `Door`).
5. Textures: for the stylized look, replace Meshy textures with the shared palette material
   (a small gradient/colour-swatch texture), which keeps everything consistent and light.
6. Export **glTF Binary (.glb)**. Put raw downloads in `assets/_incoming/` (git-ignored) and
   finished files in `assets/models/`.

## Hooking up in Godot
Name the file after the building kind: `assets/models/miner.glb`, `smelter.glb`,
`conveyor.glb`, `storage.glb`. `BuildingVisuals.Create` picks it up automatically and falls
back to the placeholder if it is missing. No code change needed.

## Git
Binary assets are tracked with **Git LFS** (`.gitattributes`). Install it once:
`git lfs install`. GitHub's free LFS quota is small; if assets grow large, consider a paid
data pack or keeping raw source files out of the repo.

## Style test (do this before making lots of assets)
Make the same 5 assets (miner, smelter, belt, astronaut, boulder) in 2 candidate styles,
drop them in, take the same 3 screenshots for each, show friends, pick one. Budget: a week.
