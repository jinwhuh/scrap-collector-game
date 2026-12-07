# Scrap Collector: CS415 4-credit project

Unity 6 (6000.6), URP, Input System, C#. Windows desktop, keyboard + mouse.
Single-player 3D scavenging game: collect scrap in a scrapyard, deposit it at a collection
station before the timer runs out, and avoid security drones.

## Game design (from the graded proposal: implement all of it)

- **Actors:** scavenger (player), scrap pieces, collection station, repair kits, patrol drones,
  ranged drones (slower, shoot projectiles), stationary barriers.
- **Mechanics:** WASD movement; overhead camera; pick up scrap by touching it; carry max 5;
  each carried piece lowers movement speed; entering the station deposits all scrap and restores
  speed; Space drops carried scrap (can be picked up again); drones chase the player inside their
  detection radius and deal contact damage; repair kits restore 25% of max health.
- **Win/lose (user's change, 12/6):** endless stages. Each stage's station has a deposit quota that
  grows every stage (3, 5, 7…); meeting it starts the next stage. The timer resets each stage.
  Lose when the timer runs out or health reaches 0; the score is stages cleared. Only deposited scrap counts.
- **HUD:** health, time remaining, scrap carried, scrap deposited.
- **Roguelike element:** randomize scrap / drone / repair-kit placement each run.

## Project phases

Due **Wednesday 2026-12-09, 11:59pm**, submitted as one website URL. Rubric (90 pts): proposal 10,
functional game 10, creativity 20, all proposal actors 10, all proposal mechanics 10,
gameplay video 10, final report 30. The game must be 3D and use at least one Meshy mesh.
Build with placeholder cubes first; swap in Meshy meshes in Phase 4.

0. **Setup** (done): Unity CLI and plugin, `Docs/AI_Log.md`, git and GitHub.
1. **Scrapyard and player:** greybox scrapyard from simple shapes, stationary barriers that block
   movement, overhead camera that follows the player, WASD movement via the Input System.
2. **Core loop:** pick up scrap by touch (carry max 5), speed drops per carried piece, collection
   station zone deposits all scrap and restores speed, Space drops carried scrap (can be picked
   up again), timer, health, win/lose, end screen with restart, HUD (health, time, carried,
   deposited).
3. **Enemies and pickups:** patrol drone (patrols, chases inside detection radius, contact damage),
   ranged drone (slower, shoots projectiles), repair kit (+25% max health).
4. **Meshy assets:** the user generates meshes on meshy.ai (scrap variants, both drones, ideally
   repair kit and station). Claude helps import them into `Assets/Models/`: scale, pivot,
   colliders, replacing placeholders. Record the input type and problems in `AI_Log.md`.
5. **Creativity and polish (20 pts):** randomized placement each run (the promised Roguelike
   element), plus touches that make it its own game, such as scrap of different values, a drone
   alert state, sound and hit feedback.
6. **Build and test:** Windows build; play to a win and to both kinds of loss; check every actor
   and mechanic above against the proposal.
7. **Gameplay video** (user records): show every actor and mechanic, plus a win and a loss.
8. **Final report** (user writes, 1-2 page Google Doc, at least one paragraph each): intro (the
   game and tools, 3-4 sentences); design process and how the LLM helped; how Meshy worked
   (input type, problems); at least 3 major LLM tasks in separate paragraphs; overall feelings
   about working with an LLM. Claude may help draft it from `AI_Log.md`.
9. **Submit:** one URL (GitHub README or Drive folder) linking the proposal, report, video,
   Windows build, transcripts and AI log.

## AI-use log

`Docs/AI_Log.md` is required by the course. After finishing a game feature:
- Add a row to section 1 (leave Result blank; the user fills it in).
- Add every new script, prefab, material, scene or mesh to section 2 (AI-made assets).
- When the user reports something that needed fixing, append it to that task's
  "What had to be fixed" cell, after their own words, which stay unchanged.
Log only game-development work, not conversations about setup or process. Keep it brief.

## When the user says "wrap up this phase"

1. Make sure `Docs/AI_Log.md` has this phase's task rows and new assets (Result left blank).
2. Export this session's transcript (session export tool, "self"). Convert it to readable
   Markdown at `Docs/Transcripts/<YYYY-MM-DD>_<phase-name>/transcript.md`. The converter is in
   git history: `git show 71f6562:Docs/tools/Convert-Transcript.ps1`. Run it from a scratch
   folder, not the repo. Also copy the raw zip there as `session-export.zip` (gitignored).
3. Redact the user's email or any other personal info from `transcript.md` before saving.
4. Remind the user to test in Play Mode and fill in the Result column.
5. Give the git commands (below).

## Git: the user commits and pushes

Never run `git commit` or `git push`. Give the user the commands, each in its own powershell block:
`git add -A`, `git commit -m "<suggested message>"`, `git push`.
Remote: github.com/jinwhuh/scrap-collector-game (private, branch `main`). The repo-local
`user.email` is the GitHub noreply address; don't change it.

## Conventions

- Scripts go in `Assets/Scripts/`, prefabs in `Assets/Prefabs/`, Meshy imports in `Assets/Models/`.
- Use the new Input System (`InputSystem_Actions.inputactions`), not the legacy `Input` class.
- Drive and verify the Editor with the Unity CLI (`unity status`, `unity recompile`, etc.).
  The CLI is at `%LOCALAPPDATA%\Unity\bin\unity.exe` if `unity` is not on PATH.
- Never fill in the Result column or change the user's own notes in `Docs/` (appending reported fixes is fine).
