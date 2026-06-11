# UX Screen Specification — Ṛta Quest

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
