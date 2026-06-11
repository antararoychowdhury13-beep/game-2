# Codex Prompt 05 — Add QA Guards for Cultural Content

Read AGENTS.md and docs/05_CONTENT_AND_CULTURAL_GUIDELINES.md.

Create a simple editor/developer validation utility that checks content JSON for:
- missing reviewStatus,
- directScripturalQuote true without sourceNotes,
- empty title/text fields,
- unknown mandala/level ids.

Do not judge culture automatically; only flag missing review metadata.
