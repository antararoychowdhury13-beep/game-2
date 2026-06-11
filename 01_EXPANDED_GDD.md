# Ṛta Quest: Hunt of the Hidden Hymns — Expanded Codex-Ready Master GDD


> Version date: 2026-06-12  
> Starting point: User-provided GDD file `Pasted markdown(1).md`.  
> Purpose: Expanded Codex-ready product, UX, content, and engineering handoff specification.  
> Build target: Mobile-first premium puzzle game vertical slice, preferably in Unity first; Godot optional for leaner 2D/2.5D implementation.

## Source Grounding and Safety Assumptions

This document treats Rig Veda material with a conservative, respectful production approach.

- Use the Rigveda's 10 Mandalas as a symbolic chapter structure.
- Use terms such as Agni, Uṣas, Sarasvati, Varuna, Soma, Vāk, and Ṛta as cultural design anchors, not as casual power-ups.
- Do not insert direct mantra text into the game until reviewed by a qualified Sanskrit/Vedic consultant.
- Use “inspired by Vedic themes” language in product and marketing copy unless a reviewed source confirms direct usage.
- Use placeholder abstract syllables for sound puzzles in the prototype.
- Design the MVP as a sacred knowledge puzzle game, not a ritual simulator.
- Do not imply religious guarantee, blessing, spiritual reward, or miraculous outcome.

Reference anchors for the team:
- Vedic Heritage Portal: Rigveda has 10 Mandalas, 85 Anuvakas, 1028 Suktas, and 10552 Mantras.
- UNESCO Memory of the World: Rigveda manuscripts are recognized as documentary heritage.
- OpenAI Codex: use `AGENTS.md` and clear tasks so Codex can follow repo-specific build rules.
- Unity: recommended for cross-platform mobile, cinematic spatial puzzle scenes, asset pipeline, and performance optimization.
- Godot: optional open-source alternative, especially for simpler 2D/2.5D prototypes.
# 0. Product Vision — Expanded


## 0.1 Vision Statement

`Ṛta Quest: Hunt of the Hidden Hymns` is a premium mobile sacred knowledge puzzle game where the player journeys through a living cosmic mandala to recover hidden fragments of wisdom. The experience should be quiet, cinematic, intimate, and deeply intentional. The game is built on the fantasy of attention: the more carefully the player observes light, sound, water, rhythm, and silence, the more the world reveals.

## 0.2 Product Pillars

### Pillar 1 — Sacred Knowledge, Not Combat
The player never fights, defeats, collects weapons, levels up divine powers, or performs violence. All progression is based on discovery, alignment, listening, restoration, and insight.

### Pillar 2 — Premium Spatial Puzzles
Each level must feel like a handcrafted sacred object. The puzzle room itself is the interface: mirrors, bowls, channels, shadows, star maps, manuscripts, water, flame, and sound.

### Pillar 3 — Minimal Sacred Luxury
The visual language is restrained. The game should not look like a festival poster, casino app, mythological TV serial, fantasy RPG, or loud devotional app. It should feel like a world-class calm premium experience.

### Pillar 4 — Respectful Cultural Framing
The Rig Veda is not reduced to decorative content. Every use of source material has a reason, a note, and a review path. Prototype content uses symbolic and educational framing.

### Pillar 5 — Calm Retention
The player returns because the experience gives wonder and peace, not anxiety. No dark patterns, no streak punishment, no manipulative scarcity.

## 0.3 Product Non-Goals

- Not a battle game.
- Not a deity collection game.
- Not a quiz-first learning app.
- Not a generic temple runner.
- Not a ritual instruction app.
- Not a mantra chanting app in MVP.
- Not a monetization-heavy free-to-play game.
- Not an app that uses sacred words as decoration.

## 0.4 Codex Build Target

For Codex implementation, the first target should be a vertical slice:

- Unity 2.5D mobile prototype.
- One playable chapter: Mandala 1 — The Gate of Agni.
- Five puzzle rooms.
- One mandala map.
- One Codex/wisdom archive flow.
- Local save system.
- ScriptableObject/JSON content pipeline.
- Placeholder art shapes that can later be replaced.
- Clean architecture and testable puzzle systems.

## 0.5 Product Quality Bar

The MVP is acceptable only if a player can say:

1. “This feels premium.”
2. “This feels calm.”
3. “I understand what to do without a heavy tutorial.”
4. “I want to touch and explore the room.”
5. “The cultural material feels respected.”
6. “The puzzle success moment feels meaningful.”
7. “I want to continue to the next chamber.”
# 1. One-Line Pitch — Expanded


## 1.1 Primary Pitch

A sacred mobile treasure-hunt puzzle game where players journey through 10 cosmic mandala realms to recover hidden fragments of Vedic wisdom.

## 1.2 Product Pitch for Investors

`Ṛta Quest` combines the emotional calm of a spiritual app, the handcrafted beauty of a premium puzzle game, and the cultural depth of Vedic knowledge into a mobile-first sacred adventure. Players explore spatial puzzle chambers inspired by the Rig Veda’s 10 Mandalas, solving mysteries through light, sound, water, memory, rhythm, and cosmic order.

## 1.3 App Store Short Description

Explore a sacred mandala world. Solve peaceful puzzles. Restore hidden hymns of wisdom.

## 1.4 Player-Facing Taglines

- “The hymns are hidden. Listen carefully.”
- “A sacred hunt for knowledge, light, and inner stillness.”
- “Solve what cannot be rushed.”
- “Enter the mandala. Restore the forgotten light.”
- “Not every treasure shines. Some are heard.”

## 1.5 Team Alignment Pitch

Every design, code, art, audio, and content decision must support this sentence:

> The player should feel like a respectful seeker moving through a living mandala of knowledge.

If a feature does not support that experience, cut it or move it to a later phase.
# 2. Game Story and World Premise — Expanded


## 2.1 Narrative Premise

The Mandala of Ṛta was once a cosmic archive where sound, flame, river, dawn, wind, star, memory, and silence were held in harmony. Over centuries, its knowledge did not vanish; it withdrew into subtle forms. Each hymn fragment became hidden inside an object, a room, a rhythm, a reflection, or a question.

