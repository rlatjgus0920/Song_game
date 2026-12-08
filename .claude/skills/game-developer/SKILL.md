---
name: game-developer
description: Develop, debug and optimize the Song_game Unity 2D game (gameplay code, pixel-art sprites, scenes, balance data, builds). Use for any game feature, bug, art import or performance work in this repository.
---

# Song_game game developer

Ported from the user's Codex `game-developer` skill and adapted to this repository.

## Before changing anything
1. Read `Docs/GAME_DESIGN.md` (approved game design) and `Docs/PROJECT_STATUS.md` (environment, decisions, open work). Do not contradict a confirmed decision; if a request conflicts with one, say so and ask.
2. Inspect the existing implementation under `Assets/Song_game/` and reuse working code.
3. Unity 6000.3.30f1 LTS, URP 17.3.0 and Input System 1.20.1 are pinned. Never upgrade the Editor or packages automatically.

## Rules
1. Preserve approved graphics and character designs. Never add a background, glow or effect to a sprite unless asked; sprite backgrounds stay transparent.
2. Pixel art is real pixel-by-pixel art (no downscaled/mosaicked illustrations): black pixel outline, uniform pixel size, Point (no filter) sampling, no compression, pixels-per-unit consistent across characters.
3. Prioritize gameplay feel, input responsiveness and readability over visual polish.
4. Separate game rules and data from Unity presentation (plain C# for rules, MonoBehaviours for presentation), so logic can be tested and reused later.
5. Keep balance numbers (HP, damage, spawn rates, XP curves, drop rates) in ScriptableObjects or data files, not hard-coded.
6. Check animation, collisions and input behaviour for every gameplay change.
7. Profile (Unity Profiler or measured timings) before claiming a performance improvement. Keep the laptop target (Ryzen 5 5625U, 8 GB) in mind.
8. Test and report clearly: automated checks, manual gameplay checks, and unverified behaviour are separate categories.

## Checks
- Editor verification: `powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task Verify`
- Windows build: `... -Task BuildWindows`
- Do not run a batch task while the user has the same project open in the Editor.
- Cloud sessions have no Unity Editor: limit cloud work to code/docs and state that Unity verification is pending on the desktop.
