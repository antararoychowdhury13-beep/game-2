# Mandala 1 — First Five Levels Detailed Build Specs

These are the production-level specifications for the MVP vertical slice.

# Level 1: The First Flame

## Level ID
`m1_l1_the_first_flame`

## Purpose
This level advances Mandala 1 by teaching one puzzle concept while preserving the sacred calm of the Agni realm.

## Narrative Beat
The Seeker learns that flame is not simply fire; it is attention, orientation, and the first sign that the hidden path can be restored.

## Player Objective
Rotate three mirrors to guide dawn light into an unlit flame bowl.

## Environment
- Sandstone chamber variation.
- Copper object focus.
- Warm dawn light.
- Central mandala floor motif.
- Minimal UI during active puzzle.
- One palm-leaf clue object.
- One reward anchor.

## Required Interactables
- Primary puzzle object.
- Secondary environment response object.
- Clue trigger.
- Hint trigger.
- Reward object.

## Puzzle Flow
1. Player enters room.
2. Camera settles.
3. Vāk clue appears.
4. First interactable glows softly after idle.
5. Player manipulates object.
6. Environment reacts immediately.
7. Puzzle reaches partial state.
8. Hint becomes available.
9. Player completes final arrangement.
10. Success animation plays.
11. Wisdom card unlocks.
12. Map progress updates.

## Difficulty Tuning
- No timer.
- Allow unlimited attempts.
- Use soft snapping near correct answer.
- Provide first hint after 45 seconds idle.
- Provide second hint after 2 wrong patterns or 90 seconds.
- Puzzle should take 2–6 minutes.

## Data Config
```json
{
  "id": "m1_l1_the_first_flame",
  "mandalaId": "mandala_01",
  "title": "The First Flame",
  "difficulty": 1,
  "allowReset": true,
  "allowHints": true,
  "allowSkipAfterAttempts": 6,
  "rewardCardId": "agni_card_01",
  "reviewStatus": "safe_original_game_copy"
}
```

## UI Copy
- Opening clue: “The flame waits where attention gathers.”
- Practical hint: “Look for the object that changes the path of light.”
- Success: “Another ember returns to the mandala.”

## Art Notes
- Use visual differences from other levels but keep the same realm identity.
- Each level needs one unique hero silhouette so users remember it.
- Avoid visual clutter; puzzle objects must be instantly findable.

## Audio Notes
- Subtle fire crackle.
- Copper touch tone.
- Low warm drone.
- Soft success swell.
- No direct mantra audio.

## Accessibility
- Works muted.
- Works without color-only distinction.
- Reduced motion replaces camera movement with fade.
- Large-text mode keeps clue readable.
- Reset is always available.

## Acceptance Criteria
- Level starts from Mandala Map.
- Level can be completed and replayed.
- Reward is unlocked exactly once.
- Save file updates correctly.
- Hint ladder works.
- No unreviewed sacred text is introduced.
- Placeholder assets can be replaced without rewriting puzzle logic.

# Level 2: The Copper Angle

## Level ID
`m1_l2_the_copper_angle`

## Purpose
This level advances Mandala 1 by teaching one puzzle concept while preserving the sacred calm of the Agni realm.

## Narrative Beat
The Seeker learns that flame is not simply fire; it is attention, orientation, and the first sign that the hidden path can be restored.

## Player Objective
Learn that reflection angle matters by using two movable light surfaces.

## Environment
- Sandstone chamber variation.
- Copper object focus.
- Warm dawn light.
- Central mandala floor motif.
- Minimal UI during active puzzle.
- One palm-leaf clue object.
- One reward anchor.

## Required Interactables
- Primary puzzle object.
- Secondary environment response object.
- Clue trigger.
- Hint trigger.
- Reward object.

## Puzzle Flow
1. Player enters room.
2. Camera settles.
3. Vāk clue appears.
4. First interactable glows softly after idle.
5. Player manipulates object.
6. Environment reacts immediately.
7. Puzzle reaches partial state.
8. Hint becomes available.
9. Player completes final arrangement.
10. Success animation plays.
11. Wisdom card unlocks.
12. Map progress updates.

## Difficulty Tuning
- No timer.
- Allow unlimited attempts.
- Use soft snapping near correct answer.
- Provide first hint after 45 seconds idle.
- Provide second hint after 2 wrong patterns or 90 seconds.
- Puzzle should take 2–6 minutes.

## Data Config
```json
{
  "id": "m1_l2_the_copper_angle",
  "mandalaId": "mandala_01",
  "title": "The Copper Angle",
  "difficulty": 2,
  "allowReset": true,
  "allowHints": true,
  "allowSkipAfterAttempts": 7,
  "rewardCardId": "agni_card_02",
  "reviewStatus": "safe_original_game_copy"
}
```