The player enters after hearing a call from Vāk, the guiding voice of wisdom. Vāk does not give answers. She teaches the player how to notice.

## 2.2 Narrative Rule

The game should avoid “chosen one” cliché. The player is not superior or divinely selected. The player is simply someone willing to listen.

## 2.3 World Logic

The Hall of Shruti is a symbolic space outside linear time. It is neither a literal temple nor a historical reconstruction. It is a dreamlike knowledge archive built from Vedic imagery, sacred geometry, natural elements, oral memory, and cosmic order.

## 2.4 Story Progression

### Prologue
The Seeker sees a diya flame that opens a mandala gate.

### Act 1 — Awakening
Mandala 1–3 introduce light, memory, and dawn.

### Act 2 — Flow and Listening
Mandala 4–6 introduce river, sound, and breath.

### Act 3 — Order and Cosmos
Mandala 7–9 introduce balance, stars, and transformation.

### Act 4 — The Question
Mandala 10 asks the player to accept mystery rather than conquer it.

## 2.5 Narrative Constraints for Writers

- Every clue must be short and poetic.
- Main gameplay text should be understandable by a 13+ user.
- Deeper philosophical content should be optional.
- Avoid sectarian claims.
- Avoid definitive theological interpretations.
- Use “symbolizes,” “is associated with,” and “in this game represents” carefully.
- No invented Sanskrit verses.
- No fake “ancient prophecy.”
- No direct recitation until reviewed.

## 2.6 Core Lore Terms

| Term | In-Game Meaning | Production Note |
|---|---|---|
| Ṛta | Harmony/order/truth rhythm | Use as core philosophical anchor; avoid oversimplified “law” only |
| Shruti | Heard knowledge / sacred listening | Use as archive metaphor |
| Vāk | Voice/speech | Use as guide voice, not as literal avatar unless reviewed |
| Jyoti | Light/flame | Use as safe progression metaphor |
| Mandala | Chapter/world ring | Avoid reducing mandala to decorative pattern |
| Seeker | Player role | Non-sectarian, respectful |
# 3. Player Role and Emotional Journey — Expanded


## 3.1 Player Identity

The player is called `Seeker`. The game should never force the player to choose caste, sect, religious identity, gender, or ritual status. This keeps the experience accessible to Indian and global players while remaining respectful.

## 3.2 Player Motivation

The player is motivated by:

- Curiosity.
- Calm exploration.
- Visual wonder.
- Puzzle mastery.
- Gentle learning.
- Collection of wisdom fragments.
- Completion of mandala restoration.

## 3.3 Emotional Arc by Session

### First 30 Seconds
The player should feel invited, not instructed.

### First 3 Minutes
The player should understand that touch, light, sound, and observation matter.

### First 7 Minutes
The player should complete the first flame puzzle and receive a meaningful reward.

### First 15 Minutes
The player should see the Mandala Map and understand long-term progression.

### First Week
The player should return for Daily Flame Quest and complete the first realm.

## 3.4 Emotional States to Design For

| Emotion | Trigger | Design Technique |
|---|---|---|
| Wonder | first mandala reveal | slow radial glow and silence |
| Curiosity | incomplete symbol | interactive object affordance |
| Focus | puzzle engagement | remove nonessential UI |
| Relief | correct alignment | warm audio swell |
| Reverence | wisdom card | slower motion, manuscript texture |
| Continuity | map restoration | visible mandala progress |

## 3.5 What the Player Should Never Feel

- Rushed.
- Shamed.
- Tricked into paying.
- Confused by too many menus.
- Pressured by streaks.
- Like they are playing with sacred material as a gimmick.
- Like the game is preaching at them.
# 4. Core Gameplay Loop — Expanded


## 4.1 Primary Gameplay Loop

1. Player enters or resumes a Mandala.
2. Game loads the current puzzle room.
3. Vāk gives one short clue.
4. Player explores interactable objects.
5. Player tests cause/effect relationships.
6. Puzzle system evaluates alignment, sequence, pattern, or flow.
7. On success, room responds with gentle transformation.
8. Fragment unlocks.
9. Wisdom Card appears.
10. Player adds card to Codex.
11. Mandala Map updates.
12. Player chooses continue, replay, or rest.

## 4.2 Core State Machine

```text
BOOT
  -> SPLASH
  -> TITLE
  -> ONBOARDING_REQUIRED? 
      YES -> PROLOGUE
      NO  -> HOME
  -> MANDALA_MAP
  -> REALM_INTRO
  -> PUZZLE_LOADING
  -> PUZZLE_ACTIVE
  -> PUZZLE_HINT
  -> PUZZLE_COMPLETE
  -> WISDOM_UNLOCK
  -> MAP_RESTORATION
  -> NEXT_ACTION
```

## 4.3 Puzzle State Machine

```text
LOCKED
  -> AVAILABLE
  -> INTRO_PLAYING
  -> ACTIVE
  -> PARTIAL_PROGRESS
  -> HINT_AVAILABLE
  -> SOLUTION_REACHED
  -> SUCCESS_ANIMATION
  -> REWARD_UNLOCKED
  -> COMPLETE
```

## 4.4 Interaction Rules

- Tap selects.
- Drag rotates, pulls, slides, or connects.
- Long press is used only for sacred “hold attention” moments.
- Pinch/zoom should be avoided in MVP unless needed.
- UI buttons should never fight with scene interaction.
- All interactables need idle affordance after 3 seconds of inactivity.
- All puzzles need “Reset,” “Hint,” and “Observe again.”

## 4.5 No-Failure Philosophy

The game should not punish wrong attempts. Instead:

- Objects return gently.
- Light fades but does not explode.
- Vāk offers a soft hint.
- Attempt count is tracked internally but not shown as shame.
- Puzzle skip becomes available after repeated difficulty if accessibility needs require it.

## 4.6 Analytics Events

Track to improve UX, not manipulate users:

```json
[
  "app_opened",
  "onboarding_started",
  "onboarding_completed",
  "mandala_opened",
  "level_started",
  "puzzle_interaction",
  "hint_requested",
  "puzzle_completed",
  "wisdom_card_opened",
  "codex_card_saved",
  "daily_quest_started",
  "daily_quest_completed",
  "settings_accessibility_changed",
  "premium_unlock_viewed",
  "premium_unlock_completed"
]
```

