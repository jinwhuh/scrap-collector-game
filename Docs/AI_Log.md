# AI Use Log: Scrap Collector

## Hand-in checklist

From the Final Submission page (due Wed 12/9, submitted as one website URL).

- [x] Proposal (Google Doc, 10 pts)
- [ ] Game: Windows build with every actor and mechanic from the proposal (10 + 10 + 10 pts, plus 20 for creativity)
- [ ] Gameplay video showing every actor and mechanic (10 pts)
- [ ] Final report, 1–2 page Google Doc (30 pts): intro, design process, Meshy, 3+ LLM tasks in separate paragraphs, overall view
- [ ] GenAI records (this file): **1** transcripts, **2** AI-made asset list, **3** how the LLM did on each task
- [ ] Website URL linking all of the above

## 1. Tasks: how well did the LLM do?

Result: **One-shot** / **Minor fixes** / **Major fixes** / **Failed**. I fill this in after testing.

| # | Date | Task | Result | What had to be fixed |
|---|------|------|--------|----------------------|
| 0 | 12/6 | Tool setup (Unity CLI, plugin, Editor connection) | | Claude Code's permission check blocked Claude from running the CLI installer; I ran it by hand. |
| 1 | 12/6 | Scrapyard greybox, WASD player movement, overhead follow camera | One-shot | |
| 2 | 12/6 | Scrap pickup on touch, carry max 5 with slowdown per piece, Space drops scrap, collection station deposits and restores speed | One-shot | |
| 3 | 12/6 | Endless stages: growing scrap quota (3, 5, 7…), per-stage timer, scrap respawned at random spots, game over on time-out with Restart button, HUD | Major fixes | include HUD with time, stage, quota, and carried. HUD text needed to be smaller and more polished; no start screen explaining the controls and objective. |
| 4 | 12/6 | Enemies and pickups: player health; patrol drones (wander, chase, contact damage); slower ranged drones that shoot; random barriers drones path around; repair kits (+25%); more drones each stage; health bar; game over at 0 health | Minor fixes| Patrol drone first rendered cyan (MaterialPropertyBlock); Claude switched to a per-drone material. Also fix drone give up range. Patrol drones too fast for the player, so player base speed raised from 6 to 7 (drone chase speed kept at 4.5) and drone give-up range cut from 14 to 12. Health bar had rounded, faded ends; should be a solid green rectangle. Patrol drone detection range raised from 9 to 10. |
| 5 | 12/6 | Random station: placed against a random wall at the start, player starts beside it; each new stage moves it to a different wall, and the stage banner says which wall; scrap spawns less often near the station and more often far away | Minor fixes | found that after a Restart the start screen was skipped on the next Play in the Editor (static flag kept between Play sessions); fixed. When the station moved each stage, the player stayed behind at the old station; the player should spawn next to the station every stage. |
| 6 | 12/7 | Import the 7 Meshy models (3 scrap variants, patrol drone, ranged drone, repair kit, station) and replace the placeholder shapes: materials, scale, orientation, colliders kept, random scrap variant per piece, ranged drone fires from its barrel, drones keep their texture until they spot the player | Minor fixes | Changing the drones' colour when they spot the player looked awkward and low quality; they should glow with a red light instead (now a pulsing red point light above each chasing drone). The scrap stacked on the player's back didn't match the scrap actually picked up (each carried piece now keeps its model, and dropped scrap comes back as the same models). |
| 7 | 12/7 | Junkyard look from two Asset Store packs: random junkyard obstacles (containers, dumpsters, generator, pallets, road block, barrels) with fitted colliders that drones path around; concrete fence along the walls; asphalt floor; Starter Assets character as the player with idle/walk/run animation and footstep sounds driven by our movement | One-shot | |

## 2. AI-made assets (requirement 2)

