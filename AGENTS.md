# AGENTS.md

Instructions for Codex and any other coding agent. Claude Code reads CLAUDE.md instead.

1. Read docs/PROJECT_RULES.md and docs/SESSION_HANDOFF.md before doing anything. They apply to you in full.
2. Find your task in docs/TASKS.md. Work only on a task whose owner is you, and only on the files it names.
3. CLAUDE.md has a table of the other documents. Open the ones your task needs.

## Your role
- Claude Code is the main implementer. You are the second developer, reviewer and tester.
- Agents cannot message each other. Leave findings in docs/BUGS.md and unfinished work in docs/SESSION_HANDOFF.md.
- When reviewing, report problems first and do not rewrite working code unless the task says so.
- If you have no connection to the Unity Editor, say that your change is uncompiled and untested in Unity.