## 4.7 Success Metrics

- First level completion rate > 70%.
- First session length > 7 minutes.
- Tutorial abandonment < 20%.
- Hint usage acceptable; it is not failure.
- Daily quest return rate measured weekly.
- User sentiment: calm, beautiful, meaningful.
# 5. 10 Mandala-Based Worlds / Chapters — Expanded

| Chapter | Realm | Theme | Main Mechanic | Reward | Emotional Goal |
| --- | --- | --- | --- | --- | --- |
| Mandala 1 | The Gate of Agni | fire, beginning, invocation, awakening, attention | light alignment | Jyoti Fragment | I have entered the path. |
| Mandala 2 | The Grove of Rishis | memory, lineage, listening, oral continuity | memory path and pattern recall | Rishi Seal | Knowledge must be preserved carefully. |
| Mandala 3 | The Dawn Temple | dawn, illumination, emergence, clarity, renewal | sunbeam and shadow shaping | Uṣas Light Fragment | Light reveals what was already present. |
| Mandala 4 | The River of Sarasvati | flow, speech, wisdom, sacred river, continuity | flow routing | River Memory Fragment | Knowledge flows when the path is clear. |
| Mandala 5 | The Chamber of Listening | listening, chant, sound, attention, subtle resonance | sound resonance | Shruti Echo Fragment | The world answers when I listen. |
| Mandala 6 | The Wind Corridor | breath, movement, unseen force, rhythm, patience | rhythm timing and breath pacing | Prāṇa Path Fragment | The invisible also has order. |
| Mandala 7 | Varuna’s Court of Order | cosmic law, truth, order, harmony, balance | balance logic | Ṛta Seal | Order is not control; order is harmony. |
| Mandala 8 | The Star Archive | celestial memory, pattern, observation, hidden order | star connection and pattern inference | Nakṣatra Thread | Patterns appear to those who observe. |
| Mandala 9 | The Soma Flow Realm | transformation, offering, sacred flow, refinement, inner energy | liquid transformation and sequence logic | Soma Current Fragment | The same essence changes form. |
| Mandala 10 | The Cosmic Void | creation, inquiry, mystery, humility, silence | philosophical arrangement and symbolic reasoning | The Hidden Hymn | The highest knowledge may begin with wonder. |

## Mandala 1: The Gate of Agni


### Core Identity

- Symbol: Flame / Jyoti
- Theme: fire, beginning, invocation, awakening, attention
- Visual world: sandstone dawn temple, central diya, copper mirrors, subtle embers, rising sunbeam
- Main mechanic: light alignment
- Primary reward: Jyoti Fragment
- Emotional goal: “I have entered the path.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Flame / Jyoti
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 1.1: The First Flame

- Objective: Rotate three mirrors to guide dawn light into an unlit flame bowl.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 1.2: The Copper Angle

- Objective: Learn that reflection angle matters by using two movable light surfaces.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 1.3: The Ember Path

- Objective: Trace a glowing ember line through floor channels without breaking continuity.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 1.4: The Hidden Heat

- Objective: Reveal invisible markings on palm leaf by passing warm light over it.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 1.5: The Agni Seal

- Objective: Combine light, flame, and mandala rotation to unlock the first chapter seal.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 1 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 2: The Grove of Rishis


### Core Identity

- Symbol: Staff / Footprints
- Theme: memory, lineage, listening, oral continuity
- Visual world: sacred grove, ancient trees, palm-leaf manuscripts, fireflies, soft golden mist
- Main mechanic: memory path and pattern recall
- Primary reward: Rishi Seal
- Emotional goal: “Knowledge must be preserved carefully.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Staff / Footprints
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 2.1: Footsteps of Listening

- Objective: Repeat a short path shown by glowing footprints.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 2.2: Leaves of Memory

- Objective: Reorder manuscript leaves by matching visual grain and symbol rhythm.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 2.3: The Silent Teacher

- Objective: Use environmental sounds to choose the correct path.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 2.4: Four Rishi Stones

- Objective: Recall the order in which four stones briefly glow.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 2.5: The Grove Remembers

- Objective: Complete a longer mixed path combining footsteps, sounds, and symbols.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 2 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 3: The Dawn Temple


### Core Identity

- Symbol: Sunrise / Lotus
- Theme: dawn, illumination, emergence, clarity, renewal
- Visual world: open temple terraces, saffron sunrise, lotus tiles, long clean shadows
- Main mechanic: sunbeam and shadow shaping
- Primary reward: Uṣas Light Fragment
- Emotional goal: “Light reveals what was already present.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Sunrise / Lotus
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 3.1: First Ray

- Objective: Move a stone pillar to allow one ray to touch a dormant lotus tile.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 3.2: Lotus Shadow

- Objective: Shape shadows so they outline a lotus seal.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 3.3: The East Opens

- Objective: Slide temple shutters to sequence sunrise beams.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 3.4: Hidden Dawn Script

- Objective: Reveal script only when sun and shadow overlap.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 3.5: Uṣas Gate

- Objective: Activate the dawn gate by aligning three time-based beams.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 3 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 4: The River of Sarasvati


### Core Identity

- Symbol: River / Speech Flow
- Theme: flow, speech, wisdom, sacred river, continuity
- Visual world: moonlit river shrine, silver-blue water, carved channels, stone gates
- Main mechanic: flow routing
- Primary reward: River Memory Fragment
- Emotional goal: “Knowledge flows when the path is clear.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: River / Speech Flow
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 4.1: First Channel

- Objective: Open one water gate to awaken a dry channel.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 4.2: Two Streams

- Objective: Split water into two balanced streams.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 4.3: The Manuscript Pool

- Objective: Fill a pool just enough to reveal a submerged palm leaf.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 4.4: River Without Force

- Objective: Guide water around obstacles without overflowing.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 4.5: Sarasvati Seal

- Objective: Route three streams into a final river mandala.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 4 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 5: The Chamber of Listening


### Core Identity

