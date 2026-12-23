# Autonomous progress

David authorised this work on 23 December 2026, 5:26 PM Melbourne, without a deadline. This file is the checkpoint: update it with every finished part.

**Still needs David's yes:** merging into `main`, publishing, buying anything, paid usage, deleting work, overwriting the partner's work, real money features.

## Now
**David approved the batch "a clear first hour, ready for the phone" on 23 December, 11:10 PM:** family land, icons above the doors, a calmer screen, stars apart from reviews, a goal line with two choices, faster cleaning, and settings for a phone. No new rooms. All of it is written, and 350 rule tests pass outside Unity. **It hasn't run in Unity yet.** Not covered by the approval: installing Android support, the package name, merging. The points below are about the version before it.
- **Phase:** 0 to 8 are done and checked in Unity. No new content after this without David. What is left is balancing, testing, performance and corrections.
- **Current task:** a long natural game on the Mac with 5a514d5, and corrections from it. No new code before its results.
- **Latest stable commit:** 5a514d5 with scene 7f6efd7 (Unity on David's Mac: 341 Edit Mode and 90 Play Mode tests, no Console errors, checks by hand). Before it: d023133 with scene 2ecf96f, and 4b682e6 with scene cf7c8eb, phases 0 to 6.
- **Ready but not in this version:** shorter goal lines, see "Outstanding".

## The phases
| Phase | What | Status |
|---|---|---|
| 0 | Hajatan fixes: vehicles stay 3 seconds, the waiting guest at the gate, larger Dipesan (f921366) | Done in Unity |
| 1 | Booking pays 20% more and always shows its risk. The goal line puts the most urgent task first, with its time and how many more wait. Quick beds from cleaning level 4 | Done in Unity |
| 2 | Land west of Kamar 3 (Rp1.200.000) and Kamar 4 (Rp1.800.000 in three steps), and screens that work with more rooms | Done in Unity |
| 3 | Kamar mandi dalam (Rp900.000, Rp25.000 more a night), and a base for more room upgrades. Other upgrades from the list wait until they have a use, such as soundproofing once guests are noisy | Done in Unity |
| 4 | Second floor: reinforcement 1.500.000, stairs 2.500.000, Kamar 5 and 6 for 2.000.000 each. Starts with four rooms and an average of 4,0. The view follows the floor the owner is on, so no extra button is needed | Done in Unity |
| 5 | Second star: 4 rooms, a fan or AC in each, 2 private bathrooms, 4.3 from the latest 10 reviews. It brings guests whose office pays more | Done in Unity |
| 6 | Dimas the receptionist and Pak Joko the technician, hired in the app Tim. The app Kamar shows what happens in each room, calls the technician and gives Sari a priority. Electricity, water and WiFi fail now and then, and a noisy guest keeps another one awake: ask for quiet, move the guest, or give some money back | Done in Unity |
| 7 | Seven fixed places with three styles each: garden, bench, lights, wall paint, terrace floor, roadside sign and curtains. Each has a small benefit, another style costs 25%, and building never changes a choice. PLACEHOLDERS.md is now a full guide for the partner | All Unity tests and the main checks by hand pass (d023133) |
| 8 | A longer second floor with Kamar 7 and 8, a food stall in three levels, parking as an eighth decoration, the third star with a real reception, and bookings for a trip every 4 days. Simulated in ECONOMY.md: a ninth room would find too few guests | All Unity tests and the main checks by hand pass (d023133) |

## Test results
| Commit | Outside Unity | In Unity |
|---|---|---|
| 64cded7 | all pass | Edit 259/259, Play 64/64, by hand |
| f921366 | Edit 259/259 | inside 3c18c65 |
| d08c82b (phase 1) | Edit 269/269 | Edit 269/269, Play 65/65 |
| ca2464e (phase 2) | Edit 277/277 | inside 3c18c65 |
| 3c18c65 (phase 3) | Edit 287/287 | Edit 287/287, Play 68/68, by hand |
| phase 4 | Edit 295/295 | inside 4b682e6 |
| b61ce25 (phase 5) | Edit 299/299 | inside 4b682e6 |
| 6ebfe14 (phase 6) | Edit 321/321 | Edit 321/321, Play 69/72: two wrong tests, and the stairs stopped people |
| 4b682e6 (corrections, scene cf7c8eb) | compiles | Edit 321/321, Play 72/72, by hand |
| phase 7 | Edit 330/330 | inside d023133 |
| phase 8 | Edit 341/341 | inside d023133 |
| d023133 (phases 7 and 8, scene 2ecf96f) | Edit 341/341 | Edit 341/341, Play 78/78 |
| 691f7b7 (signs and shadows, scene bf290c4) | compiles | Edit 341/341, Play 83/84. The one failure was the test, which tapped the old row; corrected in 12f61b7 |
| fa6e36a (joined parts) | compiles | tested together with the next one |
| f255015 (calmer room signs, scene 7f6efd7) | compiles | Edit 341/341, Play 88/89. The one failure was a test that counted signs that had faded out; corrected in b81624b |
| **5a514d5** (signs for each floor, scene 7f6efd7) | rule tests pass | Edit 341/341, Play 90/90, by hand |

## Outstanding
- Two late reminders in the goal line, for a guest at the table and for a broken fan or AC, need a fourth line when "(juga Kamar 8)" follows, and that line is cut off. Calculated, not seen. Shorter words are ready and wait for the long game.
- Not seen by hand: the truck since parts are joined, and curtains in Kamar 8.
- Not tested: a real phone, an Android build, performance.
- Known and small: see SESSION_HANDOFF.md.

## How to continue after an interruption
1. Read this file, then SESSION_HANDOFF.md, and fetch `claude/project-thread-fg436x`.
2. Continue with "Current task". The full order from David is in the project chat of 23 December, 5:26 PM.
3. Code can be compiled and the rules tested without Unity: `Core` has no engine references, so its files and `Tests/EditMode` run as an ordinary .NET project with NUnit. Scenes and Play Mode tests need Unity on the Mac.
4. Scene changes come from `Hotel Juragan > Build Neighbourhood`, run on the Mac.
