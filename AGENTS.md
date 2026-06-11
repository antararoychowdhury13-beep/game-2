# AGENTS.md — Codex Instructions for Ṛta Quest

## Project Identity

This repository builds `Ṛta Quest: Hunt of the Hidden Hymns`, a premium mobile sacred knowledge puzzle game inspired by Vedic/Rig Veda themes.

## Absolute Cultural Rules

- Do not add direct Rig Veda verses, mantra text, or Sanskrit chants unless a reviewed content file explicitly provides them.
- Do not invent fake Sanskrit.
- Do not turn deities into combat powers, enemies, collectibles, or monetized power-ups.
- Use placeholder content with `reviewStatus: "pending"` for culturally sensitive content.
- Keep the tone calm, respectful, and educational.

## Technical Build Target

Primary implementation target: Unity + C# mobile-first portrait prototype.

## Architecture Rules

- Use data-driven configs for mandalas, levels, puzzles, copy, wisdom cards.
- Do not hardcode user-facing copy in MonoBehaviours.
- Keep puzzle logic separated from visual effects.
- Use interfaces for puzzle controllers.
- Use local JSON save for MVP.
- Keep accessibility settings centralized.
- Keep code readable and simple.

## First Phase Scope

Build only the foundation and Mandala 1 vertical slice. Do not attempt the full game until the foundation works.

## Required Systems

- GameStateManager
- SaveManager
- ContentManager
- PuzzleManager
- UIManager
- AudioManager
- AccessibilityManager
- IPuzzle interface
- LightAlignmentPuzzleController
- WisdomCard/Codex model

## Code Style

- C# classes use PascalCase.
- Private fields use camelCase or `_camelCase`, stay consistent.
- Public serialized fields should have clear headers/tooltips.
- Avoid large god classes.
- Prefer events for puzzle completion.
- Add comments only where they clarify intent.

## Testing / Validation

After coding, report:
1. Files changed.
2. How to run.
3. What remains stubbed.
4. Any assumptions.
5. Any cultural content that is placeholder-only.

## Do Not

- Do not add ads/loot boxes.
- Do not add combat.
- Do not add login requirement.
- Do not add real payment integration in Phase 1.
- Do not fetch external content at runtime in MVP.