- Symbol: Bell / Echo
- Theme: listening, chant, sound, attention, subtle resonance
- Visual world: stone dome, bronze bowls, floating syllable lights, circular echo waves
- Main mechanic: sound resonance
- Primary reward: Shruti Echo Fragment
- Emotional goal: “The world answers when I listen.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Bell / Echo
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 5.1: Bronze Bowl

- Objective: Tap one bowl and observe sound-wave feedback.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 5.2: Echo Sequence

- Objective: Repeat a short four-note resonance pattern.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 5.3: Silent Sound

- Objective: Identify a missing sound through visual vibration.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 5.4: Dome of Return

- Objective: Redirect echoes by opening and closing stone apertures.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 5.5: The Listening Seal

- Objective: Solve a final audio-visual pattern with optional haptic assistance.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 5 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 6: The Wind Corridor


### Core Identity

- Symbol: Breath / Banner
- Theme: breath, movement, unseen force, rhythm, patience
- Visual world: long temple corridor, flowing fabric, dust, wind chimes, soft moonlight
- Main mechanic: rhythm timing and breath pacing
- Primary reward: Prāṇa Path Fragment
- Emotional goal: “The invisible also has order.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Breath / Banner
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 6.1: Pause of Wind

- Objective: Move only when banners become still.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 6.2: Breath Ring

- Objective: Match expansion/contraction timing of a circular breath UI.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 6.3: Chime Gate

- Objective: Open a gate by waiting for chimes to settle.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 6.4: Invisible Path

- Objective: Use dust movement to reveal safe tiles.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 6.5: Prāṇa Seal

- Objective: Combine movement timing and breath rhythm.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 6 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 7: Varuna’s Court of Order


### Core Identity

- Symbol: Scales / Reflection
- Theme: cosmic law, truth, order, harmony, balance
- Visual world: indigo water-court, reflection floor, star scales, stillness
- Main mechanic: balance logic
- Primary reward: Ṛta Seal
- Emotional goal: “Order is not control; order is harmony.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Scales / Reflection
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 7.1: Still Water

- Objective: Balance one symbol so its reflection becomes complete.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 7.2: Four Elements

- Objective: Place fire, water, sky, and earth weights on a scale.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 7.3: Truth Reflection

- Objective: Select the symbol whose reflection matches its source.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 7.4: Order Rings

- Objective: Rotate nested rings until planetary markers are balanced.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 7.5: Varuna Seal

- Objective: Solve a multi-object balance sequence without timers.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 7 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 8: The Star Archive


### Core Identity

- Symbol: Constellation / Thread
- Theme: celestial memory, pattern, observation, hidden order
- Visual world: floating observatory temple, deep space, gold constellation lines
- Main mechanic: star connection and pattern inference
- Primary reward: Nakṣatra Thread
- Emotional goal: “Patterns appear to those who observe.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Constellation / Thread
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 8.1: First Star

- Objective: Connect three stars to form a simple triangular seal.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 8.2: Broken Constellation

- Objective: Infer missing points from partial geometry.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 8.3: Archive Wheel

- Objective: Rotate star discs to match a sky pattern.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 8.4: Memory Sky

- Objective: Recreate a constellation after it fades.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 8.5: Star Archive Seal

- Objective: Complete a large mandala using constellation logic.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 8 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 9: The Soma Flow Realm


### Core Identity

- Symbol: Vessel / Liquid Light
- Theme: transformation, offering, sacred flow, refinement, inner energy
- Visual world: lunar liquid-gold channels, stone vessels, moon plants, glowing pools
- Main mechanic: liquid transformation and sequence logic
- Primary reward: Soma Current Fragment
- Emotional goal: “The same essence changes form.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Vessel / Liquid Light
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 9.1: First Vessel

- Objective: Pour liquid from one vessel into a marked bowl.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 9.2: Moon Filter

- Objective: Pass liquid through filters to change its glow state.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 9.3: Three Currents

- Objective: Combine streams in the correct sequence.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 9.4: Overflow Lesson

- Objective: Balance quantity without waste or pressure.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 9.5: Soma Seal

- Objective: Solve a final transformation chain puzzle.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 9 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
## Mandala 10: The Cosmic Void


### Core Identity

- Symbol: Question / Horizon
- Theme: creation, inquiry, mystery, humility, silence
- Visual world: dark cosmic ocean, distant dawn line, question glyphs, floating mandala fragments
- Main mechanic: philosophical arrangement and symbolic reasoning
- Primary reward: The Hidden Hymn
- Emotional goal: “The highest knowledge may begin with wonder.”

### Realm Design Goal

This realm must introduce one major emotional and mechanical idea. The space should be simple enough for mobile, but rich enough to feel handcrafted. The player must understand the central interaction through environmental affordance before seeing explicit instruction.

### Realm Art Requirements

- Hero object: Question / Horizon
- Material language: use one dominant material plus one sacred accent.
- Lighting: must support the realm emotion.
- Particles: subtle only; avoid visual clutter.
- Background detail: should support mystery without stealing focus.
- Camera: mostly fixed/isometric or gently orbiting; avoid free camera in MVP.

### Level Breakdown

#### Level 10.1: Before the First Sound

- Objective: Arrange question stones from outer certainty to inner mystery.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 10.2: The Unseen Origin

- Objective: Connect cause/effect symbols while leaving one gap intentionally open.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 10.3: Silence Chamber

- Objective: Solve by not touching anything until the space reveals its pattern.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 10.4: Question Mandala

- Objective: Place questions, not answers, into a mandala order.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

#### Level 10.5: The Hidden Hymn

- Objective: Complete the final restoration with humility rather than conquest.
- Player input: tap, drag, rotate, or hold depending on mechanic.
- Required objects: 1 primary interactable, 1 environmental response, 1 reward anchor.
- Hint style: poetic first, practical second.
- Success feedback: realm-specific light/sound response.
- Reward: one micro-fragment or Codex insight.
- Codex content status: placeholder until cultural review.
- Acceptance criteria:
  - Level can be completed without reading long instructions.
  - Hint system explains the mechanic without giving the answer instantly.
  - Puzzle has an accessible non-audio/non-color-only route.
  - Completion updates local progress.
  - Replay does not duplicate rewards.