| Asset | Type | Tool | Task # | Notes / hand edits |
|-------|------|------|--------|--------------------|
| `PlayerController.cs` | Script | Claude Code | 1 | |
| `OverheadCamera.cs` | Script | Claude Code | 1 | |
| `Scenes/Scrapyard.unity` | Scene | Claude Code | 1–4 | Built by Claude through the Unity CLI |
| `Materials/` Ground, Wall, Player | Materials | Claude Code | 1 | |
| `PlayerInventory.cs` | Script | Claude Code | 2 | |
| `Scrap.cs` | Script | Claude Code | 2 | |
| `CollectionStation.cs` | Script | Claude Code | 2 | |
| `Prefabs/` Scrap, CarriedScrap | Prefabs | Claude Code | 2 | Placeholder cubes |
| `Materials/` Scrap, Station | Materials | Claude Code | 2 | |
| `StageManager.cs` | Script | Claude Code | 3, 4 | |
| `Hud.cs` | Script | Claude Code | 3, 4 | |
| `PlayerHealth.cs` | Script | Claude Code | 4 | |
| `Drone.cs` | Script | Claude Code | 4 | |
| `RangedDrone.cs` | Script | Claude Code | 4 | |
| `Projectile.cs` | Script | Claude Code | 4 | |
| `RepairKit.cs` | Script | Claude Code | 4 | |
| `Prefabs/` PatrolDrone, RangedDrone, Projectile, Barrier, RepairKit | Prefabs | Claude Code | 4 | Placeholder shapes until Meshy models |
| `Materials/` Barrier, RepairKit, RepairCross, Drone, RangedDrone, DroneDark, Projectile | Materials | Claude Code | 4 | |
| `Models/` ScrapGear, ScrapPipe, ScrapBattery, PatrolDrone, RangedDrone, RepairKit, CollectionStation (`.fbx` + `.png` texture) | Meshes | Meshy | 6 | Generated by me on meshy.ai |
| `Models/*/*.mat` (one per model) | Materials | Claude Code | 6 | URP Lit using the Meshy texture |
| `RandomVariant.cs` | Script | Claude Code | 6 | |
| `Prefabs/` Scrap, CarriedScrap, PatrolDrone, RangedDrone, RepairKit; station in `Scrapyard.unity` | Prefabs | Claude Code | 6 | Placeholder shapes replaced with Meshy models |
| `Prefabs/Obstacles/` Container, Dumpster, Generator, BagsOnPallet, PalletStack, RoadBlock, Barrels, BarrelsRusty | Prefabs | Claude Code | 7 | Wrap the pack's models with a fitted collider |
| `PlayerAnimator.cs` | Script | Claude Code | 7 | |
| `StageManager.cs` (random obstacle spawning) | Script | Claude Code | 7 | |
| Fence, floor and player character in `Scrapyard.unity` | Scene | Claude Code | 7 | Built from the third-party packs below |

### Third-party assets (not AI-made)

| Asset pack | Source | Used for |
|------------|--------|----------|
| RPG/FPS Game Assets for PC/Mobile (Industrial Set v2.0) | Unity Asset Store | Obstacles, concrete fence walls, asphalt floor texture. Its materials were switched to URP Lit by Claude |
| Starter Assets: First Person & Third Person Character Controllers | Unity Asset Store (Unity Technologies) | Player character model, animations, footstep sounds |

## 3. Meshy notes (for the report)

For each mesh: text or image prompt, how many tries, and any problems (scale, textures, messy shape).

Scrap Collection Station Prompt(3 tries):
- an industrial scrap collection bin station with a wide open top and metal loading platform, rusty yellow and grey, game asset, low poly, no base
- mechanical scrap collection station, with main platform accessible by foot on all four directions. 
- make it simpler, and no stairs, attached to floor

The other six used the prompts from Claude's guide (to check: replace any you changed, and add the number of tries):

| Mesh | Input | Prompt | Tries |
|------|-------|--------|-------|
| Scrap: gear | Text | a single rusty mechanical gear with chipped teeth, game asset, low poly, worn orange-brown metal, isolated object, no base | 1 |
| Scrap: pipe | Text | a short bent rusty metal pipe with a flange on one end, game asset, low poly, isolated, no base |1 |
| Scrap: battery | Text | an old industrial battery cell with dented casing and copper terminals, game asset, low poly, isolated, no base | 1|
| Patrol drone | Text | a small round hovering security drone, four rotors, single glowing red eye sensor on the front, light grey metal body, sci-fi, game asset, low poly, no base |1 |
| Ranged drone | Text | a bulky heavy security drone with a gun barrel mounted on the front, armored hexagonal body, light grey metal with yellow hazard stripes, game asset, low poly, no base | 1|
| Repair kit | Text | a compact green metal repair toolbox with a white cross on the lid, game asset, low poly, isolated, no base |1 |

Import problems seen in Unity (all 7 models):
- Every model came in about 1 unit across, so each needed its own scale (scrap ~1.1, drones 1.6, station 6).
- All rotated −90° on X (Blender's axis convention). They looked upright, but the gear stood on its edge and had to be laid flat to show its face from the overhead camera.
- The FBX's embedded material ("Material.001") was blank; the texture came as a separate PNG and had to be put into a new URP material by hand.
- Small, thin models (pipe, battery) were hard to see from the overhead camera at their first size and were scaled up.

## 4. Transcripts (requirement 1)

Exported chats, as readable Markdown:

- `Transcripts/2026-12-06_setup/transcript.md`: tool setup and project planning
- `Transcripts/2026-12-06_gameplay/transcript.md`: tasks 1–5 (movement, scrap loop, stages, drones, random station)
- `Transcripts/2026-12-07_meshy-assets/transcript.md`: tasks 6–7 (Meshy models, Asset Store junkyard and player character)
