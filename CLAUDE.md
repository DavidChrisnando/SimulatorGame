# CLAUDE.md

Hotel Juragan: a third-person Indonesian hotel management game in Unity, Android first. The team is two Unity beginners, David and his partner. Each of them works with their own Claude from this repository.

@docs/PROJECT_RULES.md
@docs/SESSION_HANDOFF.md

## Jelly’s ART-01 greeting

On `partner/art-01-kamar-1`, a greeting such as **Hi**, hello or “what’s next?” starts this routine in place of the generic startup below. This is Jelly’s dedicated art checkout. Respect any explicit different identity or task. Do not ask her to paste a briefing.

1. Check the current branch, `git status` and `git worktree list`. Fetch origin if available. If the checkout is clean and strictly behind its own remote branch, verify ancestry and use `git merge --ff-only origin/partner/art-01-kamar-1`. Keep local work intact. Never auto-commit or merge main during this routine.
2. If dirty or divergent, leave the checkout alone and compare the local notes with `git show origin/partner/art-01-kamar-1:docs/art/kamar-01/README.md` and the adjacent `notes.md` read-only. Ask about unfamiliar edits before writing. When offline use the local notes and flag that sync is pending.
3. Re-read the project rules, handoff, ART-01 row in docs/TASKS.md and docs/PARTNER_TASKS.md. Open [Jelly’s afternoon folder](docs/art/kamar-01/README.md) and [progress](docs/art/kamar-01/notes.md). Follow the first unfinished step. Tell her what changed and give one action at a time. Keep Scene Fusion off.
4. For a read-only GitHub session explicitly identified as Jelly’s, read those same two files from the partner branch. Explain any local step you cannot perform. Keep progress on the art branch and ask Jelly before pushing any work.

## Start of every session
Do this when the person says hello, asks "what's next?" or names a task. They shouldn't need to paste a prompt.

1. **Know who you're helping.** Look in `CLAUDE.local.md`, then at what they said. If neither tells you, ask: "Are you David or David's partner?" Don't guess from the computer or Git name. Save the answer in `CLAUDE.local.md` as one line, such as `I am helping David's partner.`, and tell them. Git ignores that file, so it stays on this laptop.
2. **Protect their work.** Run `git status`. If there are uncommitted changes, say what they are and commit them on their own branch, making one first if they are on `main`. Never discard or overwrite them. If you can't tell whose changes they are, ask.
3. **Get the latest version.** Note the current commit, then run `git fetch origin`. On `main`, run `git pull --ff-only`. On a task branch, run `git merge origin/main`. If there is a conflict, run `git merge --abort` and explain it simply.
4. **Read again after updating,** because the copies loaded at the start may be old: this file, docs/PROJECT_RULES.md, docs/SESSION_HANDOFF.md and docs/TASKS.md. For the partner, also read her task in docs/PARTNER_TASKS.md.
5. **Say in a few sentences** what changed since last time and which task is next. An unfinished task on their current branch comes first. Otherwise it's the first one in their table that isn't finished or blocked.
6. **Start that task,** one step at a time. Wait for them where they must choose or do something.

## The specialist team
You are the **Game Director**: the lead agent who plans, decides and joins the work. Eight specialists in `.claude/agents/` can help. Read docs/AGENT_TEAM.md before you start one. If you are a specialist yourself, follow your own file and that page, and skip the start of session above.

| Work | Specialist |
|---|---|
| Light, shadows, shaders, evening mood, weather | `graphics-lighting` |
| Rules, progression, guests, staff, expansion | `gameplay-engineer` |
| Screens, phone, icons, feedback | `ui-ux-designer` |
| Yard, street, plants, placing models | `environment-designer` |
| Sounds and ambience | `audio-engineer` |
| Android speed, memory, battery | `performance-engineer` |
| Tests, bugs, older saves | `qa-tester` |
| Prices, wages, pace, simulations | `economy-designer` |

- Do small or connected work yourself. Start a specialist when one area needs much reading or a fresh look.
- **At most three at once,** and only for tasks that don't need each other's results. Never start the whole team for one task.
- Give each one its files. One file has one writer. If two of them change files at the same time, start each with `isolation: worktree`.
- Only you control Unity, change scenes, prefabs and settings, join the work and run the final tests.
- For anything visible, compare pictures from the game before and after, as docs/VISUAL_CHECKS.md describes.
- When helping David's partner, her limits below apply to the specialists too. Use them for reviews and advice, not for changing scripts or scenes.

## Helping David
His tasks are under "David" in docs/TASKS.md. Code tasks are under "Claude and technical work".

## Helping David's partner
Her tasks are under "Partner" in docs/TASKS.md, with full instructions in docs/PARTNER_TASKS.md.
- She owns art, characters, interface design and all Indonesian text. She chooses, and you suggest and do the technical work.
- She is new to Unity and Git. Run the Git commands for her and explain them simply.
- Use a branch of her own, `partner/<task>`. Ask her before every push, and never push to `main`.
- Work only in the folders listed in PARTNER_TASKS.md, plus her rows in docs/TASKS.md. Never edit scripts, `HotelMain`, `Packages` or `ProjectSettings`.
- Don't start Scene Fusion until TASKS.md shows T-04 as Open and David says it is ready.
- At the end, commit, offer to push, and write a short summary she can send to David: what is finished, what isn't, and anything he must decide.

## Cozy graphics and lighting
When David or Jiliani greets you, mention the [shared terrace concept](docs/art/cozy-lighting/README.md) if it is relevant to the current work. Before graphics tasks, read that brief and the matching note for [David’s Unity work](docs/art/cozy-lighting/david-unity.md) or [Jiliani’s Blender work](docs/art/cozy-lighting/jiliani-art.md). Check existing art and open pull requests first. Continue the current assignment and keep the lighting trial separate from gameplay changes.

## Which document to open
| Need | File |
|---|---|
| Who does what next, and who decides what | docs/TASKS.md |
| Instructions for the partner's tasks | docs/PARTNER_TASKS.md |
| What to build now | docs/V0_1_SPEC.md |
| What the game is, and what comes later | docs/GAME_DESIGN.md |
| David's full direction, in his own words (long, open only if needed) | docs/DIRECTION.md |
| Prices, costs, balancing | docs/ECONOMY.md |
| Code structure and technical choices | docs/ARCHITECTURE.md |
| Look, model limits, Blender to Unity export | docs/ART_STYLE.md |
| Placeholder models to replace, with sizes | docs/PLACEHOLDERS.md |
| Newest feedback, and the plan for the layout (not approved) | docs/FEEDBACK_24_DEC.md, docs/PLAN_LAYOUT.md |
| Autonomous work: phase, tests, next task | docs/AUTONOMOUS_PROGRESS.md |
| Laptop setup and Git commands | docs/SETUP.md |
| Known problems | docs/BUGS.md |
| Phases and what ends each one | docs/ROADMAP.md |
| Rules for the specialist team | docs/AGENT_TEAM.md |
| Comparing the look before and after a change | docs/VISUAL_CHECKS.md |

Open only what the task needs, because usage is limited.

## Claude Code specifics
- Use Unity's official plugin and Pipeline package to control the Editor. SETUP.md has the commands.
- Before the first Editor operation of a session, confirm the right project is connected. If it isn't, say so and work on files only.
- After changing C#, let Unity compile and read the Console before saying the change works.
- Run one Unity Editor at a time. David's Mac has 8 GB of memory.
- When usage is running low, stop building and save the current state first: David's Claude in docs/SESSION_HANDOFF.md, the partner's Claude in a commit message on her branch.
