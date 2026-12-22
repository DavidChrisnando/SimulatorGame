# CLAUDE.md

Hotel Juragan: a first-person Indonesian hotel management game in Unity, Android first. The team is two Unity beginners, David and his partner.

@docs/PROJECT_RULES.md
@docs/SESSION_HANDOFF.md

## Which document to open
| Need | File |
|---|---|
| Who does what next | docs/TASKS.md |
| What the game should do | docs/GAME_DESIGN.md |
| Prices, costs, balancing | docs/ECONOMY.md |
| Code structure and technical choices | docs/ARCHITECTURE.md |
| Look and performance budgets for art | docs/ART_STYLE.md |
| Laptop setup and Git commands | docs/SETUP.md |
| Known problems | docs/BUGS.md |
| Phases and what ends each one | docs/ROADMAP.md |

Open only what the task needs. David is on Claude Pro, so usage is limited.

## Claude Code specifics
- Use Unity's official plugin and Pipeline package to control the Editor. SETUP.md has the commands and TASKS.md has their status.
- Before the first Editor operation of a session, confirm the right project is connected. If it isn't, say so and work on files only.
- After changing C#, let Unity compile and read the Console before saying the change works.
- Run one Unity Editor at a time. David's Mac has 8 GB of memory.
- When usage is running low, stop building and update docs/SESSION_HANDOFF.md first.
