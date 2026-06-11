# Puzzle System Specification — Ṛta Quest

# 6. 20 Puzzle Mechanic Ideas — Expanded for Engineering

## 1. Diya Light Alignment


### Mechanic Type ID
`light_alignment`

### Player Fantasy
The player feels they are discovering hidden order through rotate mirrors, align beams, awaken objects.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "light_alignment",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `LightAlignmentPuzzleController`
- `LightAlignmentPuzzleConfig`
- `LightAlignmentInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 2. Mantra Resonance


### Mechanic Type ID
`resonance_sequence`

### Player Fantasy
The player feels they are discovering hidden order through tap glowing syllable-like abstract nodes according to rhythm.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "resonance_sequence",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `ResonanceSequencePuzzleController`
- `ResonanceSequencePuzzleConfig`
- `ResonanceSequenceInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 3. River Channel Routing


### Mechanic Type ID
`flow_routing`

### Player Fantasy
The player feels they are discovering hidden order through open/close gates to guide water.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "flow_routing",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `FlowRoutingPuzzleController`
- `FlowRoutingPuzzleConfig`
- `FlowRoutingInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 4. Dawn Shadow Puzzle


### Mechanic Type ID
`shadow_projection`

### Player Fantasy
The player feels they are discovering hidden order through move objects so shadows form a symbol.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "shadow_projection",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `ShadowProjectionPuzzleController`
- `ShadowProjectionPuzzleConfig`
- `ShadowProjectionInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 5. Star Mandala Connection


### Mechanic Type ID
`constellation_graph`

### Player Fantasy
The player feels they are discovering hidden order through connect nodes to complete sacred geometry.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "constellation_graph",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `ConstellationGraphPuzzleController`
- `ConstellationGraphPuzzleConfig`
- `ConstellationGraphInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 6. Memory Footsteps


### Mechanic Type ID
`memory_path`

### Player Fantasy
The player feels they are discovering hidden order through observe and repeat a path.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "memory_path",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `MemoryPathPuzzleController`
- `MemoryPathPuzzleConfig`
- `MemoryPathInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 7. Sacred Meter Wheel


### Mechanic Type ID
`meter_wheel`

### Player Fantasy
The player feels they are discovering hidden order through rotate rhythmic rings into alignment.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "meter_wheel",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `MeterWheelPuzzleController`
- `MeterWheelPuzzleConfig`
- `MeterWheelInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 8. Wind Pause Movement


### Mechanic Type ID
`timing_movement`

### Player Fantasy
The player feels they are discovering hidden order through move during safe wind pauses.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "timing_movement",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `TimingMovementPuzzleController`
- `TimingMovementPuzzleConfig`
- `TimingMovementInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 9. Cosmic Balance


### Mechanic Type ID
`balance_scale`

### Player Fantasy
The player feels they are discovering hidden order through place weighted symbols to achieve equilibrium.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "balance_scale",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `BalanceScalePuzzleController`
- `BalanceScalePuzzleConfig`
- `BalanceScaleInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 10. Lotus Bloom Sequence


### Mechanic Type ID
`lotus_sequence`

### Player Fantasy
The player feels they are discovering hidden order through tap petals in growth order.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "lotus_sequence",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `LotusSequencePuzzleController`
- `LotusSequencePuzzleConfig`
- `LotusSequenceInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 11. Palm-Leaf Reconstruction


### Mechanic Type ID
`manuscript_reconstruction`

### Player Fantasy
The player feels they are discovering hidden order through reassemble strips or leaves.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "manuscript_reconstruction",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `ManuscriptReconstructionPuzzleController`
- `ManuscriptReconstructionPuzzleConfig`
- `ManuscriptReconstructionInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 12. Echo Cave


### Mechanic Type ID
`echo_path`

### Player Fantasy
The player feels they are discovering hidden order through route sound waves through chambers.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "echo_path",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `EchoPathPuzzleController`
- `EchoPathPuzzleConfig`
- `EchoPathInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 13. Fire Offering Logic


### Mechanic Type ID
`offering_sequence`

