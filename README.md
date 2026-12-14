# SteadyHead

XR comfort and interaction audit for Unity, based on Meta's Horizon OS guidelines.

**Move the player, not their lunch.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Checks locomotion, camera motion, frame rate, UI placement and interaction against Meta's Horizon OS design guidelines.
- Flags what is likely to cause discomfort and which players it affects.
- Reports each finding with a severity, the evidence, its source and a fix.

## How it works

An agent skill in the open [Agent Skills](https://agentskills.io) format, plus a Unity package. The skill runs in any agent that reads SKILL.md files, including Claude Code, Codex, Cursor and GitHub Copilot. The package works in the Unity Editor without an agent.

## Status

In development.
