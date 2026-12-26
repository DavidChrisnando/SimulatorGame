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

## Partner
Do these from top to bottom, one pull request each. The rules for this week are in [WEEK_HANDOVER.md](WEEK_HANDOVER.md). Full instructions are in [PARTNER_TASKS.md](PARTNER_TASKS.md).

| ID | Task | Status | Waiting on |
|---|---|---|---|
| T-41 | **Do this first:** play today's version from `main`, and say what you think of the light, street, characters and screens | Open | |
| T-45 | Run the full test of `main` in Unity, and write down the results | Open | |
| T-42 | Model the hotel sign at the gate and the reception desk, in place of the simple boxes | Open | |
| T-43 | Draw the title, the evening recap and the four mini-game screens | Open | |
| T-44 | Make the two sitting guests lighter: about 2,000 triangles instead of 4,200 | Open | |
| T-40 | Read the new words of the afternoons and evenings: guests' stories, Pak RT's request, tea, the cat and the rain | Open | |
| T-46 | If time is left: model Bu Tini from the pink house and Mas Ujang the mechanic, with a few lines each | Open | |

An open pull request from a `partner/` branch counts as finished for her, even if this table still says Open. Go on with the next task.

**Handed in on 26 December 2026.** The partner is finished with these, and they are in `main` since 27 December. The full test in Unity is still open.
| ID | Work | Pull request |
|---|---|---|
| T-21 | Words for Sari, and an own thank-you for the towel | [29](https://github.com/DavidChrisnando/SimulatorGame/pull/29) |
| T-38 | Words for the free looks in Hias | [30](https://github.com/DavidChrisnando/SimulatorGame/pull/30) |
| T-36 | The yard: grey paving, the places of the pots, a banana plant and a flower bed | [31](https://github.com/DavidChrisnando/SimulatorGame/pull/31) |
| T-20 | Eight icons for the breakfast mini-game | [32](https://github.com/DavidChrisnando/SimulatorGame/pull/32) |
| T-26 | Twelve icons above the doors and on the screen | [33](https://github.com/DavidChrisnando/SimulatorGame/pull/33) |

**Finished and in `main` since 26 December 2026**
| ID | Work | Pull request | In the game |
|---|---|---|---|
| ART-01 | Kamar 1 in Blender and the first playtest | [6](https://github.com/DavidChrisnando/SimulatorGame/pull/6), with [5](https://github.com/DavidChrisnando/SimulatorGame/pull/5) | Yes. What became of the playtest is in [FEEDBACK_24_DEC.md](FEEDBACK_24_DEC.md) |
| T-03 | Unity 6000.3.31f1 on her Mac. She plays the game there | | |
| T-11 | Colours and mood board | [2](https://github.com/DavidChrisnando/SimulatorGame/pull/2) | Yes |
| T-12 | First dialogue | [3](https://github.com/DavidChrisnando/SimulatorGame/pull/3) | Partly: the lines that fit the present game |
| T-15, T-25 | Phone screens, and with them the interface style. David chose hers | [7](https://github.com/DavidChrisnando/SimulatorGame/pull/7) | Yes |
| T-16 | The owner as a girl and a boy | [8](https://github.com/DavidChrisnando/SimulatorGame/pull/8) | Yes |
| T-19 | The first guest, Mas Bagus | [9](https://github.com/DavidChrisnando/SimulatorGame/pull/9) | Yes |
| T-30 | The modern room | [10](https://github.com/DavidChrisnando/SimulatorGame/pull/10) | Yes, from the second star. The game keeps its own walls and AC |
| T-31 | Pak RT, Bu Sri and Sari | [11](https://github.com/DavidChrisnando/SimulatorGame/pull/11) | Yes |
| T-32 | The spring bed in soft gold | [12](https://github.com/DavidChrisnando/SimulatorGame/pull/12) | Yes |
| T-33 | Dimas and Pak Joko | [13](https://github.com/DavidChrisnando/SimulatorGame/pull/13) | Yes. His hotel uniform is a free choice from the second star |
| T-34 | The phone with nine icons | [14](https://github.com/DavidChrisnando/SimulatorGame/pull/14) | Yes |
| | Lantern, plant pot and door mat for Kamar 1 | [16](https://github.com/DavidChrisnando/SimulatorGame/pull/16) | Yes |
| | Her own version of the game: women guests, sitting and sleeping guests, the bathroom, breakfast displays | [17](https://github.com/DavidChrisnando/SimulatorGame/pull/17) | Yes |

"In the game" means that it is in the version that passed the tests in Unity, see SESSION_HANDOFF.md. Nothing has been seen on a phone yet.

## David
| ID | Task | Status | Waiting on |
|---|---|---|---|
| T-10 | Review the version 0.1 values in ECONOMY.md. The prototype uses them unless changed | Review | |
| T-05 | Review these documents | Review | |
| T-17 | Playtest the game with PLAYTEST.md and note what is confusing or boring. The version in `main` is ready on the Mac | Open | |
| T-18 | Choose the first three guest types, together with the partner | Open | |

## Claude and technical work
| ID | Task | Owner | Status | Waiting on |
|---|---|---|---|---|
| ART-LIGHT | [Shared graphics and lighting notes](art/cozy-lighting/README.md) for David and Jiliani. In the game: warmer light, the lantern at Kamar 1, lit evening windows, soft shadows, and the yard with a stone path and terrace pots | Claude | Done | |
| T-02 | Bring Scene Fusion and its workaround (B-01) into `main` | Claude | Review | David's approval of the pull request |
| T-04 | Test Scene Fusion with both people. Works according to David, and his logs are clean. Still to confirm: renaming, rejoining and moving around the scene | David, partner | Review | |
| T-35 | The next version: title, hotel name, evening recap and mini-games in the partner's style, and two cards on the main screen that touch each other. In `main` and tested | Claude | Done | |
| T-37 | Start simple: what came by itself becomes a free choice in Hias (OPTIONAL_UPGRADES.md) | Claude | Done | |
| T-39 | Tell the player clearly when everything for a star is ready: one message and a mark on the phone. In `main` and tested | Claude | Done | |
| T-28 | The brief's next parts, one at a time. The list and the suggested first one are in BRIEF_AUDIT.md | Claude | Open | David's playtest (T-17) |
| T-24 | The joystick covers part of the PENGINAPAN sign, seen from the table. Move or shrink one of them | Claude | Open | David's playtest (T-17) |
| T-29 | Before the phone build, make fewer small objects in every frame. Allocations for each Update call, measured in the Editor at c0cce9a: GameScreen 9 standing and 3 cleaning (it was 22 and 14), FollowCamera 1, the others 0. What is left is mostly the info panel at a door | Claude | Open | |
| T-09 | Free disk space on the Mac, add Android Build Support, and run an empty test build on a phone | Claude, David | Open | |

## Open decisions
| Decision | Who | Notes |
|---|---|---|
| Live collaboration tool | David | Scene Fusion if it proves reliable with two people. Otherwise Git with one scene owner at a time |
| Subtitle | David | "Dari Kamar Kos Jadi Hotel Bintang Lima" for now. Claude suggests one without "Kos", to stand apart from the reference game |
