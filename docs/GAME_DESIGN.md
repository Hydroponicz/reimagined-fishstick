# Asteroid Factory — Design Doc (living document)

*Working title. Chill, first-person, 1–4 player co-op factory building on the asteroid that is about to hit Earth.*

## Pitch
A giant asteroid is on course for Earth. With a stack of government grants and enough money
for a few rockets, you and up to three friends launch mining gear to the rock itself, start
digging, and ship ore home for funding and research. Trip by trip, the shuttle runs become
automated cargo lines, and the factory grows until it does the impossible: **mass drivers
flinging mined rock off the asteroid push it off its collision course.** The factory saves the world.
No enemies, no fail states: just you, your friends, a soundtrack and a factory that must grow.

## Design pillars
Use these to settle every "should we add X?" question.

1. **Chill moment to moment.** No combat, no hunger, no punishing mechanics. Hazards
   (meteor showers, solar storms) are optional world settings and off by default. The one
   source of pressure is the asteroid countdown in **Hardcore** mode, which is a big,
   slow, shared goal you plan around, never a twitchy timer. **Relaxed** mode has no way to lose.
2. **The factory must grow.** There is always a visible next goal that needs *more*:
   more throughput, a new resource, a bigger asteroid. Numbers go up and you can see them
   go up (items/min readouts, a giant orbital progress bar).
3. **Better together, fine alone.** Everything is shared, nothing is role-locked, and no
   system needs a second player. Co-op makes things faster and funnier, not possible.
4. **Readable at a glance in first person.** Every machine shows its state from 20 m away
   (lights, spinning parts, steam). Belts show what they carry.

## Story and setting
- **The threat:** asteroid *(name TBD, e.g. "Goliath")*, a rock dozens of kilometres across,
  is on course for Earth. Too big to blow up and too big to nudge with one rocket.
- **The plan:** an international **Planetary Defense Coalition** (fictional; see "Naming"
  below) funds private crews to mine it. Ore shipped home pays for the program. Mining
  infrastructure on the rock becomes the means to move it.
- **The twist that ties the factory to the story:** throwing mass off an asteroid pushes it
  the other way. That's a real proposed deflection method (mass-driver propulsion). So the late
  game is literally "build enough throughput to steer a planet-killer". The more your factory
  makes, the more the projected impact path bends away from Earth on the big screen at
  Mission Control.
- **After the save:** the asteroid gets parked in a safe orbit and becomes your permanent
  base. Endless sandbox, plus new asteroids/moons to mine as updates.
- **Tone:** hopeful, a bit tongue-in-cheek (grant paperwork, PR-hungry sponsors, a mission
  controller who is way too excited about iron plates). Not grim. This is a chill game.

### Game modes: Hardcore (recommended) and Relaxed
Chosen when starting a new world. The menu shows Hardcore first, marked **Recommended**:
losing and starting over is part of the fun.

**Hardcore (recommended)**
- A real countdown to impact, measured in **in-game days** that pass only while the game is
  running (never while everyone is offline).
- Divert the asteroid before the countdown ends, or **it hits Earth and the run is over**.
  Give it a memorable ending: Mission Control's last broadcast, the impact seen from the
  asteroid, a run summary (items made, deflection reached, best moments), then "Try again".
- **One autosave per world, no manual saves or reloading old saves**, or losing doesn't mean
  anything. The save is deleted (or kept as a read-only "memorial") when Earth is destroyed.
- The whole crew wins or loses together.

**Relaxed**
- The impact date is story only and moves when you hit milestones. You can't lose. For players
  who just want to build, and for free play after a win.

**What makes restarting fun (this needs design, not just a mode flag)**
- **Runs need a sensible length.** Target ~6–12 hours for a first win, so a loss costs an
  evening or two rather than a month. Tune the countdown per difficulty (e.g. Generous /
  Standard / Tight).
- **Every run is different:** random asteroid seed (layout, deposits, rare minerals), random
  contract offers and sponsors, possibly a random "asteroid trait" (iron-rich, unstable spin,
  ice core) that changes the best strategy.
- **What you know carries over, not what you own.** Players get better at planning. Consider
  small meta-progression: cosmetics, a "PDC veteran" badge, extra starting-grant options
  unlocked by past runs. Avoid permanent power upgrades that make later runs trivial.
- **Near misses feel good:** show how close you got ("Deflection 87%, missed by 4 days") so
  people instantly want another go.
- **Readable pacing:** Mission Control shows "projected deflection at current throughput vs
  days left" so you always know if you're on track, early enough to fix it calmly.
- Later: weekly shared seed / leaderboard for fastest deflection, if players want it.

### Naming
Don't use NASA, ESA or other real agencies' names or logos: their branding rules don't
allow implied endorsement, and a fictional coalition is ours to shape. Candidates: Planetary
Defense Coalition (PDC), Global Impact Response Office, Project Bedrock. Sponsors can be
fictional companies with funny names (cosmetics on rockets = sponsor decals).