### Realm Completion Moment

When Mandala 10 is complete, the corresponding ring on the Mandala Map fills with a soft gold/copper light. The animation should be calm and ceremonial, lasting 3–5 seconds, with a skip option.

### Codex Unlocks

- 5 level wisdom cards.
- 1 realm summary card.
- 1 symbol glossary card.
- 1 optional scholar note placeholder.

### Implementation Notes

Create a `MandalaConfig` data asset for this realm. Do not hardcode realm strings in scene scripts. All copy should come from JSON/ScriptableObject content records.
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
# 8. Mobile UX Flow — Expanded


## 8.1 First-Time UX Flow

```text
Launch
 -> Splash
 -> Title
 -> Soft permission-free entry
 -> Prologue cinematic
 -> First playable level
 -> Wisdom card unlock
 -> Mandala map reveal
 -> Create optional Seeker name
 -> Home / Quest resume
```

## 8.2 Returning User Flow

```text
Launch
 -> Splash short
 -> Home state
 -> Continue current level OR Daily Flame Quest
 -> Completion
 -> Return to Mandala Map
```

## 8.3 Home Design

The home should not feel like a dashboard. It should feel like a threshold.

Primary elements:
- Current Mandala progress ring.
- Central diya “Continue” action.
- Daily Flame Quest small module.
- Last unlocked wisdom card.
- Bottom navigation.

## 8.4 Navigation

| Tab | Purpose | Priority |
|---|---|---|
| Quest | continue current journey | primary |
| Mandala | view chapter map | primary |
| Codex | view knowledge archive | secondary |
| Daily | short daily puzzle | secondary |
| Seeker | profile/settings/progress | tertiary |

## 8.5 UX Principles

- Show one primary CTA per screen.
- Avoid bright notification badges except for meaningful unlocks.
- Avoid scroll-heavy screens in gameplay.
- Keep modals rare.
- Provide back navigation everywhere except during unskippable micro animations; even those should be skippable in settings.
- Never block core gameplay with account sign-in.

## 8.6 Onboarding Strategy

Do not explain the full game first. Let the first level teach through interaction. The onboarding copy should only establish mood and role.

## 8.7 Offline UX

The MVP should work offline after initial install. Daily Quest can fall back to locally bundled puzzles. Sync should happen silently when online.
# 9. Full Screen List — Expanded Specifications

## 1. Splash Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 2. Title Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 3. Sacred Entry / Onboarding


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 4. Choose Experience Mode


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 5. Mandala Map


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 6. Realm Intro Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 7. Puzzle Chamber


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 8. Puzzle Pause Overlay


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 9. Puzzle Hint Overlay


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 10. Puzzle Success Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 11. Wisdom Card Unlock


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 12. Codex / Knowledge Archive


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 13. Wisdom Card Detail


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 14. Daily Flame Quest


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 15. Seeker Profile


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 16. Settings


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 17. Audio & Language Settings


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 18. Accessibility Settings


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 19. Progress Detail Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 20. Mandala Completion Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 21. Premium Unlock Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 22. Cultural Credits / Source Notes


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 23. About the Game


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 24. Offline / Sync Status


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 25. Error / Recovery Screen


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
## 26. Debug Developer Menu


### Purpose
This screen supports the core experience of `Ṛta Quest` by providing a focused, minimal, sacred-feeling interaction point.

### Required UI Elements
- Screen title where appropriate.
- One primary action.
- Optional secondary action.
- Back/settings access if not in a cinematic moment.
- Subtle background motion or atmosphere.
- Accessibility-compliant readable text.

### States
- Default state.
- Loading state if content is fetched.
- Empty state if no unlocks exist.
- Error/recovery state if needed.
- Reduced motion state.

### Data Dependencies
- Player progress.
- Localization strings.
- Content records.
- Audio settings.
- Accessibility settings.

### Acceptance Criteria
- Screen loads in under 2 seconds on target device after app is warm.
- Touch targets are at least 44x44 points equivalent.
- Screen works in portrait orientation.
- No text is hardcoded in scene if it is content/copy.
- Screen has a clear route back or onward.
# 10. Visual Design System — Expanded


## 10.1 Core Direction

The product visual language is `Minimal Sacred Luxury`: refined, warm, quiet, Indian in spirit, global in polish.

## 10.2 Design Filters

Before approving any visual, ask:

1. Does it feel sacred without becoming noisy?
2. Does it feel premium without becoming cold?
3. Does it support the puzzle focus?
4. Does it avoid cultural cliché?
5. Does it work on a small phone screen?
6. Does it have enough contrast?
7. Does it age well?

## 10.3 Composition Rules

- Use centered compositions for ceremonial moments.
- Use off-center objects for exploratory puzzle moments.
- Use circular/radial layouts for mandala progression.
- Use vertical temple-gate framing for entry/transition screens.
- Keep UI chrome minimal during puzzle interactions.
- Maintain a safe visual margin around interactive objects.

## 10.4 Material System

| Material | Usage |
|---|---|
| Sandstone | temple architecture, floor, walls |
| Copper | mirrors, rings, icons, borders |
| Palm leaf | Codex, clues, wisdom cards |
| Water | reflection, river, flow puzzles |
| Flame | progress, CTA, completion |
| Cosmic dust | background atmosphere |
| Cloth/banner | wind and breath realms |

## 10.5 UI Component Library

- `SacredButtonPrimary`
- `SacredButtonSecondary`
- `MandalaProgressRing`
- `WisdomCard`
- `CluePanel`
- `HintPanel`
- `CodexCard`
- `RealmGate`
- `DailyFlameTile`
- `SeekerProgressHeader`
- `AccessibilityToggle`
# 11. Color Palette with Design Tokens


## 11.1 Color Tokens

```json
{
  "color.cosmic.indigo": "#10152E",
  "color.temple.blue": "#1A2342",
  "color.diya.gold": "#F2B84B",
  "color.antique.copper": "#B87333",
  "color.sacred.saffron": "#E98235",
  "color.palm.cream": "#F3E7C8",
  "color.river.silver": "#B8D8E3",
  "color.soft.sandstone": "#C8A46A",
  "color.void.black": "#070910",
  "color.lotus.rose": "#D98A8A",
  "color.text.muted": "#BEB6A1",
  "color.overlay.dark": "rgba(7,9,16,0.72)"
}
```

