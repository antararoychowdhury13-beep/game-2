# Backlog and Roadmap — Ṛta Quest

# 27. Product Roadmap — Expanded


## 27.1 Phase 0 — Research and Production Foundation

Deliverables:
- Cultural research brief.
- Source boundary document.
- MVP scope.
- Moodboard.
- Content review workflow.
- Technical stack decision.
- Risk register.

Exit criteria:
- Cultural consultant identified.
- MVP levels approved.
- Art direction approved.
- Technical prototype plan approved.

## 27.2 Phase 1 — Codex/Developer Prototype

Deliverables:
- Unity repo scaffold.
- Core managers.
- Local save.
- Content JSON.
- One puzzle scene with placeholder assets.
- Basic UI flow.

Exit criteria:
- First Flame playable end-to-end.
- Progress persists.
- Wisdom card unlocks.

## 27.3 Phase 2 — Vertical Slice

Deliverables:
- Full Mandala 1.
- Five levels.
- Polished UI kit.
- Placeholder-to-final art replacement plan.
- First audio pass.
- Accessibility settings.
- Internal testing.

Exit criteria:
- 10 testers complete Mandala 1.
- No critical blockers.
- Cultural content placeholders clearly marked.

## 27.4 Phase 3 — Soft Launch Build

Deliverables:
- Mandalas 1–3.
- Daily Flame Quest.
- Premium unlock.
- Analytics.
- Crash reporting.
- Performance pass.

## 27.5 Phase 4 — Full Game

Deliverables:
- 10 Mandalas.
- 50 levels minimum.
- Full Codex.
- Localization.
- Store assets.
- Launch trailer.
- Cultural credits.
# 28. Risks, Pros, Cons, and Mitigation Plan — Expanded


## 28.1 Major Risks

| Risk | Severity | Mitigation |
|---|---:|---|
| Cultural misuse | High | expert review, conservative framing, no direct mantras in MVP |
| Gameplay becomes boring | High | spatial puzzles, tactile interactions, user testing |
| Too expensive to produce | High | vertical slice first, reusable systems |
| Too religious for casual users | Medium | frame as knowledge puzzle adventure |
| Too light for devotional users | Medium | optional Codex depth, respectful tone |
| Performance issues | Medium | mobile optimization from start |
| Codex overbuilds messy architecture | Medium | small tasks, AGENTS.md, acceptance criteria |
| Content errors | High | review status in schema |
| Monetization backlash | High | premium unlock, no sacred dark patterns |

## 28.2 Pros

- Unique category.
- Strong cultural foundation.
- Beautiful visual language.
- Expandable IP.
- Educational but emotional.
- Mobile session-friendly.
- Suitable for premium model.

## 28.3 Cons

- Requires sensitive review.
- High art/audio bar.
- Puzzles must be genuinely good.
- Needs careful positioning.
- Not ideal for aggressive free-to-play revenue.
# 29. Codex Implementation Backlog

| Epic | Name | Codex Task |
| --- | --- | --- |
| E1 | Repo and Unity project scaffold | Create folder structure, AGENTS.md, README, scenes, assembly definitions if needed. |
| E2 | Core data models | PlayerProfile, MandalaConfig, LevelConfig, WisdomCard, SaveData. |
| E3 | Local save system | Serialize save data to JSON, load/save/reset, versioning. |
| E4 | Content manager | Load JSON/ScriptableObject content and provide strings/cards/configs. |
| E5 | UI framework | Basic screen router, sacred UI components, buttons, panels. |
| E6 | Mandala map | Display Mandala 1 unlocked and progress ring. |
| E7 | Puzzle framework | IPuzzle interface, PuzzleManager, completion events. |
| E8 | Light alignment puzzle | Rotatable mirrors, beam segments, receiver, completion. |
| E9 | Wisdom card flow | Reward card unlock and Codex addition. |
| E10 | Accessibility settings | Large text, subtitles, reduced motion flags. |
| E11 | Audio manager | Volume sliders and SFX hooks. |
| E12 | Testing and acceptance | Unit tests where possible and manual QA checklist. |


## 29.1 Codex Prompt Strategy

Use the prompts in `codex_prompts/` one by one. Do not ask Codex to implement all epics in one run. After each run, ask it to:
1. summarize changed files,
2. run/build/test if possible,
3. list follow-up tasks,
4. avoid modifying cultural content beyond placeholders.

## 29.2 First Codex Prompt

```text
Read AGENTS.md and docs/01_EXPANDED_GDD.md. Build the Phase 1 Unity prototype foundation for Ṛta Quest. Create the folder structure, core C# data models, IPuzzle interface, GameStateManager, SaveManager, ContentManager, PuzzleManager, and a stub LightAlignmentPuzzleController. Do not add real Rig Veda verses or direct mantra text. Use placeholder content from docs/sample_content.json. Keep the architecture data-driven and mobile-first.
```


# 30. Definition of Done for MVP


MVP is done only when:

- The player can install/open the prototype.
- Splash → Prologue → First Flame → Wisdom Card → Mandala Map works.
- All five Mandala 1 levels are playable.
- Local progress persists.
- Codex shows unlocked wisdom cards.
- Settings persist.
- Mute mode works.
- Reduced motion setting affects major animations.
- No real sacred text appears without review.
- Cultural review placeholders are visible in content files.
- Code is organized according to AGENTS.md.
- README explains how to run the project.
- Build instructions exist for Android test build.
