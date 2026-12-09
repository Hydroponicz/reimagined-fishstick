# Asteroid Factory — Design Doc (living document)

*Working title. Chill, first-person, 1–4 player co-op factory building on huge asteroids.*

## Pitch
Land a small ship on a giant asteroid, find ore, and build a factory that grows from a
single miner to a sprawling, humming machine. Ship products into orbit to unlock new tech
and fly on to bigger, stranger asteroids. No enemies, no fail states: just you, your friends,
a soundtrack and a factory that must grow.

## Design pillars
Use these to settle every "should we add X?" question.

1. **Chill first.** No combat, no hunger, no timers, no losing progress. Hazards (meteor
   showers, solar storms) are optional world settings and off by default.
2. **The factory must grow.** There is always a visible next goal that needs *more*:
   more throughput, a new resource, a bigger asteroid. Numbers go up and you can see them
   go up (items/min readouts, a giant orbital progress bar).
3. **Better together, fine alone.** Everything is shared, nothing is role-locked, and no
   system needs a second player. Co-op makes things faster and funnier, not possible.
4. **Readable at a glance in first person.** Every machine shows its state from 20 m away
   (lights, spinning parts, steam). Belts show what they carry.

## Core loop
1. **Explore** the asteroid on foot (low gravity, floaty jumps, later a jetpack) and scan for deposits.
2. **Extract**: place miners on ore.
3. **Process**: belts → smelters → assemblers → higher-tier parts.
4. **Deliver** parts to the **Orbital Uplink** to fill milestone orders.
5. **Unlock** new machines, belt tiers, power, cosmetics.
6. **Expand**: the factory outgrows the asteroid's ore or needs a resource found
   elsewhere → fly the shared ship to a new, bigger asteroid. Old factories keep running
   and can feed the new one through orbital cargo links.

## Progression (first pass)
| Tier | Theme | New stuff | Goal that pulls you forward |
|---|---|---|---|
| 0 Landing | hand-craft | Miner, Belt, Smelter, Storage | First 50 iron plates |
| 1 Automation | basic lines | Assembler, Splitter, Belt Mk2 | Automate Gears + Wire |
| 2 Power | energy | Solar panel, Battery, Power poles | Power-limited production |
| 3 Logistics | scale | Belt Mk3, Lifts, Train/Rail-lite | 300 items/min of a mid part |
| 4 Orbital | ship | Uplink, Cargo drones, 2nd asteroid | Ship-part orders |
| 5+ Expansion | new rocks | Ice (water/fuel), Crystal (electronics), Metallic giants | Mega-project (a space station built from your output) |

Ideas that fit the pillars: cosmetic unlocks (ship paint, suit colours, machine skins),
photo mode, a "factory radio" with in-world speakers, pets (a little rover that follows you).

## Single player vs co-op
- **Shared world, shared unlocks, shared inventory network.** No "whose machine is this".
- **Solo pacing:** build drones (tier 1–2) that construct blueprints for you, so one
  player can build at the same scale as four. In co-op they are a nice bonus.
- **Co-op glue:** ping/marker system, blueprint sharing, player-coloured holograms showing
  what each player is placing, emotes, a shared "orders board" so people pick tasks naturally.
- **Drop-in/drop-out:** a joining player gets a snapshot and is playing in seconds (already
  how the networking works). The host's save is the world.

## Asteroid shape: flat plateaus, not spheres
Grids on spheres are a well-known pain (seams, distorted cells, belts that don't line up,
"which way is down" for players). Recommendation: each asteroid is a huge rock whose
*buildable surface* is a set of large, flat-ish plateaus with normal downward gravity. Space,
the asteroid's silhouette and other asteroids fill the sky, so it still feels like an asteroid.
Plateaus at different heights, linked by ramps and lifts, give the variety without sphere maths.

If later we want "walk all the way around", do it as a separate traversal feature (cave
tunnels, small round moonlets) rather than building the factory grid on a sphere.

## Art style: decide with a one-week style test
Not decided yet, and that's fine. Meshy changes what is cheap, so pick based on what it
produces *consistently*. Candidates:

| Style | Pros | Cons with Meshy |
|---|---|---|
| **Chunky stylized / "cozy sci-fi"** (bold shapes, flat or gradient colours, soft lighting) | Matches "chill", ages well, cheap to render (big factories!), easy to make consistent by overriding Meshy textures with one palette material | Need to restyle Meshy output (strip textures, simplify) |
| Toon / cel-shaded with outlines | Very readable in first person, distinctive in Steam screenshots | Outline shader + Meshy topology can artefact; needs cleanup |
| Semi-realistic PBR | Meshy's default output | Inconsistent between generations, heavy for 1000s of machines, competes with big-budget games |

**Recommendation:** start with chunky stylized + a shared palette texture. Do the style test
(docs/ART_PIPELINE.md): make the same 5 assets (miner, smelter, belt, astronaut, rock) in two
styles, drop them in the game, take screenshots, choose. Keep placeholders until then: the code
already swaps them for models automatically.

## Technical architecture
```
src/Simulation/   Pure C#, no Godot. The factory: grid, buildings, items, recipes, save/load.
src/Net/          Session (tick loop + RPCs), transport setup (ENet now, Steam later).
src/World/        Godot views: asteroid, building visuals, belt items (MultiMesh).
src/Player/       First-person controller, build tool.
src/UI/           HUD, menus.
tests/            xUnit tests for the simulation (run without Godot).
```

**Simulation/view split.** The factory lives in `FactorySim` as plain C# objects ticked 20
times a second. Godot nodes only *draw* it. This keeps it fast (no node per item), testable
without the engine, and saveable by serializing one object.

**Networking: host-driven lockstep.** Players send *commands* ("place smelter at 9,-6 facing
east") to the host. Each tick the host applies queued commands, steps the sim, and broadcasts
"tick N + commands". Clients run the identical sim. Consequences:
- Bandwidth is tiny and does **not** grow with factory size (unlike replicating every item).
- The sim must be **deterministic**: integer maths, ordered iteration, no `System.Random`,
  no floats, no wall-clock time. Tests and an in-game checksum check catch mistakes.
- Late join = send one snapshot (the same bytes as a save file).
- Player movement is separate and simple: each player owns their body and streams its pose.

**Scaling plan** (when factories get big): only tick buildings that can do something ("sleep"
idle machines), belts as segments instead of per-tile objects, chunked rendering with
MultiMesh per building type, LOD on Meshy models.

**Steam networking.** ENet (direct IP) is for development and LAN. For release use Steam
lobbies + Steam's relay networking (no port forwarding, invite via friends list). Options in C#:
GodotSteam (GDExtension, includes a `SteamMultiplayerPeer`) used through its community C#
bindings, or Steamworks.NET / Facepunch.Steamworks with a small custom `MultiplayerPeerExtension`.
Only `NetConfig.cs` should change; Session/Game code talks to Godot's MultiplayerAPI.
Evaluate both in milestone 3 and pick whichever is cleanest with current Godot.

## Milestones
1. **Vertical slice (now):** walk, place miner/belt/smelter/storage, 4-player LAN co-op. ✅ skeleton
2. **Fun check:** assemblers + 6–8 recipes, power, first Uplink order, save/load,
   belt corners/splitters, deconstruct refunds, build menu. *Exit: is it fun for 1 hour solo
   and with 2 friends?* Iterate here until yes.
3. **Steam co-op:** Steam lobbies/relay, invites, Steam Cloud saves. Art style decided; first
   Meshy machines in.
4. **Content & polish:** tiers 1–4, sound, music, onboarding, settings, controller support.
5. **Demo:** Steam page live (wishlists!), Steam Playtest, then Steam Next Fest demo.
6. **Early Access** release, then the expansion asteroids as updates.

## Steam release checklist (start early)
- Steamworks partner account (one-off $100 per app, recouped after $1,000 revenue).
- Store page up **as early as you have good screenshots**: wishlists drive launch visibility.
- **AI content disclosure:** Steam's content survey requires disclosing AI-generated content.
  Meshy models are pre-generated AI content, so disclose them. Keep a log of what was generated
  and how it was edited (docs/ART_PIPELINE.md). Re-read Meshy's and Valve's current terms before release.
- Steam Deck: controller support, readable UI at 1280×800, aim for "Verified".
- Achievements, Steam Cloud, rich presence ("Building on Asteroid 3 with 2 friends").