## 11.2 Usage Rules

- Use Cosmic Indigo for main environment UI backgrounds.
- Use Diya Gold only for meaningful action, reward, or sacred focus.
- Use Copper for outlines and interactable object accents.
- Use Palm Cream for readable text and manuscript panels.
- Use River Silver only in water/moonlight contexts.
- Avoid pure white except for accessibility high contrast mode.
- Avoid harsh red error states; use calm saffron warnings.

## 11.3 Accessibility

Create a high-contrast palette variant. Ensure gameplay information is not communicated only by hue.
# 12. Typography Direction — Expanded


## 12.1 Typeface Strategy

Use a two-typeface system:
- Display: elegant serif/semi-serif with Indic warmth for titles.
- UI/body: highly readable sans-serif with strong multilingual support.

## 12.2 Requirements

- Must support Latin diacritics: Ṛ, ṛ, ṣ, ś, ā, ī, ū.
- Must support Devanagari if Hindi/Sanskrit UI is added.
- Must render crisply on Android and iOS.
- Avoid overly decorative religious fonts.

## 12.3 Type Scale

```json
{
  "display.hero": { "size": 36, "lineHeight": 44, "weight": "600" },
  "title.realm": { "size": 28, "lineHeight": 36, "weight": "600" },
  "title.screen": { "size": 24, "lineHeight": 32, "weight": "600" },
  "body.large": { "size": 18, "lineHeight": 28, "weight": "400" },
  "body.default": { "size": 16, "lineHeight": 24, "weight": "400" },
  "caption": { "size": 13, "lineHeight": 18, "weight": "400" },
  "button": { "size": 16, "lineHeight": 20, "weight": "600" }
}
```

## 12.4 Copy Length Rules

- Clues: maximum 2 lines.
- Buttons: maximum 3 words where possible.
- Wisdom cards: short text under 45 words.
- Deep Codex: 150–300 words per card after review.
# 13. Iconography Direction — Expanded


## 13.1 Icon System

Icons are thin-line, copper/gold, soft-cornered, and object-based. They should look like inscriptions or crafted metal marks, not generic app icons.

## 13.2 Stroke Rules

- Default stroke: 1.5–2 px at @1x.
- Rounded caps.
- No filled heavy shapes unless active state.
- Active icons receive soft glow, not a filled neon state.

## 13.3 Icon List and Meanings

| Icon | Meaning |
|---|---|
| Diya | Continue, flame, daily quest |
| Mandala | map/progression |
| Palm leaf | Codex and knowledge |
| Bell | audio/sound puzzle |
| River line | flow puzzle |
| Star | cosmic puzzle |
| Lotus | wisdom/unlock |
| Ear/wave | listening |
| Mirror | light alignment |
| Scale | order/balance |
| Question glyph | cosmic inquiry |

## 13.4 Forbidden Icon Direction

- No weapon icons for progression.
- No cartoon deity faces.
- No sacred symbol spam.
- No decorative Sanskrit if not meaningful.
# 14. Animation and Motion Principles — Expanded


## 14.1 Motion Identity

Motion should feel like breath, flame, river, and slow cosmic unfolding.

## 14.2 Timing Tokens

```json
{
  "motion.micro": 0.16,
  "motion.standard": 0.28,
  "motion.ceremonial": 0.8,
  "motion.realmReveal": 2.4,
  "motion.successGlow": 1.6
}
```

## 14.3 Motion Rules

- UI elements fade/slide softly, never bounce like arcade UI.
- Puzzle objects respond immediately but settle gently.
- Success animations should be satisfying but not flashy.
- Reduced motion mode replaces camera movement with fades.
- Haptics should be light and rare.

## 14.4 Implementation

Use Unity Animator or DOTween-like tweening. Centralize animation timings in `MotionTokens`.
# 15. Audio Design Direction — Expanded


## 15.1 Audio Goals

The audio must create sacred atmosphere while preserving puzzle clarity. It should never feel like background stock meditation music.

## 15.2 Audio Layers

| Layer | Use |
|---|---|
| Ambient bed | realm identity |
| Object sound | touch feedback |
| Puzzle signal | correct/incorrect state |
| Reward swell | completion |
| Voice | Vāk guidance |
| UI sound | navigation and cards |

## 15.3 Sound Puzzle Accessibility

Every audio puzzle must have:
- visual waveform/ring equivalent,
- haptic equivalent if possible,
- subtitles for voice,
- sound test in settings,
- mute-compatible path.

## 15.4 MVP Audio Assets

- 1 app ambience loop.
- 1 Agni realm ambience loop.
- 5 object interaction sounds.
- 3 success sounds.
- 3 hint/open/close UI sounds.
- Placeholder Vāk voice or text-only mode.

## 15.5 Sacred Audio Rule

No actual mantras in MVP unless reviewed and licensed. Use abstract resonant tones.
# 16. Content Strategy for Rig Veda-Inspired Learning — Expanded


## 16.1 Content Mission

Teach through curiosity. Make players feel that ancient knowledge is layered, poetic, and alive, without pretending the game is a scripture teacher.

## 16.2 Content Types

| Type | Length | Purpose |
|---|---:|---|
| Clue | 8–18 words | guide puzzle mood |
| Hint | 8–25 words | help solve |
| Wisdom Card Short | 25–45 words | immediate learning |
| Codex Deep Note | 150–300 words | optional learning |
| Scholar Note | 300–600 words | reviewed deeper context |
| Glossary Entry | 40–90 words | explain term |
| Source Note | short | direct source/licensing info |

## 16.3 Review Workflow

1. Game writer drafts placeholder.
2. Cultural researcher checks theme.
3. Sanskrit/Vedic consultant reviews term usage.
4. UX writer simplifies.
5. Legal/licensing checks quotes/audio.
6. Content lead approves.
7. Content JSON updated.

## 16.4 Content Schema

