# Tasks

Status: `Open`, `Doing`, `Blocked`, `Review`, `Done`. Move finished work to PROGRESS.md once it is verified, and remove its row here. Within each table, do the tasks from top to bottom.

## Who decides what
| | David | Partner |
|---|---|---|
| **Direction** | Priorities and final decisions | Art style and humour |
| **Game** | Gameplay rules, guest behaviour, progression, economy, monetisation | Playtesting |
| **Characters** | Approves the cast list | Designs them, and models them in Blender with Claude |
| **Hotel** | Which rooms and upgrades exist | Colours, furniture and decoration |
| **Interface** | What information is shown | Layout, icons and wording |
| **Dialogue** | Which events trigger it | All Bahasa Indonesia text |
| **Technical** | Unity code, builds and GitHub, with Claude | Exporting finished models for Unity |
| **Business** | Store account and business setup | Screenshots, videos and social content |

**Claude Code** does implementation, Editor tools, tests, debugging and documentation. **Codex** does reviews, second opinions and separate coding tasks.

## Partner: next steps
Approved by David on 24 December 2026. Do these in order, one pull request each. Instructions are in [PARTNER_TASKS.md](PARTNER_TASKS.md#next-steps).

| ID | Task | Status | Waiting on |
|---|---|---|---|
| T-30 | The modern room in Blender: all its furniture as separate objects | Finished, in pull request 10 | |
| T-31 | Pak RT, Bu Sri and Sari in Blender: simpler shapes, same look | Finished, in pull request 11 | |
| T-32 | The spring bed: a new design that isn't green | Finished, in pull request 12 | |
| T-33 | Dimas and Pak Joko: design them, then make them in Blender | Finished, in pull request 13 | |
| T-34 | The phone: home screen, one app page and icons | Finished, in pull request 14 | |

**A step with an open pull request is finished for the partner,** even if this table still says Open. Go on with the next one. These rows change to Review and Done on `main`, so her branches don't need to edit this file.

**Finished by the partner and waiting to go into the game.** None of these pull requests is merged yet.

| ID | Work | Pull request |
|---|---|---|
| ART-01 | Kamar 1 in Blender and the first playtest | [6](https://github.com/DavidChrisnando/SimulatorGame/pull/6) |
| T-11 | Colours and mood board, with the starting palette | [2](https://github.com/DavidChrisnando/SimulatorGame/pull/2) |
| T-12 | First dialogue, fitted to one simple room | [3](https://github.com/DavidChrisnando/SimulatorGame/pull/3) |
| T-15 | Phone screens and character drawings | [7](https://github.com/DavidChrisnando/SimulatorGame/pull/7) |
| T-16 | The owner as a girl and a boy | [8](https://github.com/DavidChrisnando/SimulatorGame/pull/8) |
| T-19 | The first guest, Mas Bagus | [9](https://github.com/DavidChrisnando/SimulatorGame/pull/9) |

## Partner
T-11 and T-12 need a small update for the new direction before T-15. Instructions for T-11 to T-21 are in [PARTNER_TASKS.md](PARTNER_TASKS.md).

| ID | Task | Status | Waiting on |
|---|---|---|---|
| ART-01 | [Jelly’s first playtest and Kamar 1 in Blender](art/kamar-01/README.md) | Open | Read [progress](art/kamar-01/notes.md) first. Compare starter, messy and upgraded views with the T-11 palette from PR #2. |
| T-03 | Install Unity 6000.3.31f1, clone the repository and open HotelMain without errors (SETUP.md, steps 1 and 2) | Open | T-06 |
| T-11 | Colour palette and mood board for one simple room that grows into a modern hotel | Review | |
| T-12 | First dialogue for the receptionist and the first guest | Doing | |
| T-15 | Phone screen sketches for money, booking and cleaning | Open | T-11 for colours |
| T-16 | The hotel owner, the character the player controls, in Blender and tested in Unity | Open | T-11 for colours |
| T-19 | The first guest in Blender | Blocked | T-16 |
| T-20 | Icons for the breakfast mini-game: 4 foods and 4 drinks | Open | T-11 for colours, and the prototype in `main` |
| T-21 | Sari the cleaner, a character in Blender, and a check of her words | Blocked | T-16 |
| T-25 | Interface style from David's pictures: dark green panels, a coral action button, white cards with green progress bars, icons next to words. Decide with David first, because it changes T-11 | Open | T-11 |
| T-26 | Icons above the doors and on the screen. The game has simple drawings of its own now; PLACEHOLDERS.md says how to replace them | Open | T-25 |

**This table is older.** For T-11 to T-19, the lists under "Partner: next steps" count.

## David
| ID | Task | Status | Waiting on |
|---|---|---|---|
| T-10 | Review the version 0.1 values in ECONOMY.md. The prototype uses them unless changed | Review | |
| T-05 | Review these documents | Review | |
| T-17 | Playtest the game with PLAYTEST.md and note what is confusing or boring | Open | |
| T-18 | Choose the first three guest types, together with the partner | Open | |

## Claude and technical work
| ID | Task | Owner | Status | Waiting on |
|---|---|---|---|---|
| ART-LIGHT | [Shared graphics and lighting notes](art/cozy-lighting/README.md) for David and Jiliani in `docs/art/cozy-lighting/`, linked from CLAUDE.md and ART_STYLE.md | Codex | Review | Compare the concept with Kamar 1. Unity and Blender work remain separate. |
| T-02 | Scene Fusion workaround (B-01). Written and tested alone, on branch `scene-fusion-setup`. Not on `main` yet | Claude | Review | |
| T-04 | Test Scene Fusion with both people | David, partner | Blocked | T-02, T-03 |
| T-13 | Version 0.1 and the first part of 0.2, on pull request 1. All phases of the autonomous plan pass the Unity tests and checks by hand (5a514d5, see AUTONOMOUS_PROGRESS.md) | Claude | Review | David's playtest (T-17) |
| T-28 | The brief's next parts, one at a time. The list and the suggested first one are in BRIEF_AUDIT.md | Claude | Open | David's playtest (T-17) |
| T-24 | The joystick covers part of the PENGINAPAN sign, seen from the table. Move or shrink one of them | Claude | Open | David's playtest (T-17) |
| T-29 | Before the phone build, make fewer small objects in every frame. Allocations for each Update call, measured in the Editor at c0cce9a: GameScreen 9 standing and 3 cleaning (it was 22 and 14), FollowCamera 1, the others 0. What is left is mostly the info panel at a door | Claude | Open | |
| T-09 | Free disk space on the Mac, add Android Build Support, and run an empty test build on a phone | Claude, David | Open | |

## Open decisions
| Decision | Who | Notes |
|---|---|---|
| Live collaboration tool | David | Scene Fusion if it proves reliable with two people. Otherwise Git with one scene owner at a time |
| Subtitle | David | "Dari Kamar Kos Jadi Hotel Bintang Lima" for now. Claude suggests one without "Kos", to stand apart from the reference game |
