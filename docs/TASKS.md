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
T-11 and T-12 need a small update for the new direction before T-15. Instructions for T-11 to T-21 are in [PARTNER_TASKS.md](PARTNER_TASKS.md).

| ID | Task | Status | Waiting on |
|---|---|---|---|
| T-03 | Install Unity 6000.3.31f1, clone the repository and open HotelMain without errors (SETUP.md, steps 1 and 2) | Open | T-06 |
| T-11 | Colour palette and mood board for the rundown penginapan | Open | |
| T-12 | First dialogue for the receptionist and the first guest | Open | |
| T-15 | Phone screen sketches for money, booking and cleaning | Open | T-11 for colours |
| T-16 | The hotel owner, the character the player controls, in Blender and tested in Unity | Open | T-11 for colours |
| T-19 | The first guest in Blender | Blocked | T-16 |
| T-20 | Icons for the breakfast mini-game: 4 foods and 4 drinks | Open | T-11 for colours, and the prototype in `main` |
| T-21 | Sari the cleaner, a character in Blender, and a check of her words | Blocked | T-16 |
| T-25 | Interface style from David's pictures: dark green panels, a coral action button, white cards with green progress bars, icons next to words. Decide with David first, because it changes T-11 | Open | T-11 |
| T-26 | Icons for the badges above the doors: dirty, being cleaned, towel, hot, broken. Later also floor buttons | Open | T-25 |

T-11 and T-12 don't need Unity, so they can start before T-03 is finished.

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
| T-02 | Scene Fusion workaround (B-01). Written and tested alone, on branch `scene-fusion-setup`. Not on `main` yet | Claude | Review | |
| T-04 | Test Scene Fusion with both people | David, partner | Blocked | T-02, T-03 |
| T-13 | Version 0.1 and the first part of 0.2, on pull request 1. Everything up to 8e0c3de is tested in Unity | Claude | Review | David's playtest (T-17) |
| T-27 | The brief of 22 December, first part: cleaning as a job with a time, and skills (BRIEF_AUDIT.md). Tested in Unity at 6c326ad, except for Sari's walk | Claude | Review | David's playtest (T-17) |
| T-28 | The brief's next part: a fan to buy, guests who ask for one, and a fan that breaks. Written, not yet run in Unity | Claude | Doing | |
| T-24 | The joystick covers part of the PENGINAPAN sign, seen from the table. Move or shrink one of them | Claude | Open | David's playtest (T-17) |
| T-29 | Before the phone build, remove the small memory use in every frame. The simple part is written (levels, jobs, skills and the action button). Measure again, then look at the info panel at a door, which still makes its words in every frame | Claude | Open | |
| T-09 | Free disk space on the Mac, add Android Build Support, and run an empty test build on a phone | Claude, David | Open | |

## Open decisions
| Decision | Who | Notes |
|---|---|---|
| Live collaboration tool | David | Scene Fusion if it proves reliable with two people. Otherwise Git with one scene owner at a time |
| Subtitle | David | "Dari Kamar Kos Jadi Hotel Bintang Lima" for now. Claude suggests one without "Kos", to stand apart from the reference game |
