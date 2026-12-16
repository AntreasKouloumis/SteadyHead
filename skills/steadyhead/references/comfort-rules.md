# Comfort rules

Locomotion and comfort rules from Meta's Horizon OS design guidelines. Each rule has an id, how to check it, and whether the SteadyHead Editor audit checks it (`editor`) or it needs a person or the agent to judge (`judgment`).

The root principle in Meta's guidance: motion sickness comes from mismatches between what the eyes see and what the body feels, so reduce sensory mismatch wherever the design allows, and when it cannot follow the fundamentals, still find ways to lower the risk.

## loco-options: offer comfort choices (editor)

- **Rule:** offer teleport, free movement and snap turn, so each player can pick what they tolerate. Meta suggests comfort presets (Recommended, Comfortable, Advanced) plus customisable options.
- **Check:** the scene has a teleport provider and a snap turn provider alongside any continuous move or turn provider (XR Interaction Toolkit or Meta Interaction SDK).
- **Source:** [Meta: Locomotion best practices](https://developers.meta.com/horizon/design/locomotion-best-practices), [Meta: Accessibility checklist](https://developers.meta.com/horizon/design/accessibility-checklist)

## smooth-turn-opt-in: smooth turning is opt-in (editor)

- **Rule:** smooth turning should be an opt-in feature with carefully tuned speed and acceleration; snap turns reduce vection.
- **Check:** a continuous turn provider is present without a snap turn provider, or is the default.
- **Source:** [Meta: Locomotion best practices](https://developers.meta.com/horizon/design/locomotion-best-practices)

## vignette: narrow the view during movement (editor)

- **Rule:** darken or occlude the edges of the view during movement to limit optic flow.
- **Check:** continuous movement is present without a tunnelling vignette (for example the XR Interaction Toolkit's `TunnelingVignetteController`).
- **Source:** [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability)

## speed: match real walking and running (editor, from data)

- **Rule:** match avatar speeds to the real world: about 1.4 m/s walking and 2.8 m/s running. Prefer fixed speeds switched instantly over continuous ramps.
- **Check:** continuous move provider speeds well above running speed.
- **Source:** [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability)

## acceleration: brief and rare (judgment)

- **Rule:** keep acceleration events brief and infrequent; keep the camera at a steady height and change elevation only when needed, by teleport or a gradual transition; slow down before stopping on a collision.
- **Check:** read the locomotion and camera code for ramps, bobbing, knockback and elevation changes.
- **Source:** [Meta: Locomotion best practices](https://developers.meta.com/horizon/design/locomotion-best-practices), [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability)

## camera-authority: the player owns the camera (editor)

- **Rule:** keep the virtual camera aligned with the player's real head. Never move the camera without the player's input: no animated camera rigs, no head bob, no camera shake. When forced movement is needed, make it predictable (for example an avatar that moves ahead and stops so the camera can catch up and decelerate smoothly).
- **Check:** an `Animator` or `Animation` on the XR rig or its camera, or a component whose name suggests shake or bob on the camera hierarchy.
- **Source:** [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability)

## seated: support seated play (judgment)

- **Rule:** support seated play unless the app is fundamentally incompatible; offer seated or standing early, such as in the tutorial; include artificial turning, since not all chairs spin; default the camera height to the player height the system reports, with options, not to device height above the floor alone.
- **Check:** look for a seated mode, a height setting and artificial turning.
- **Source:** [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability)

## frame-rate: hold the frame rate (judgment, HitchHunt)

- **Rule:** keep a consistent frame rate to prevent judder.
- **Check:** run HitchHunt on a Quest capture at 72 or 90 Hz.
- **Source:** [Meta: Locomotion best practices](https://developers.meta.com/horizon/design/locomotion-best-practices)

## photosensitivity and breaks (judgment)

- **Rule:** flashing or patterned images can trigger seizures in a small part of the population; Meta points to ISO 9241-391:2016 for image safety. Do not encourage excessive use without breaks; let players pause and resume easily.
- **Source:** [Meta: Best practices overview](https://developers.meta.com/horizon/design/bp-overview)
