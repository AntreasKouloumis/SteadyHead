# Changelog

## Unreleased

- Agent skill (SKILL.md): runs the Editor scan, reviews the judgment rules, writes SH findings with severity and Meta sources, and lists what to verify in the headset.
- References: comfort rules (locomotion options, smooth turning, vignettes, speeds, acceleration, camera authority, seated play, frame rate, photosensitivity) and interaction rules (touch and far UI distance, the 0.5 to 0.8 m band, target size and spacing, panel facing, field of view, accessibility).
- Unity Editor package: ComfortRules, SceneAuditor, the SteadyHead window and a JSON report, with Edit Mode tests for every threshold and the report format.
- Claude Code plugin wrapper with the /steadyhead command.
- Fixture-scene tests: the scene scan runs on fixtures built in code for the dead band, small and crowded targets, a clean panel, a head-locked canvas, an animated camera and smooth movement without comfort options.
