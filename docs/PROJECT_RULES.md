# Project rules

These apply to both developers and every AI agent.

## Ask David first
- Deleting work, rewriting Git history or any other step that can't be undone
- Spending money, including subscriptions, paid assets and store fees
- Publishing anything, or making private code or files visible to others
- Changing the Unity version, or upgrading the existing project

Never touch other projects on either laptop, including InfiniteObjectLab.

## Honesty
- A task is done only when someone has seen it work in Unity or on a phone. Generated code that has not run is "written", not "done".
- Never claim Unity access without a successful Editor operation in that session.
- Label guesses as guesses. Find the cause of an error before changing settings.

## Working in the project
- Each task has one owner, and the owner is the only one who edits its files. Two people or agents never edit the same script, scene or prefab at once.
- Don't overwrite uncommitted work. If you find changes you didn't make, stop and ask whose they are.
- Move, rename and delete assets inside Unity, never in Finder or Explorer, so their .meta files stay correct.
- Objects placed by hand are protected. Generators change only objects they created (see ARCHITECTURE.md).
- Prefer simple solutions. Don't rewrite a system that works.
- Record every third-party asset in ASSETS.md before it is committed.

## Git
- `main` must always open in Unity without Console errors.
- Do each task on its own short branch: `david/<task>`, `partner/<task>`, `claude/<task>` or `codex/<task>`.
- Finished branches go into `main` through a pull request that David approves.
- Pull before you start. Commit small, working steps, and always commit before a large change or a Scene Fusion session.
- If Git reports a conflict in a scene or prefab, stop and follow "Scene conflicts" in SETUP.md.
- Never commit passwords, API keys or signing keys.

## Scene Fusion sessions
Use these only once TASKS.md shows that live collaboration has been verified.
1. Both people commit or stash their work and pull the same commit.
2. The host opens the scene and starts the session. The other person joins after the scene has finished syncing.
3. Don't rename or delete assets or edit scripts during a session.
4. The host leaves last, saves, and is the only one to commit the scene.
5. The other person runs `git stash -u` to set their copy aside, then pulls the host's commit.

## Language and style
- Speak and document in English. All in-game text is natural Bahasa Indonesia.
- Code names and comments are in English.
- Explain technical choices to the team in beginner-friendly words.

## Keeping these documents useful
- Each fact lives in one file. Link to it instead of copying it.
- Start of session: read SESSION_HANDOFF.md and your row in TASKS.md.
- End of session: update your rows in TASKS.md. David's side also updates SESSION_HANDOFF.md. Update PROGRESS.md, CHANGELOG.md and BUGS.md only if something changed.

## End-of-session report to David
Phase, completed tasks, features verified working, files changed, tests and results, bugs, blockers, next priorities, tasks for David, tasks for his partner, remaining effort and spending. Report finished milestones, never invented percentages.
