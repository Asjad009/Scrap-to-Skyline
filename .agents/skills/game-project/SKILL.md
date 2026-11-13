---
name: game-project
description: Apply the imported game-development skill collection to project work in the game folder, selecting Unity and task-specific guidance for implementation, debugging, design, assets, testing, and builds.
---

# Game Project

Use this entry point for work in the project rooted three directories above this skill. The project-level AGENTS.md makes this guidance apply to all project work.

## Select relevant guidance

For game-development tasks, read [the router](../router/SKILL.md) and follow its engine and task selection. Read only the selected skills and the supporting references needed for the task. Reuse them until the task changes. For project administration or documentation with no matching game-development concern, handle the request directly without forcing an unrelated engine skill.

The imported skills have a flat installation layout: resolve upstream paths such as `skills/unity/unity-physics/SKILL.md` to `../unity-physics/SKILL.md` from this folder. Resolve every skill name to its sibling folder; resolve a skill's bundled resources relative to that skill. The source-to-local mapping is in `../../gamedev-source/installation.json`.

## Bind to this project

This is an existing Unity project. Read `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` from the project root to select compatible APIs; inspect `Packages/packages-lock.json` when resolved package versions matter. At import time it uses Unity 6000.6.7f1. The collection's Unity 6000.3 baseline does not override the project's actual version or authorize an engine or package migration.

For C# gameplay work, use `unity-csharp-scripting` plus the router's matching task skills. Use `unity-build-pipeline` for builds, `unity-input-system` for the installed Input System, and other engine or cross-engine skills only when relevant. Existing project architecture and the user's requested scope guide how examples are adapted.

The original collection is pinned in `../../gamedev-source/installation.json`; its LICENSE and NOTICE are preserved alongside that record. Imported skill folders are unmodified. Updating them is a separate task; this skill does not fetch updates or run bundled scripts automatically.