### Player Fantasy
The player feels they are discovering hidden order through place symbolic objects in a correct order.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "offering_sequence",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `OfferingSequencePuzzleController`
- `OfferingSequencePuzzleConfig`
- `OfferingSequenceInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 14. Reflection Pool Puzzle


### Mechanic Type ID
`reflection_reveal`

### Player Fantasy
The player feels they are discovering hidden order through tilt water/reflection to reveal hidden shapes.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "reflection_reveal",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `ReflectionRevealPuzzleController`
- `ReflectionRevealPuzzleConfig`
- `ReflectionRevealInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 15. Constellation Memory


### Mechanic Type ID
`constellation_memory`

### Player Fantasy
The player feels they are discovering hidden order through recreate a vanished star pattern.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "constellation_memory",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `ConstellationMemoryPuzzleController`
- `ConstellationMemoryPuzzleConfig`
- `ConstellationMemoryInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 16. Breath Rhythm Puzzle


### Mechanic Type ID
`breath_rhythm`

### Player Fantasy
The player feels they are discovering hidden order through hold/release interactions with calm timing.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "breath_rhythm",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `BreathRhythmPuzzleController`
- `BreathRhythmPuzzleConfig`
- `BreathRhythmInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 17. Mandala Tile Rotation


### Mechanic Type ID
`tile_rotation`

### Player Fantasy
The player feels they are discovering hidden order through rotate tiles to connect lines.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "tile_rotation",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `TileRotationPuzzleController`
- `TileRotationPuzzleConfig`
- `TileRotationInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 18. Hidden Ink Reveal


### Mechanic Type ID
`hidden_ink`

### Player Fantasy
The player feels they are discovering hidden order through use environmental light/water to reveal text or symbols.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "hidden_ink",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `HiddenInkPuzzleController`
- `HiddenInkPuzzleConfig`
- `HiddenInkInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 19. Bell Frequency Puzzle


### Mechanic Type ID
`bell_frequency`

### Player Fantasy
The player feels they are discovering hidden order through match tones/frequencies visually and audibly.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "bell_frequency",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `BellFrequencyPuzzleController`
- `BellFrequencyPuzzleConfig`
- `BellFrequencyInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
## 20. Question Mandala


### Mechanic Type ID
`philosophical_ordering`

### Player Fantasy
The player feels they are discovering hidden order through arrange questions into an intentional symbolic order.

### Core Interaction
- Primary input: tap/drag/hold depending on puzzle variation.
- Secondary input: reset, hint, observe again.
- Feedback: subtle glow, vibration, audio pulse, object movement.
- No hard failure. Wrong attempts produce gentle correction.

### Variables for Designers

```json
{
  "puzzleType": "philosophical_ordering",
  "difficulty": 1,
  "timeLimit": null,
  "allowHints": true,
  "allowSkipAfterAttempts": 5,
  "requiresAudio": false,
  "requiresColorOnly": false,
  "successDelaySeconds": 0.8
}
```

### Win Condition
Define a deterministic condition that can be checked by code: aligned angle threshold, correct sequence array, valid graph path, balanced numeric sum, filled water volume, or ordered symbol list.

### Accessibility Requirement
Every version must be solvable without depending only on color, sound, or fast reaction. Add visual labels, haptic feedback, longer timing windows, or alternate visual indicators.

### Suggested Unity Classes

- `PhilosophicalOrderingPuzzleController`
- `PhilosophicalOrderingPuzzleConfig`
- `PhilosophicalOrderingInteractable`
- `PuzzleCompletionEmitter`

### Acceptance Criteria

- Puzzle loads from data configuration.
- Puzzle can be reset.
- Puzzle emits `PuzzleCompleted` exactly once.
- Hint system can read current puzzle state.
- Completion updates save data.
- Puzzle works at 30 FPS on mid-range Android target.
- Puzzle supports mute mode.
# 7. First Playable Level — Detailed Vertical Slice Specification


## 7.1 Level Name

`The First Flame`

## 7.2 Build Purpose

This level is the vertical slice proof of concept. If this level does not feel magical, calm, understandable, and premium, do not scale production.

## 7.3 Scene Summary

The player enters a sandstone chamber at dawn. A sunbeam enters from the east but does not reach the central flame bowl. Three copper mirrors sit on circular bases. The player rotates each mirror so the beam travels from the window to Mirror A, Mirror B, Mirror C, and then into the central flame bowl. When correct, the diya flame awakens and unlocks the first Jyoti Fragment.

## 7.4 Scene Layout

```text
[East Window / Sunbeam Source]
          |
       Mirror A
          |
       Mirror B
          |
       Mirror C
          |
   [Central Flame Bowl]
