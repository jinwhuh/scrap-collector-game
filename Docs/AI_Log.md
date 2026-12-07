# AI Use Log: Scrap Collector

## Hand-in checklist

From the Final Submission page (due Wed 12/9, submitted as one website URL).

- [x] Proposal (Google Doc, 10 pts)
- [ ] Game: Windows build with every actor and mechanic from the proposal (10 + 10 + 10 pts, plus 20 for creativity)
- [ ] Gameplay video showing every actor and mechanic (10 pts)
- [ ] Final report, 1–2 page Google Doc (30 pts): intro, design process, Meshy, 3+ LLM tasks in separate paragraphs, overall view
- [ ] GenAI records (this file): **1** transcripts, **2** AI-made asset list, **3** how the LLM did on each task
- [ ] Website URL linking all of the above

## 1. Tasks: how well did the LLM do? (requirement 3)

Result: **One-shot** / **Minor fixes** / **Major fixes** / **Failed**. I fill this in after testing.

| # | Date | Task | Result | What had to be fixed |
|---|------|------|--------|----------------------|
| 0 | 12/6 | Tool setup (Unity CLI, plugin, Editor connection) | | Claude Code's permission check blocked Claude from running the CLI installer; I ran it by hand. |
| 1 | 12/6 | Scrapyard greybox, WASD player movement, overhead follow camera | One-shot | |
| 2 | 12/6 | Scrap pickup on touch, carry max 5 with slowdown per piece, Space drops scrap, collection station deposits and restores speed | One-shot | |
| 3 | 12/6 | Endless stages: growing scrap quota (3, 5, 7…), per-stage timer, scrap respawned at random spots, game over on time-out with Restart button, HUD | Major fixes | include HUD with time, stage, quota, and carried. HUD text needed to be smaller and more polished; no start screen explaining the controls and objective. |
| 4 | 12/6 | Enemies and pickups: player health; patrol drones (wander, chase, contact damage); slower ranged drones that shoot; random barriers drones path around; repair kits (+25%); more drones each stage; health bar; game over at 0 health | Minor fixes| Patrol drone first rendered cyan (MaterialPropertyBlock); Claude switched to a per-drone material. Also fix drone give up range. Patrol drones too fast for the player, so player base speed raised from 6 to 7 (drone chase speed kept at 4.5) and drone give-up range cut from 14 to 12. Health bar had rounded, faded ends; should be a solid green rectangle. Patrol drone detection range raised from 9 to 10. |
| 5 | 12/6 | Random station: placed against a random wall at the start, player starts beside it; each new stage moves it to a different wall, and the stage banner says which wall; scrap spawns less often near the station and more often far away | Minor fixes | found that after a Restart the start screen was skipped on the next Play in the Editor (static flag kept between Play sessions); fixed. When the station moved each stage, the player stayed behind at the old station; the player should spawn next to the station every stage. |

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

## 3. Meshy notes (for the report)

For each mesh: text or image prompt, how many tries, and any problems (scale, textures, messy shape).

- 

## 4. Transcripts (requirement 1)

Exported chats, as readable Markdown:

- `Transcripts/2026-12-06_setup/transcript.md`: tool setup and project planning
- `Transcripts/2026-12-06_gameplay/transcript.md`: tasks 1–5 (movement, scrap loop, stages, drones, random station)
