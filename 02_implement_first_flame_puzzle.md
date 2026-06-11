# Codex Prompt 02 — Implement First Flame Puzzle

Read `AGENTS.md`, `docs/01_EXPANDED_GDD.md`, and `docs/04_PUZZLE_SYSTEM_SPEC.md`.

Implement the playable prototype for `m1_l1_first_flame`.

## Build

- Three rotatable mirrors.
- Segmented beam visualization using LineRenderer or placeholder geometry.
- Final flame bowl receiver.
- Long press to complete after alignment.
- Hint triggers.
- Completion event.
- Wisdom card unlock route stub.

## Acceptance Criteria

- Mirrors rotate with drag.
- Each mirror has target angle and threshold.
- Beam visual updates as alignment progresses.
- Flame bowl activates only when all mirrors aligned.
- Completion fires once.
- Progress is saved.
- No direct sacred text is added.
