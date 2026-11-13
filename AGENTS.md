# Project rules

- Communicate only in English or Roman-script Hinglish.
- Prototype mode, deadline 2 weeks. No approval gates. Phone testing does not block gameplay work.
- Do not re-verify APKs, hashes, ADB or environment unless asked.
- One task per prompt. If something already exists, improve it instead of rebuilding, and say what existed.
- Write code, not reports. No new .md files, no patches, no hash receipts. Update PROJECT_STATUS.md with max 5 lines per task.
- Run only affected tests per task; full suites only before an Android build.
- If something fails twice, stop and report the exact error.
- Tunable numbers (costs, rewards, speeds, capacities) live in ScriptableObjects.
- Gemini works on gemini/* branches in .utmp worktrees; Codex merges them into main.