```

## 7.5 Game Objects

| Object | Unity Name | Function | Components |
|---|---|---|---|
| Sunbeam Source | `GO_SunbeamSource` | emits visual ray | LightBeamEmitter |
| Mirror A | `INT_Mirror_A` | first reflector | RotatableMirror, Collider |
| Mirror B | `INT_Mirror_B` | second reflector | RotatableMirror, Collider |
| Mirror C | `INT_Mirror_C` | third reflector | RotatableMirror, Collider |
| Flame Bowl | `GO_FlameBowl` | final receiver | LightReceiver, RewardAnchor |
| Palm Leaf | `INT_PalmLeaf_Clue` | clue trigger | InteractableText |
| Door Seal | `GO_AgniSealDoor` | completion animation | Animator |
| Ambient Particles | `VFX_Dust_Dawn` | atmosphere | ParticleSystem |

## 7.6 Interaction Details

### Mirror Rotation
- Tap mirror to select.
- Drag left/right to rotate.
- Snap softly near correct angle.
- Correct angle threshold: ±5 degrees for MVP.
- When aligned, mirror gives a soft copper glow.

### Beam Visualization
- Beam is always visible but dim when misaligned.
- Beam becomes brighter between correctly aligned objects.
- Use segmented LineRenderer for prototype.
- Later replace with volumetric light shader.

### Flame Bowl Hold
After all mirrors align, the bowl glows. Player long-presses the bowl for 2.5 seconds. This is a symbolic moment of attention, not a skill challenge.

## 7.7 Level Script Flow

```text
OnSceneLoaded:
  Load LevelConfig m1_l1_first_flame
  Show room idle state
  Play ambient audio
  Wait 1 second
  Show Vāk clue

OnMirrorRotated:
  Update mirror angle
  Check beam segment validity
  Update beam visuals
  If all mirror segments aligned:
    Activate flame bowl

OnFlameBowlHoldComplete:
  Lock interactions
  Play success animation
  Unlock wisdom card agni_intro_01
  Update progress
  Show wisdom card
```

## 7.8 Pseudocode

```csharp
public class LightAlignmentPuzzleController : MonoBehaviour, IPuzzle
{
    public List<RotatableMirror> mirrors;
    public LightReceiver finalReceiver;
    public PuzzleCompletionEmitter completionEmitter;

    private bool completed;

    public void StartPuzzle()
    {
        completed = false;
        foreach (var mirror in mirrors) mirror.OnAngleChanged += CheckSolution;
        finalReceiver.OnHoldComplete += CompleteIfReady;
        CheckSolution();
    }

    public void CheckSolution()
    {
        bool allAligned = mirrors.All(m => m.IsWithinTargetAngle());
        finalReceiver.SetEnabled(allAligned);
    }

    private void CompleteIfReady()
    {
        if (completed) return;
        if (!mirrors.All(m => m.IsWithinTargetAngle())) return;
        completed = true;
        completionEmitter.EmitComplete();
    }

    public void ResetPuzzle()
    {
        completed = false;
        foreach (var mirror in mirrors) mirror.ResetRotation();
        CheckSolution();
    }

    public void ShowHint()
    {
        // Trigger hint UI from ContentManager
    }
}
```

## 7.9 UI Copy

Opening:
“Before the path can be walked, the flame must be seen.”

Clue:
“Light does not force the door. It finds the angle.”

Hint 1:
“Watch where the beam fades.”

Hint 2:
“Turn each copper mirror until the light continues forward.”

Success:
“The first flame remembers you.”

## 7.10 Acceptance Criteria

- Player can complete the level in under 7 minutes without external instruction.
- Mirrors respond to drag smoothly.
- Beam updates visually in real time.
- Long press appears only when mirrors are aligned.
- Puzzle completion triggers once.
- Progress saves locally.
- Wisdom Card appears after completion.
- Level can be replayed without corrupting progress.
- Works in portrait orientation.
- All text is readable on 6-inch Android device.
- Mute mode preserves visual feedback.
