# Interaction rules

UI placement, target size and accessibility rules from Meta's Horizon OS design guidelines, with the numbers the SteadyHead audit checks.

## ui-distance-touch: direct touch within reach (editor)

- **Rule:** panels meant for direct touch (poke) sit about 42 to 46 cm from the user; stay under about 46 cm for direct touch.
- **Check:** world-space canvases or interactables with poke interaction farther than 0.46 m from the camera.
- **Source:** [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)

## ui-distance-far: far UI between 0.8 and 3 m (editor)

- **Rule:** UI used by ray or gaze is comfortable from about 0.8 m to 3 m; do not place indirect UI closer than 0.8 m.
- **Check:** world-space canvases without poke interaction closer than 0.8 m or farther than 3 m.
- **Source:** [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)

## ui-dead-band: avoid 0.5 to 0.8 m (editor)

- **Rule:** avoid the band of about 0.5 to 0.8 m: either keep a panel under about 46 cm or push it to 1 m or more.
- **Check:** any world-space canvas between 0.5 m and 0.8 m.
- **Source:** [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)

## target-size: big enough to hit (editor)

- **Rule:** interactive elements at least 48 dp by 48 dp (Meta gives about 22 mm of physical target at touch distance), primary controls 60 dp for hand tracking, and a minimum angular size of about 2.5 to 3 degrees for both touch and ray. Design for the least precise input the app supports.
- **Check:** UI selectables and interactable colliders whose smaller side subtends less than 2.5 degrees from the camera at their position.
- **Source:** [Meta: Hit targets](https://developers.meta.com/horizon/design/styles_inputs_hit_targets), [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)

## target-spacing: room between targets (editor)

- **Rule:** at least 12 mm between adjacent interactables, so hit areas do not overlap and trigger the wrong action.
- **Check:** UI selectables on the same world-space canvas closer than 12 mm edge to edge.
- **Source:** [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)

## panel-facing: panels face the user (judgment)

- **Rule:** panels face the user in pitch and yaw with roll constrained; for touch, put frequently used elements in the lower half; if a panel moves in depth, keep its angular size constant. Sustained reaching and raised arms cause fatigue, so lower placement is better.
- **Source:** [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)

## field-of-view: keep content in view (judgment)

- **Rule:** keep important content in view without head movement; do not fix content statically in front of the camera; avoid content at the far periphery.
- **Check:** canvases parented to the camera (head-locked) are a finding unless they are brief notifications.
- **Source:** [Meta: Comfort](https://developers.meta.com/horizon/design/comfort)

## accessibility: the checklist (judgment, partly editor)

From Meta's accessibility checklist, the items an audit can look for in a project:

- text contrast of 4.5:1 for normal text and 3:1 for large text and UI;
- colour never the only signal;
- subtitles, or play without audio;
- feedback through more than one sense (visual, audio, haptic);
- one-handed play and remappable controls;
- turning the view without moving the head;
- seated or standing play with all interactions reachable from a fixed position;
- no timing-only actions without an alternative;
- every gesture has an alternative.

- **Source:** [Meta: Accessibility checklist](https://developers.meta.com/horizon/design/accessibility-checklist)

## haptics-not-shake (judgment)

- **Rule:** in XR, give impact feedback with haptics and audio, not camera shake. This follows from two of Meta's rules: keep the virtual camera aligned with the player's head (camera-authority in comfort-rules.md), and signal interactions through more than one sense. JuicePack's `HapticPulse` sends controller impulses with a player setting.
- **Source:** [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability), [Meta: Accessibility checklist](https://developers.meta.com/horizon/design/accessibility-checklist)
