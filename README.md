<p align="center"><img src=".github/icon.png" width="96" alt="SteadyHead"></p>

# SteadyHead

XR comfort and interaction audit for Unity, based on Meta's Horizon OS guidelines.

**Move the player, not their lunch.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Scans the open XR scene in the Editor: UI distance from the camera, target size in degrees, spacing between targets, which locomotion and comfort options exist, and anything that moves the camera without the player.
- Reviews what a scan cannot measure against the same guidelines: acceleration and elevation changes, seated play and height, panel facing, head-locked UI, photosensitivity and the accessibility checklist.
- Reports each finding with a severity, the measured value, its Meta source and a concrete fix, in the shared LudoGrade findings format.
- Lists what still needs a person in the headset to confirm.

## Install

**Agent skill.** In the open [Agent Skills](https://agentskills.io) format, so it runs in Claude Code, Codex, Cursor, GitHub Copilot and other agents that read SKILL.md files. Copy `skills/steadyhead` into your agent's skills folder (for Claude Code: `.claude/skills/`), or:

```
npx skills add AntreasKouloumis/SteadyHead
```

**Unity package (optional).** Editor scan with a window and JSON export. In Unity, **Window > Package Manager > + > Install package from git URL...**:

```
https://github.com/AntreasKouloumis/SteadyHead.git?path=/Packages/com.ludograde.steadyhead
```

Requires Unity 6.0 or newer. Works with the XR Interaction Toolkit and the Meta Interaction SDK without depending on either.

## Use

Open **Window > Analysis > SteadyHead**, scan the scene and export the report, then ask your agent to audit it, or run `/steadyhead` in Claude Code. Without Unity, point the agent at the scene and scripts and it applies the same rules by reading the files.

## Sources

- [Meta: Locomotion best practices](https://developers.meta.com/horizon/design/locomotion-best-practices)
- [Meta: Locomotion comfort and usability](https://developers.meta.com/horizon/design/locomotion-comfort-usability)
- [Meta: Hands UI best practices](https://developers.meta.com/horizon/design/hands-ui-best-practices)
- [Meta: Hit targets](https://developers.meta.com/horizon/design/styles_inputs_hit_targets)
- [Meta: Accessibility checklist](https://developers.meta.com/horizon/design/accessibility-checklist)

## Status

In development. Skill, references and Editor scan are in place; audits of XR sample scenes come next.

## License

MIT. See [LICENSE](LICENSE).
