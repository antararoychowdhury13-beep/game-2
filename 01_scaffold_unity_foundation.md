# Codex Prompt 01 — Scaffold Unity Foundation

Read `AGENTS.md` and `docs/01_EXPANDED_GDD.md`.

Build the Phase 1 Unity prototype foundation for `Ṛta Quest`.

## Scope

Create:
- folder structure under `Assets/RtaQuest/`
- C# data models:
  - PlayerProfile
  - SaveData
  - MandalaConfig
  - LevelConfig
  - WisdomCard
- systems:
  - GameStateManager
  - SaveManager
  - ContentManager
  - PuzzleManager
  - UIManager stub
  - AudioManager stub
  - AccessibilityManager stub
- puzzle foundation:
  - IPuzzle
  - PuzzleCompletionEmitter
  - LightAlignmentPuzzleController stub
  - RotatableMirror stub
  - LightReceiver stub

## Rules

- Do not add real Rig Veda verses or mantra text.
- Use sample placeholder content only.
- Keep all user-facing text data-driven.
- Make code simple and documented enough for a Unity developer.
- After implementation, summarize changed files and assumptions.

## Acceptance Criteria

- Project compiles.
- Core classes exist.
- SaveManager can create/load/save/reset local JSON.
- PuzzleController can emit completion event once.
- ContentManager can load a sample content JSON or ScriptableObject equivalent.