```json
{
  "id": "agni_intro_01",
  "type": "wisdom_card",
  "status": "placeholder_review_required",
  "title": "Agni — The Inner Flame",
  "shortText": "Fire begins the journey. In this realm, the flame represents attention and awakening.",
  "deepText": "To be written after expert review.",
  "terms": ["Agni", "Jyoti"],
  "sourceNotes": [],
  "review": {
    "cultural": "pending",
    "sanskrit": "pending",
    "legal": "pending"
  }
}
```

## 16.5 Content Red Lines

- Do not make claims like “playing this grants blessings.”
- Do not claim exact historical reconstruction unless verified.
- Do not invent Sanskrit terms to sound ancient.
- Do not quote translations without rights/review.
# 17. Cultural Sensitivity Rules — Expanded


## 17.1 Production Rules

- Use conservative interpretation.
- Prefer symbolic framing.
- Review all Sanskrit.
- Avoid direct mantras in gameplay prototype.
- Add cultural credits.
- Add “inspired by” disclaimer.
- Provide report/contact route for cultural concerns.
- Do not use sacred images in monetized cosmetics without review.
- Do not gamify devotion, blessings, or ritual merit.

## 17.2 Deity and Symbol Usage

Deities may appear as themes, symbols, forces, or scholarly references. They should not be:
- playable fighters,
- enemies,
- pets,
- tradable cards,
- power boosters,
- randomized rewards.

## 17.3 Copy Tone

Use:
- “associated with”
- “symbolically represented here as”
- “this game interprets the theme as”
- “inspired by”

Avoid:
- “this is the true meaning”
- “this gives divine power”
- “unlock god mode”
- “control”
- “defeat”
# 18. Monetization Model — Expanded


## 18.1 Recommended Monetization

Use a respectful premium model:

- Free prologue + first 3 levels.
- One-time full unlock.
- Optional expansion packs.
- Optional art/audio packs.
- No forced ads.
- No loot boxes.
- No randomized sacred rewards.

## 18.2 Premium Unlock Screen Rules

- Should feel like opening the next chapter, not a hard paywall.
- Do not interrupt puzzle success with a purchase wall.
- Show value clearly: chapters, puzzles, Codex, offline mode, soundscapes.
- Keep pricing localized.
- Include family/student/community pricing as later strategy.

## 18.3 What Can Be Sold

Acceptable:
- Full game.
- Expansion chapters.
- Soundscape albums.
- Art book.
- Family/classroom pack.
- Non-sacred visual ambience themes after review.

Avoid:
- Mantra packs as power-ups.
- Blessings.
- Sacred shortcuts.
- Streak protection.
- Random rewards.
# 19. Retention Strategy Without Dark Patterns — Expanded


## 19.1 Return Motivation

The game should invite return through peace, beauty, curiosity, and progress.

## 19.2 Daily Flame Quest

Daily quest design:
- 3-minute puzzle.
- No streak punishment.
- Uses previously learned mechanics.
- Rewards one small reflection or visual fragment.
- Available offline with rotating local pool.

Copy:
“The flame waits for you.”

## 19.3 Weekly Reflection

A weekly non-time-sensitive puzzle linked to a broader theme such as dawn, water, silence, or order.

## 19.4 Notification Tone

Notifications, if enabled:
- No guilt.
- No urgency.
- No FOMO.
- No “you lost your streak.”

Good:
“A small flame is waiting in the mandala.”

Bad:
“Come back now or lose progress!”

## 19.5 Progression

Track:
- Mandala rings restored.
- Wisdom cards unlocked.
- Puzzles completed.
- Reflection notes optional.

Do not track:
- Devotion score.
- Purity score.
- Blessing level.
# 20. Accessibility Guidelines — Expanded


## 20.1 Accessibility Baseline

Accessibility is core to the game’s sacred calm. If players cannot see, hear, read, or physically perform a mechanic, the experience fails.

## 20.2 Visual

- High contrast mode.
- Large text mode.
- Reduced particles.
- Reduce bloom option.
- No color-only puzzle logic.
- Labels for symbols when needed.

## 20.3 Audio

- All voice has subtitles.
- Sound puzzles have waveform/ring visuals.
- Haptics can substitute rhythm.
- Mute mode remains playable.
- Separate sliders: music, ambience, voice, SFX.

## 20.4 Motor

- Large touch targets.
- One-hand mode.
- Adjustable drag sensitivity.
- No rapid tap mechanics.
- Hold durations adjustable.
- Skip puzzle option after repeated attempts.

## 20.5 Cognitive

- Clear hint ladder.
- Replay clue.
- Observe mode.
- Simple language.
- Optional deep notes.
- No pressure timers in core story.

## 20.6 Implementation Settings Model

```json
{
  "highContrast": false,
  "largeText": false,
  "reducedMotion": false,
  "reducedParticles": false,
  "muteAll": false,
  "subtitles": true,
  "haptics": true,
  "oneHandMode": false,
  "holdDurationMultiplier": 1.0,
  "timingAssist": false
}
```
# 21. MVP Feature List — Expanded


## 21.1 MVP Definition

The MVP is not the smallest technical demo. It is the smallest polished experience that proves the fantasy: sacred spatial knowledge treasure hunt.

## 21.2 Must-Have Features

### Gameplay
- Five Mandala 1 levels.
- Light alignment mechanic.
- One memory mechanic.
- One sound/visual resonance mechanic.
- One tile rotation mechanic.
- One hidden reveal mechanic.

### UX
- Splash.
- Title.
- Prologue.
- Mandala map.
- Puzzle room.
- Hint overlay.
- Success flow.
- Wisdom card unlock.
- Codex.
- Settings/accessibility.

### Tech
- Unity project.
- Local save.
- Data-driven content.
- ScriptableObject configs or JSON.
- Scene loading.
- Audio manager.
- Basic analytics event interface.
- Build settings for Android/iOS.

### Art
- Placeholder geometry acceptable for Codex build.
- Clear naming so artists can replace assets.
- Basic lighting and particles.
- UI mock components.

## 21.3 MVP Acceptance

The MVP is ready for user testing when:
- Full first-time flow works.
- All five levels complete.
- Progress persists after app restart.
- Codex contains unlocked cards.
- Settings persist.
- App runs on target phone.
- No critical console errors.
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
# 24. Data Model for Player Progress — Expanded


