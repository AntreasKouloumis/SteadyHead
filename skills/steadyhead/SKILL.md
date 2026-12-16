---
name: steadyhead
description: Audits Unity XR scenes for comfort and interaction against Meta's Horizon OS design guidelines (locomotion options, vignettes, camera control, UI distance, target size and spacing, seated play, accessibility), with an Editor scan for the measurable rules and a review for the rest. Use when the user builds for Quest or other VR or MR headsets and asks about motion sickness, comfort, VR UI, hand tracking UI, or whether their scene follows Meta's guidelines.
---

# SteadyHead

Check an XR scene against Meta's Horizon OS comfort and interaction guidelines. The Unity package measures what can be measured in the Editor (UI distances, target sizes, which locomotion and comfort options exist, camera rigs moved by something other than the player); you review the rest against the catalog. Report in the LudoGrade findings format.

## What you need

- The Unity project with the XR scene open, or the scene's scripts and prefabs.
- The interaction model: controllers, hand tracking, or both; poke (direct touch), ray, or both. Design for the least precise input the app supports.
- The play mode: standing, seated, roomscale. If unknown, assume both seated and standing must work, as Meta asks.

## Step 1: Run the audit

**With the project open:** ask the user to open **Window > Analysis > SteadyHead**, pick the XR camera if it is not found automatically, click **Scan open scene**, then **Export report**. The report lands in `SteadyHeadReports/`.

**Without Unity:** read the scene and prefab files and the scripts, and apply the `editor` checks in the references by hand. Say in the result that the numbers were read from files, not measured.

## Step 2: Read the report

The report has one entry per check that fired, with the rule id, the object path in the scene, the measured value (distance in metres, angular size in degrees, spacing in millimetres) and the limit. It also lists which locomotion and comfort components it found, so you can see what is present, not only what failed.

## Step 3: Review the judgment rules

Go through every rule marked `judgment` in [references/comfort-rules.md](references/comfort-rules.md) and [references/interaction-rules.md](references/interaction-rules.md). Read the locomotion, camera and UI code for each one: acceleration and elevation changes, seated mode and height, panel facing, head-locked UI, photosensitivity risks, and the accessibility checklist. Quote the file and line for each finding.

Also check feedback: if the project shakes the camera on impacts, that is a finding; recommend haptics and audio instead (JuicePack's `HapticPulse`).

## Step 4: Write the findings

One finding per rule broken, merging objects that break the same rule for the same reason. Use [references/findings-format.md](references/findings-format.md). SteadyHead ids are `SH-001`, `SH-002` and so on, and `version` is `0.1.0`. Write the JSON object with `tool`, `version`, `target` and `findings` when writing a file.

**Severity:**

- `critical`: likely to make players sick or unable to play: continuous locomotion with no teleport or snap turn alternative, a camera moved without player input, interactions that cannot be done seated when the app claims seated support.
- `major`: a measurable breach of a Meta rule in a common interaction: UI in the 0.5 to 0.8 m band, targets under 2.5 degrees, no vignette with smooth movement, speeds well above running.
- `minor`: a breach in a rare interaction, or a small margin.
- `info`: a recommendation, such as comfort presets or a seated-mode prompt in the tutorial.

**Confidence:** `high` for measured `editor` checks; `medium` for judgment rules read from code; `low` when the behaviour depends on runtime state you could not see.

**Fix:** the concrete change: move the panel to 0.45 m or 1 m, scale the button up to the angle needed at its distance, add a `SnapTurnProvider` and a `TeleportationProvider`, add a `TunnelingVignetteController`, remove the `Animator` from the camera rig. **Source:** the rule's Meta page.

## Step 5: Present the result

1. One line: the number of findings by severity, and the locomotion and comfort options found.
2. The findings, sorted by severity.
3. What to verify on a headset: each judgment finding that needs a person in the headset to confirm.

Offer to apply the fixes. After changes to locomotion or effects, suggest a HitchHunt capture on the device, since a steady frame rate is part of comfort.

## Limits

- The Editor scan checks the open scene in edit mode. UI or rigs created at runtime need a scan in Play mode or a code review.
- Meta's guidelines change. Rule numbers come from the pages linked in the references; re-check them before a release.