## UI Copy
- Opening clue: “The flame waits where attention gathers.”
- Practical hint: “Look for the object that changes the path of light.”
- Success: “Another ember returns to the mandala.”

## Art Notes
- Use visual differences from other levels but keep the same realm identity.
- Each level needs one unique hero silhouette so users remember it.
- Avoid visual clutter; puzzle objects must be instantly findable.

## Audio Notes
- Subtle fire crackle.
- Copper touch tone.
- Low warm drone.
- Soft success swell.
- No direct mantra audio.

## Accessibility
- Works muted.
- Works without color-only distinction.
- Reduced motion replaces camera movement with fade.
- Large-text mode keeps clue readable.
- Reset is always available.

## Acceptance Criteria
- Level starts from Mandala Map.
- Level can be completed and replayed.
- Reward is unlocked exactly once.
- Save file updates correctly.
- Hint ladder works.
- No unreviewed sacred text is introduced.
- Placeholder assets can be replaced without rewriting puzzle logic.

# Level 3: The Ember Path

## Level ID
`m1_l3_the_ember_path`

## Purpose
This level advances Mandala 1 by teaching one puzzle concept while preserving the sacred calm of the Agni realm.

## Narrative Beat
The Seeker learns that flame is not simply fire; it is attention, orientation, and the first sign that the hidden path can be restored.

## Player Objective
Trace a glowing ember line through floor channels without breaking continuity.

## Environment
- Sandstone chamber variation.
- Copper object focus.
- Warm dawn light.
- Central mandala floor motif.
- Minimal UI during active puzzle.
- One palm-leaf clue object.
- One reward anchor.

## Required Interactables
- Primary puzzle object.
- Secondary environment response object.
- Clue trigger.
- Hint trigger.
- Reward object.

## Puzzle Flow
1. Player enters room.
2. Camera settles.
3. Vāk clue appears.
4. First interactable glows softly after idle.
5. Player manipulates object.
6. Environment reacts immediately.
7. Puzzle reaches partial state.
8. Hint becomes available.
9. Player completes final arrangement.
10. Success animation plays.
11. Wisdom card unlocks.
12. Map progress updates.

## Difficulty Tuning
- No timer.
- Allow unlimited attempts.
- Use soft snapping near correct answer.
- Provide first hint after 45 seconds idle.
- Provide second hint after 2 wrong patterns or 90 seconds.
- Puzzle should take 2–6 minutes.

## Data Config
```json
{
  "id": "m1_l3_the_ember_path",
  "mandalaId": "mandala_01",
  "title": "The Ember Path",
  "difficulty": 3,
  "allowReset": true,
  "allowHints": true,
  "allowSkipAfterAttempts": 8,
  "rewardCardId": "agni_card_03",
  "reviewStatus": "safe_original_game_copy"
}
```

## UI Copy
- Opening clue: “The flame waits where attention gathers.”
- Practical hint: “Look for the object that changes the path of light.”
- Success: “Another ember returns to the mandala.”

## Art Notes
- Use visual differences from other levels but keep the same realm identity.
- Each level needs one unique hero silhouette so users remember it.
- Avoid visual clutter; puzzle objects must be instantly findable.

## Audio Notes
- Subtle fire crackle.
- Copper touch tone.
- Low warm drone.
- Soft success swell.
- No direct mantra audio.

## Accessibility
- Works muted.
- Works without color-only distinction.
- Reduced motion replaces camera movement with fade.
- Large-text mode keeps clue readable.
- Reset is always available.

## Acceptance Criteria
- Level starts from Mandala Map.
- Level can be completed and replayed.
- Reward is unlocked exactly once.
- Save file updates correctly.
- Hint ladder works.
- No unreviewed sacred text is introduced.
- Placeholder assets can be replaced without rewriting puzzle logic.

# Level 4: The Hidden Heat

## Level ID
`m1_l4_the_hidden_heat`

## Purpose
This level advances Mandala 1 by teaching one puzzle concept while preserving the sacred calm of the Agni realm.

## Narrative Beat
The Seeker learns that flame is not simply fire; it is attention, orientation, and the first sign that the hidden path can be restored.

## Player Objective
Reveal invisible markings on palm leaf by passing warm light over it.

## Environment
- Sandstone chamber variation.
- Copper object focus.
- Warm dawn light.
- Central mandala floor motif.
- Minimal UI during active puzzle.
- One palm-leaf clue object.
- One reward anchor.

## Required Interactables
- Primary puzzle object.
- Secondary environment response object.
- Clue trigger.
- Hint trigger.
- Reward object.

