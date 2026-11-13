# Project instructions

## Communication

- Communicate only in English or Roman-script Hinglish. Do not use Hindi/Devanagari script in user-facing messages.

## Game-development skills

- Automatically select and use relevant available skills for each task, including skills the user provides or installs later. Do not wait for the user to name a skill, remind you, or approve routine skill selection.
- Combine complementary skills when the work benefits from them, and reconsider the selection when the task changes. Read the selected skills and their needed references; do not load unrelated skills merely because they are installed.
- Skill selection does not expand task scope or authorization for external actions. Respect each skill's actual applicability, explicit-only triggers, and the user's latest instructions.

- For all project work in this folder, read and follow `.agents/skills/game-project/SKILL.md`. It routes tasks through the imported game-development collection and selects only relevant guidance.
- Start game-development tasks with `.agents/skills/router/SKILL.md`; reuse the selected guidance until the task changes.
- Skills are installed flat at `.agents/skills/<skill-name>/SKILL.md`. Upstream references to `skills/<category>/<skill-name>/SKILL.md` resolve to that local path. Each skill's own `references/`, `scripts/`, and `assets/` remain relative to its folder.
- Keep this project's Unity version and package choices. Read `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` before choosing engine APIs; catalog version baselines do not authorize upgrades.
- The imported collection's source revision, original-to-installed paths, and license notices are in `.agents/gamedev-source/`.

## Godot MCP preference

- For every current or future project under `C:\Users\adf11\Downloads\game`, proactively use the Coding-Solo Godot MCP server whenever Godot editor control, project inspection, running/debugging, scene operations, or UID management is relevant. The user does not need to request it again or approve routine tool selection.
- Detect the target project's engine first. Use Godot MCP for Godot tasks; preserve the existing engine of other projects.
- The shared local installation is `.tools/godot-mcp`; Codex connection settings are in this folder's `.codex/config.toml`. Child projects should reuse this installation.
- Godot Engine is a separate prerequisite. If engine operations fail, locate its executable and set `GODOT_PATH` in the server configuration. Report missing prerequisites honestly.