## 24.1 Player Profile

```json
{
  "playerId": "local_guid",
  "displayName": "Seeker",
  "language": "en",
  "createdAt": "2026-06-12T00:00:00Z",
  "lastPlayedAt": "2026-06-12T00:00:00Z",
  "currentMandalaId": "mandala_01",
  "currentLevelId": "m1_l1_first_flame",
  "completedOnboarding": false,
  "premiumUnlocked": false,
  "settings": {
    "audio": {
      "master": 1.0,
      "music": 0.8,
      "sfx": 0.9,
      "voice": 0.9
    },
    "accessibility": {
      "highContrast": false,
      "largeText": false,
      "reducedMotion": false,
      "subtitles": true,
      "haptics": true
    }
  }
}
```

## 24.2 Mandala Config

```json
{
  "id": "mandala_01",
  "number": 1,
  "title": "The Gate of Agni",
  "subtitle": "The Flame of Beginning",
  "theme": "fire, attention, awakening",
  "status": "available",
  "levels": [
    "m1_l1_first_flame",
    "m1_l2_copper_angle",
    "m1_l3_ember_path",
    "m1_l4_hidden_heat",
    "m1_l5_agni_seal"
  ],
  "rewardId": "reward_jyoti_fragment_01"
}
```

## 24.3 Level Config

```json
{
  "id": "m1_l1_first_flame",
  "mandalaId": "mandala_01",
  "title": "The First Flame",
  "puzzleType": "light_alignment",
  "sceneName": "04_PuzzleRoom_Agni_01",
  "clueId": "clue_first_flame_01",
  "hintIds": ["hint_first_flame_01", "hint_first_flame_02"],
  "rewardCardId": "agni_intro_01",
  "difficulty": 1,
  "unlockRequirement": null
}
```

## 24.4 Save Data

```json
{
  "version": 1,
  "profile": {},
  "mandalaProgress": {},
  "levelProgress": {},
  "unlockedCards": [],
  "dailyQuest": {
    "lastCompletedDate": null,
    "completedDates": []
  }
}
```

## 24.5 Event Payload Example

```json
{
  "event": "puzzle_completed",
  "levelId": "m1_l1_first_flame",
  "puzzleType": "light_alignment",
  "attempts": 3,
  "hintUsed": true,
  "completionTimeSeconds": 412
}
```
# 25. Sample UI Copy — Expanded

| Context | Copy |
| --- | --- |
| Splash | Ṛta Quest<br>Hunt of the Hidden Hymns |
| Entry | Welcome, Seeker.<br>The path is not ahead of you.<br>It is hidden in what you notice. |
| Primary CTA | Enter the Mandala |
| First Clue | Light does not force the door. It finds the angle. |
| Hint 1 | Watch where the light fades. |
| Hint 2 | Turn each mirror until the beam continues. |
| Success | The first flame remembers you. |
| Reward CTA | Receive Fragment |
| Wisdom Title | Agni — The Inner Flame |
| Wisdom Short | Fire begins the journey. In this realm, the flame represents attention and awakening. |
| Codex CTA | Add to Codex |
| Daily Quest | A small mystery waits for your attention. |
| Missed Day | The flame is not lost. Return when you are ready. |
| Settings | Shape the journey for your comfort. |
| Accessibility | Make the mandala easier to see, hear, and move through. |


## 25.1 Copy Rules for Codex

- Store all copy in JSON.
- Do not hardcode strings in UI scripts.
- Support future localization.
- Keep poetic copy short.
- Add `reviewStatus` to cultural content.
# 26. Art Prompts for Key Screens — Expanded

## Splash Screen

Create a premium mobile game splash screen for Ṛta Quest. A single glowing diya flame floats in deep cosmic indigo. The flame slowly forms a subtle golden mandala behind the title. Minimal sacred luxury, antique gold, copper accents, soft particles, peaceful temple-like atmosphere, cinematic mobile UI, no clutter, no cartoon style.

### Negative Prompt
No cartoon gods, no weapons, no neon fantasy, no clutter, no aggressive RPG UI, no fake Sanskrit decoration, no casino reward effects.

## Mandala Map

Create a world-class mobile game mandala map with 10 circular mandala gates in a cosmic ring. Deep indigo background, antique gold lines, saffron glow, copper details, subtle temple architecture, sacred geometry, minimal premium UI, central glowing diya button.

### Negative Prompt
No cartoon gods, no weapons, no neon fantasy, no clutter, no aggressive RPG UI, no fake Sanskrit decoration, no casino reward effects.

## Agni Puzzle Chamber

Create a cinematic puzzle chamber called The Gate of Agni. Sandstone temple at dawn, central unlit flame bowl, three copper mirrors, golden sunlight from east, carved mandala floor, soft dust particles, minimal UI.

### Negative Prompt
No cartoon gods, no weapons, no neon fantasy, no clutter, no aggressive RPG UI, no fake Sanskrit decoration, no casino reward effects.

## Wisdom Card

Create a palm-leaf manuscript reward card opening with a golden flame symbol. Title Agni — The Inner Flame. Deep indigo background, antique gold glow, copper border, calm reverent mood.

### Negative Prompt
No cartoon gods, no weapons, no neon fantasy, no clutter, no aggressive RPG UI, no fake Sanskrit decoration, no casino reward effects.

## Codex

Create a sacred manuscript archive UI with collected wisdom cards arranged as palm-leaf manuscripts inside a cosmic temple archive. Minimal sacred luxury, readable cards, copper icons, soft gold highlights.

### Negative Prompt
No cartoon gods, no weapons, no neon fantasy, no clutter, no aggressive RPG UI, no fake Sanskrit decoration, no casino reward effects.

## Cosmic Void

Create the final realm: dark cosmic ocean, floating golden question glyphs, distant dawn horizon, subtle mandala geometry, quiet mystery, no combat, philosophical atmosphere.

### Negative Prompt
No cartoon gods, no weapons, no neon fantasy, no clutter, no aggressive RPG UI, no fake Sanskrit decoration, no casino reward effects.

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
