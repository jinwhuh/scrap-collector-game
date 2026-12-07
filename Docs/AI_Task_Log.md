# AI Task Log — Scrap Collector

How Claude Code (the LLM) did on each significant task. The **Result** column is filled in by me
after testing the work in Play Mode; Claude may draft the other columns but leaves Result blank.

**Result scale**
- **One-shot**: worked as asked on the first try, no changes needed
- **Minor fixes**: worked after small tweaks (values, a missed reference, one follow-up prompt)
- **Major fixes**: needed several rounds or significant rework by me or the LLM
- **Failed**: never worked through the LLM; I did it by hand or dropped it

| # | Date | Task | What I asked | Result | What had to be fixed | Transcript |
|---|------|------|--------------|--------|----------------------|------------|
| 0 | 2026-12-06 | Tool setup (Unity CLI, Unity plugin, pipeline package, project docs) | Install Unity CLI + Unity's Claude plugin, connect to the Editor, set up AI-use logging | | Claude's attempt to run the Unity CLI installer was blocked by Claude Code's permission check; I ran the installer by hand. Plugin, pipeline check, and Editor connection worked. | Transcripts/2026-12-06_setup/ |

## Notes for the report

Things worth mentioning in the report's "major tasks" paragraphs (bugs the LLM introduced,
fixes that took many tries, things it did surprisingly well):

- 
