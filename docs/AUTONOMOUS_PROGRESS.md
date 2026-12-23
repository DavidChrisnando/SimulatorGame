# Autonomous progress

David authorised this work on 23 December 2026, 5:26 PM Melbourne, without a deadline. This file is the checkpoint: update it with every finished part.

**Still needs David's yes:** merging into `main`, publishing, buying anything, paid usage, deleting work, overwriting the partner's work, real money features.

## Now
- **Phase:** all of 0 to 8 are written. 4 to 6 pass all Unity tests, 7 and 8 have to run in Unity next.
- **Current task:** edge cases, corrections from the Unity checks, performance and documentation.
- **Latest stable commit:** 3c18c65 with scene ed9c5ed, phases 0 to 3 (Unity on David's Mac: 287 Edit Mode and 68 Play Mode tests, and checks by hand).
- **Stable by automatic tests:** 4b682e6 with scene cf7c8eb, phases 0 to 6 (321 Edit Mode and 72 Play Mode tests). By hand only the stairs and the rails upstairs are checked so far.

## The phases
| Phase | What | Status |
|---|---|---|
| 0 | Hajatan fixes: vehicles stay 3 seconds, the waiting guest at the gate, larger Dipesan (f921366) | Done in Unity |
| 1 | Booking pays 20% more and always shows its risk. The goal line puts the most urgent task first, with its time and how many more wait. Quick beds from cleaning level 4 | Done in Unity |
| 2 | Land west of Kamar 3 (Rp1.200.000) and Kamar 4 (Rp1.800.000 in three steps), and screens that work with more rooms | Done in Unity |
| 3 | Kamar mandi dalam (Rp900.000, Rp25.000 more a night), and a base for more room upgrades. Other upgrades from the list wait until they have a use, such as soundproofing once guests are noisy | Done in Unity |
| 4 | Second floor: reinforcement 1.500.000, stairs 2.500.000, Kamar 5 and 6 for 2.000.000 each. Starts with four rooms and an average of 4,0. The view follows the floor the owner is on, so no extra button is needed | All Unity tests pass (4b682e6). Checks by hand are partly done |
| 5 | Second star: 4 rooms, a fan or AC in each, 2 private bathrooms, 4.3 from the latest 10 reviews. It brings guests whose office pays more | All Unity tests pass (4b682e6). Checks by hand are partly done |
| 6 | Dimas the receptionist and Pak Joko the technician, hired in the app Tim. The app Kamar shows what happens in each room, calls the technician and gives Sari a priority. Electricity, water and WiFi fail now and then, and a noisy guest keeps another one awake: ask for quiet, move the guest, or give some money back | All Unity tests pass (4b682e6). Checks by hand are partly done |
| 7 | Seven fixed places with three styles each: garden, bench, lights, wall paint, terrace floor, roadside sign and curtains. Each has a small benefit, another style costs 25%, and building never changes a choice. PLACEHOLDERS.md is now a full guide for the partner | Written, rule tests pass, not checked in Unity. Needs Build Neighbourhood |
| 8 | A longer second floor with Kamar 7 and 8, a food stall in three levels, parking as an eighth decoration, the third star with a real reception, and bookings for a trip every 4 days. Simulated in ECONOMY.md: a ninth room would find too few guests | Written, rule tests pass, not checked in Unity. Needs Build Neighbourhood |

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
| 4b682e6 (corrections, scene cf7c8eb) | compiles | Edit 321/321, Play 72/72, stairs by hand |
| phase 7 | Edit 330/330 | waiting |
| phase 8 | Edit 341/341 | waiting |
| goals and tests after phase 8 | Edit 341/341 | waiting, Play 78 expected |

## Outstanding
- Not tested: a real phone, an Android build, performance.
- Known and small: see SESSION_HANDOFF.md.

## How to continue after an interruption
1. Read this file, then SESSION_HANDOFF.md, and fetch `claude/project-thread-fg436x`.
2. Continue with "Current task". The full order from David is in the project chat of 23 December, 5:26 PM.
3. Code can be compiled and the rules tested without Unity: `Core` has no engine references, so its files and `Tests/EditMode` run as an ordinary .NET project with NUnit. Scenes and Play Mode tests need Unity on the Mac.
4. Scene changes come from `Hotel Juragan > Build Neighbourhood`, run on the Mac.
