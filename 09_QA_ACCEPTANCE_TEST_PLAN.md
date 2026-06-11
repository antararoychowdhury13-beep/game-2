# Ṛta Quest — QA and Acceptance Test Plan

## 1. Smoke Test

- App launches.
- Splash appears.
- Title appears.
- Prologue can start.
- First puzzle scene loads.
- No critical console errors.

## 2. First-Time User Test

Steps:
1. Clear save data.
2. Launch app.
3. Complete onboarding.
4. Complete First Flame.
5. Unlock wisdom card.
6. Return to Mandala Map.
7. Close app.
8. Relaunch app.

Expected:
- Onboarding is not shown again unless reset.
- Progress persists.
- Wisdom card remains unlocked.
- Current level state is correct.

## 3. Puzzle Test: Light Alignment

- Mirrors rotate.
- Beam updates.
- Receiver activates only when aligned.
- Hold completes after required duration.
- Completion event fires once.
- Reset works.
- Replay works.

## 4. Accessibility Test

- Mute mode: puzzle still playable.
- Large text: clue remains readable.
- Reduced motion: major transitions are simplified.
- High contrast: text remains readable.
- Timing assist: hold/timing actions become easier.

## 5. Cultural Content Test

- Search all content files for direct scripture/mantra placeholders.
- Verify every cultural card has reviewStatus.
- Verify no fake Sanskrit is generated.
- Verify monetization copy avoids blessings/powers.

## 6. Performance Test

Target:
- 30 FPS minimum on mid-range Android.
- No long frame spikes during puzzle.
- Scene load under acceptable threshold for prototype.
- Particle count controlled.

## 7. Regression Checklist

Run after every major Codex task:
- Project compiles.
- Save still works.
- First puzzle still completes.
- Settings still persist.
- No hardcoded sacred content added.
