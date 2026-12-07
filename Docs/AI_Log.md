# AI Use Log: Scrap Collector

## 1. Tasks: how well did the LLM do?

Result: **One-shot** / **Minor fixes** / **Major fixes** / **Failed**. I fill this in after testing.

| # | Date | Task | Result | What had to be fixed |
|---|------|------|--------|----------------------|
| 0 | 12/6 | Tool setup (Unity CLI, plugin, Editor connection) | | Claude Code's permission check blocked Claude from running the CLI installer; I ran it by hand. |
| 1 | 12/6 | Phase 1: scrapyard greybox, WASD player movement, overhead follow camera. New: `PlayerController.cs`, `OverheadCamera.cs`, `Scenes/Scrapyard.unity`, `Materials/` (Ground, Wall, Player) | | |
| 2 | 12/6 | Phase 2: scrap pickup on touch, carry max 5 with slowdown per piece, Space drops scrap, collection station deposits and restores speed. New: `PlayerInventory.cs`, `Scrap.cs`, `CollectionStation.cs`, `Prefabs/Scrap`, `Prefabs/CarriedScrap`, `Materials/` (Scrap, Station) | | |
| 3 | 12/6 | Endless stages: each stage has a scrap quota that grows (3, 5, 7…), a per-stage countdown timer, scrap respawned at random spots; game over when time runs out, with Restart button; HUD (stage, time, deposited/quota, carried). New: `StageManager.cs`, `Hud.cs` | | |

## 2. AI-made assets

| Asset | Tool | Notes / hand edits |
|-------|------|--------------------|
| | | |

## 3. Meshy notes

For each mesh: text or image prompt, how many tries, and any problems (scale, textures, messy shape).

- 

## Transcripts

Exported chats are in `Docs/Transcripts/`.
