# Tasks

Status: `Open`, `Doing`, `Blocked`, `Review`, `Done`. Move finished work to PROGRESS.md once it is verified, and remove its row here.

## Phase 0
| ID | Task | Owner | Status | Waiting on |
|---|---|---|---|---|
| T-01 | Create a clean project in Unity 6000.3.31f1 on David's Mac, verify the Claude connection there and save a checkpoint | Claude | Doing | |
| T-02 | Test Scene Fusion alone in the new project (B-01) | David, Claude | Blocked | T-01 |
| T-03 | Install Unity 6000.3.31f1 on the partner's laptop | Partner | Open | |
| T-04 | Test Scene Fusion with both people | David, partner | Blocked | T-02, T-03 |
| T-05 | Review these documents | David | Review | |
| T-06 | Invite the partner to the GitHub repository | David | Open | Partner's GitHub username |
| T-07 | Add the new Unity project to the repository ("Add the Unity project" in SETUP.md) | Claude, David | Blocked | T-01 |
| T-14 | Open a fresh clone on both laptops without errors | David, partner | Blocked | T-03, T-06, T-07 |
| T-08 | Verify C# scripting, compiling and error reading through Claude Code | Claude | Blocked | T-01 |
| T-09 | Free disk space on the Mac, add Android Build Support, and run an empty test build on a phone | Claude, David | Blocked | T-01 |

## Phase 1, next
| ID | Task | Owner | Status | Waiting on |
|---|---|---|---|---|
| T-10 | Check the proposed starting cash and first upgrade in ECONOMY.md. The prototype uses them unless changed | David | Review | |
| T-11 | Collect reference photos and choose a colour palette | Partner | Open | |
| T-12 | Write first dialogue: greeting, booking, rejection, checkout, review | Partner | Open | |
| T-13 | Build the prototype. The code is written on `claude/project-thread-fg436x`. Next: compile it in Unity, build the hotel, run the tests, then play it | Claude | Doing | The Editor on David's Mac |

## Open decisions
| Decision | Who | Notes |
|---|---|---|
| Live collaboration tool | David | Scene Fusion if it proves reliable. Otherwise Git with one scene owner at a time |
| Final title | David | Current title is provisional |

## Usual responsibilities
- **David:** direction, approvals, economy, guest behaviour, balancing, monetisation, AI coordination
- **Partner:** hotel interior and exterior, characters, Indonesian dialogue, creative direction, interface feedback, playtesting, marketing content
- **Claude Code:** implementation, Editor tools, tests, debugging, documentation
- **Codex:** review, second opinion on bugs, testing, separate coding tasks