## Two places: Earth and the asteroid
**Earth Base (hub, small):** launch pad, Mission Control (contracts board, impact tracker),
R&D lab (spend research), hangar (rocket upgrades, cosmetics), a cafeteria for co-op hangouts.
Hand-built, cosy, mostly no factory building here. It is the "home" between trips.

**The asteroid (the factory):** where all the building happens, as already designed.

**Travel:** a launch is an event, not a chore. Board a rocket together, short launch sequence
(skippable after the first few), ~30–60 s of flight with a view out the window, landing.
During flight you can open the planner/research UI. Players can travel separately: one can be
on Earth spending research while others build.

## Core loop
1. **Fund** at Earth Base: accept a grant contract, buy/upgrade gear, load the rocket.
2. **Launch** to the asteroid, **land**, explore (low gravity) and find deposits.
3. **Build**: miners → belts → smelters → assemblers → higher-tier parts.
4. **Haul home**: load cargo into the rocket's hold and fly back. *(Early game: by hand.)*
5. **Get paid**: deliveries fill contracts → **Funding** (money) and **Research** points.
6. **Upgrade** the operation, and gradually **automate the haul** (see below).
7. **Deflect**: late game, mass drivers move the asteroid. The factory must grow.

### Automating the haul (the progression backbone)
Each step removes manual work and multiplies throughput, which is the "factory must grow" itch:
1. **Personal haul**: carry crates into the rocket hold, fly them home yourself.
2. **Cargo pad + loader**: belts fill the rocket automatically; you still fly it.
3. **Autopilot cargo rockets**: launch on a schedule when full; you never leave the rock.
4. **Orbital tether / cargo drones**: continuous delivery, rockets free for people.
5. **Mass driver**: fires processed cargo to Earth orbit *and* pushes the asteroid.
   Multiple drivers, aimed together = deflection. Endgame throughput goals live here.

## Economy
- **Funding** (money): earned from delivered goods and contract payouts. Buys rockets,
  machines, launch costs. Contracts are the "orders board": *"PDC: 200 iron plates, pays
  $X + 50 Research"*, *"Sponsor: 20 copper wire, logo on your rocket"*.
- **Research**: from contracts and from rare **samples** (new minerals found while exploring)
  that you carry home personally. Spent at the R&D lab on unlocks. Samples keep explorers
  happy, contracts keep builders happy.
- **No bankruptcy.** If you're broke, a basic free grant always covers one launch. In
  Hardcore, being broke costs you *time*, which is the real resource.
- Early trips must not feel grindy: aim for the first automation unlock after ~3–4 hauls.

## Progression (first pass)
| Phase | What you do | New stuff | Pulls you forward |
|---|---|---|---|
| 0 Grant | Earth tutorial, first launch | Starter rocket, miner, belts, smelter, crates | Land and mine first ore |
| 1 Prospector | Manual hauls | Storage, assembler, cargo hold upgrade | First contracts paid, first research |
| 2 Operation | Bigger lines, power | Solar, batteries, belt Mk2, cargo pad + loader | Rockets that load themselves |
| 3 Logistics | Automate the haul | Autopilot cargo rockets, splitters, lifts | Never fly cargo yourself again |
| 4 Orbital | Continuous supply | Tether / cargo drones, higher-tier parts | Unlock mass driver research |
| 5 Deflection | Steer the asteroid | Mass drivers, giant thrusters | Bend the impact path to 100% |
| Post-game | Sandbox | Park the asteroid, new rocks as updates | Mega-projects, cosmetics |

Ideas that fit the pillars: cosmetic unlocks (rocket paint, sponsor decals, suit colours),
photo mode, a "factory radio", a pet rover, Mission Control reacting to your milestones.

## Single player vs co-op
- **Shared world, shared unlocks, shared inventory network.** No "whose machine is this".
- **Solo pacing:** build drones (tier 1–2) that construct blueprints for you, so one
  player can build at the same scale as four. In co-op they are a nice bonus.
- **Co-op glue:** ping/marker system, blueprint sharing, player-coloured holograms showing
  what each player is placing, emotes, a shared "orders board" so people pick tasks naturally.
- **Split up or stick together:** one player can do the Earth run while others build; or
  everyone rides the rocket together for the launch moment, which is a great co-op beat.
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

**Earth and asteroid in one world.** Players can be in different places, so both sites
exist in the same Godot world far apart (e.g. Earth Base 100 km away on another axis), and
the simulation tracks both (rocket inventories, trips in progress, Earth contracts). Each player
only renders what's near them. A rocket trip is a sim object with a launch tick and arrival
tick, so it stays deterministic and in sync like everything else. The Hardcore countdown is
also sim state (impact tick), so every peer agrees on exactly when the game ends.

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
2. **Fun check:** the Earth ↔ asteroid loop: Earth Base greybox, rocket travel, cargo hold,
   Funding + Research, a contracts board, assemblers + 6–8 recipes, save/load, build menu.
   Countdown + game-over flow for Hardcore, so we can start tuning run length early. *Exit: is it fun for 1 hour solo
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
