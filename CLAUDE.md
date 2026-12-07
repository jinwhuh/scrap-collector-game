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
- **Win/lose:** win by depositing the target amount of scrap; lose when the timer runs out or health
  reaches 0. Only deposited scrap counts.
- **HUD:** health, time remaining, scrap carried, scrap deposited.
- **Roguelike element:** randomize scrap / drone / repair-kit placement each run.

## AI-use logging (required by the course: do this every time)

The course grades documentation of how the LLM performed, so keep these files current:

1. **`Docs/AI_Assets.md`**: when you create a script or other asset, add a row for it. Leave
   "Hand edits" blank unless the user describes edits.
2. **`Docs/AI_Task_Log.md`**: when you finish a significant task (a feature or a major fix), add
   a draft row: date, task, what the user asked, and what had to be fixed during the session.
   **Always leave the Result column blank.** The user fills it in after testing in Play Mode.
   Remind the user to fill it in.
3. Note anything report-worthy (a bug you introduced, a fix that took several tries) under
   "Notes for the report" in the task log.

## Conventions

- Scripts go in `Assets/Scripts/`, prefabs in `Assets/Prefabs/`, Meshy imports in `Assets/Models/`.
- Use the new Input System (`InputSystem_Actions.inputactions`), not the legacy `Input` class.
- Drive and verify the Editor with the Unity CLI (`unity status`, `unity recompile`, etc.).
  The CLI is at `%LOCALAPPDATA%\Unity\bin\unity.exe` if `unity` is not on PATH.
- Never edit `Docs/` Result columns or the user's own notes.
