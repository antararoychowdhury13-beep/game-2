# Technical Architecture — Ṛta Quest

# 22. Technical Architecture Recommendation — Expanded


## 22.1 Recommended Stack

Primary: Unity + C# for mobile game implementation.

Supporting:
- JSON or ScriptableObjects for content and configs.
- Firebase/Supabase later for cloud save and remote content.
- Local file save for MVP.
- Addressables later for asset bundles.
- Figma for UI specs.
- Blender for 3D assets.

## 22.2 Architecture Principles

- Data-driven levels.
- Separate puzzle logic from visuals.
- Use event-driven progress updates.
- Do not hardcode copy.
- Keep cultural content in reviewable JSON/ScriptableObjects.
- Keep accessibility settings centralized.
- Build for portrait mobile first.

## 22.3 Core Systems

| System | Responsibility |
|---|---|
| GameStateManager | app/session flow |
| SaveManager | local progress |
| ContentManager | loads copy/cards/configs |
| PuzzleManager | coordinates current puzzle |
| InteractionManager | handles touch/select/drag |
| AudioManager | music/SFX/voice settings |
| AccessibilityManager | applies accessibility settings |
| MandalaProgressManager | chapter and level state |
| UIManager | screens/overlays |
| AnalyticsService | event abstraction |
| LocalizationService | future language support |

## 22.4 Recommended Repo Structure

```text
rta-quest/
  AGENTS.md
  README.md
  docs/
    master-gdd.md
    technical-architecture.md
    ux-screen-spec.md
    content-guidelines.md
    puzzle-spec.md
  unity/
    Assets/
      RtaQuest/
        Scripts/
          Core/
          Puzzle/
          UI/
          Content/
          Audio/
          Save/
          Accessibility/
        Data/
          Content/
          Puzzles/
          Mandalas/
        Scenes/
        Prefabs/
        Materials/
        Audio/
  tests/
  tools/
```
# 23. Unity / Godot Implementation Approach — Expanded


## 23.1 Unity Preferred Approach

Use Unity for the main game because it supports cross-platform mobile deployment, 2.5D/3D scenes, lighting, particles, audio, and interaction systems.

## 23.2 Unity Scene Plan

- `00_Bootstrap`
- `01_SplashTitle`
- `02_Prologue`
- `03_MandalaMap`
- `04_PuzzleRoom_Agni_01`
- `05_Codex`
- `06_Settings`

For scalability, later puzzle rooms can load additively.

## 23.3 Unity Coding Standards

- Use C#.
- Keep MonoBehaviours thin.
- Put data in configs.
- Use interfaces for puzzle systems.
- Emit events for completion.
- Avoid static globals except service locator/bootstrap if needed.
- Name scripts clearly.

## 23.4 Godot Alternative

Godot can be considered for 2D/2.5D. If using Godot:
- Use scenes for each puzzle.
- Use GDScript resources for configs.
- Use exported Android builds for testing.
- Keep the same data model.

## 23.5 Codex Work Strategy

Give Codex small tasks:
1. Scaffold folder structure.
2. Create core models.
3. Implement save system.
4. Implement one puzzle controller.
5. Implement simple UI screens.
6. Add tests.
7. Add sample content.
8. Wire scene flow.
9. Optimize.
10. Repeat for next puzzle.

Do not ask Codex to build the whole game in one prompt.
