# Codex Prompt 04 — Implement Save and Progress

Read AGENTS.md and docs/02_TECHNICAL_ARCHITECTURE.md.

Implement local JSON save with:
- create default profile,
- save level completion,
- unlock wisdom card,
- persist settings,
- reset data in debug mode.

Acceptance:
- Save survives app restart.
- Corrupt/missing save recovers gracefully.
- Version field exists.