## Puzzle Flow
1. Player enters room.
2. Camera settles.
3. Vāk clue appears.
4. First interactable glows softly after idle.
5. Player manipulates object.
6. Environment reacts immediately.
7. Puzzle reaches partial state.
8. Hint becomes available.
9. Player completes final arrangement.
10. Success animation plays.
11. Wisdom card unlocks.
12. Map progress updates.

## Difficulty Tuning
- No timer.
- Allow unlimited attempts.
- Use soft snapping near correct answer.
- Provide first hint after 45 seconds idle.
- Provide second hint after 2 wrong patterns or 90 seconds.
- Puzzle should take 2–6 minutes.

## Data Config
```json
{
  "id": "m1_l4_the_hidden_heat",
  "mandalaId": "mandala_01",
  "title": "The Hidden Heat",
  "difficulty": 4,
  "allowReset": true,
  "allowHints": true,
  "allowSkipAfterAttempts": 9,
  "rewardCardId": "agni_card_04",
  "reviewStatus": "safe_original_game_copy"
}
```

## UI Copy
- Opening clue: “The flame waits where attention gathers.”
- Practical hint: “Look for the object that changes the path of light.”
- Success: “Another ember returns to the mandala.”

## Art Notes
- Use visual differences from other levels but keep the same realm identity.
- Each level needs one unique hero silhouette so users remember it.
- Avoid visual clutter; puzzle objects must be instantly findable.

## Audio Notes
- Subtle fire crackle.
- Copper touch tone.
- Low warm drone.
- Soft success swell.
- No direct mantra audio.

## Accessibility
- Works muted.
- Works without color-only distinction.
- Reduced motion replaces camera movement with fade.
- Large-text mode keeps clue readable.
- Reset is always available.

## Acceptance Criteria
- Level starts from Mandala Map.
- Level can be completed and replayed.
- Reward is unlocked exactly once.
- Save file updates correctly.
- Hint ladder works.
- No unreviewed sacred text is introduced.
- Placeholder assets can be replaced without rewriting puzzle logic.

# Level 5: The Agni Seal

## Level ID
`m1_l5_the_agni_seal`

## Purpose
This level advances Mandala 1 by teaching one puzzle concept while preserving the sacred calm of the Agni realm.

## Narrative Beat
The Seeker learns that flame is not simply fire; it is attention, orientation, and the first sign that the hidden path can be restored.

## Player Objective
Combine light, flame, and mandala rotation to unlock the first chapter seal.

## Environment
- Sandstone chamber variation.
- Copper object focus.
- Warm dawn light.
- Central mandala floor motif.
- Minimal UI during active puzzle.
- One palm-leaf clue object.
- One reward anchor.

## Required Interactables
- Primary puzzle object.
- Secondary environment response object.
- Clue trigger.
- Hint trigger.
- Reward object.

## Puzzle Flow
1. Player enters room.
2. Camera settles.
3. Vāk clue appears.
4. First interactable glows softly after idle.
5. Player manipulates object.
6. Environment reacts immediately.
7. Puzzle reaches partial state.
8. Hint becomes available.
9. Player completes final arrangement.
10. Success animation plays.
11. Wisdom card unlocks.
12. Map progress updates.

## Difficulty Tuning
- No timer.
- Allow unlimited attempts.
- Use soft snapping near correct answer.
- Provide first hint after 45 seconds idle.
- Provide second hint after 2 wrong patterns or 90 seconds.
- Puzzle should take 2–6 minutes.

## Data Config
```json
{
  "id": "m1_l5_the_agni_seal",
  "mandalaId": "mandala_01",
  "title": "The Agni Seal",
  "difficulty": 5,
  "allowReset": true,
  "allowHints": true,
  "allowSkipAfterAttempts": 10,
  "rewardCardId": "agni_card_05",
  "reviewStatus": "safe_original_game_copy"
}
```

## UI Copy
- Opening clue: “The flame waits where attention gathers.”
- Practical hint: “Look for the object that changes the path of light.”
- Success: “Another ember returns to the mandala.”

## Art Notes
- Use visual differences from other levels but keep the same realm identity.
- Each level needs one unique hero silhouette so users remember it.
- Avoid visual clutter; puzzle objects must be instantly findable.

## Audio Notes
- Subtle fire crackle.
- Copper touch tone.
- Low warm drone.
- Soft success swell.
- No direct mantra audio.

## Accessibility
- Works muted.
- Works without color-only distinction.
- Reduced motion replaces camera movement with fade.
- Large-text mode keeps clue readable.
- Reset is always available.

## Acceptance Criteria
- Level starts from Mandala Map.
- Level can be completed and replayed.
- Reward is unlocked exactly once.
- Save file updates correctly.
- Hint ladder works.
- No unreviewed sacred text is introduced.
- Placeholder assets can be replaced without rewriting puzzle logic.

