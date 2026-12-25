# Autonomous progress

David authorised this work on 23 December 2026, 5:26 PM Melbourne, without a deadline. This file is the checkpoint: update it with every finished part.

**Still needs David's yes:** publishing, buying anything, paid usage, deleting work, overwriting the partner's work, real money features.

## Now
**In `main` since 26 December 2026:** steps 1 to 20 below, as 9cad1f8. Edit Mode 429 of 429 and Play Mode 135 of 137 passed on 51ad921. The two failures were faults in the tests. They passed after the repair in 6981c24, without a second full run. This replaces "not run" in steps 13 to 20.

**David's feedback of 24 December,** built in steps after "continue development for 3 more hours" (until 2:30 PM). What each point became is in FEEDBACK_24_DEC.md.
| | Step | Commit | In Unity |
|---|---|---|---|
| 1 | Reviews that name causes, better beds, steps of Kamar 2, sign choice | 42e6270 | Edit 387/387, Play 99/99 |
| 2 | Carrying by hand, storage with pictures | 5e14b59 | see the row of fd905b3 |
| 3 | Sari goes home after a no, a look at each sign | 97699b4 | see the row of fd905b3 |
| 4 | Main screen: apps, what to order, 2x | fd905b3 | Edit 400/400, Play 100/101. The failing test is corrected in 7ebb57e and passes on its own. No second full Play run. **Stable** |
| 5 | Warung Bu Sri | 638eac0 | see step 7 |
| 6 | What is locked and what it needs | 90869dd | see step 7 |
| 7 | Furniture in fixed places | 54daf07 | see step 9. The run of c1010f7 hung, most likely because of a test script on the Mac (not proven) |
| 8 | Tests that stop when a loop never ends | 0b3c662 | see step 9 |
| 9 | Small corrections from playing by hand | bdaf119 | 53917a5 with scene 7071981: Edit 416/416, Play 103/104. The failing test counted hidden furniture; it is rewritten in step 11 |
| 10 | Jiliani's models, choice of owner, rooms like Jiliani's Kamar 1, cream paint kept | 261b251, 256ec9c, 145cafb, 937db0e | see step 11 |
| 11 | Joined parts counted as drawn, words inside buttons, plant on a stool, goal mentions Bu Sri | c84da75 | 0f40dfb with import settings written by Unity: Edit 418/418, Play 121/122, hand checks good. The buttons for choosing the owner were too small |
| 12 | Import settings, larger buttons, shoes, chair, sleeping guest | bd7de52, scene f20cefc | Edit 419/419, Play 122/122. By hand still open: long words on buttons at 20:9, a guest walking past the chair |
| 13 | One colour picture for the room models | 2385e75 | not run |
| 14 | Mas Bagus with Jiliani's model, and more of the lines from pull request 3 | c00829e, 217d313 | not run |
| 15 | Main screen, conversations and phone in Jiliani's style | 95404f9, 050d521, a1ba37c | not run. Expected with steps 13 and 14: Edit 419, Play 126, with Build Neighbourhood |
| 16 | Words for what is held, stored and to be bought (David, 24 December) | the commit after 5ac1f34 | not run, same counts as step 15 |
| 17 | Towels, sheets and lists: an id that was in Texts.txt twice, with a test | c149688 | c0cd65b stopped in Build Neighbourhood because of it. Expected: Edit 420, Play 126 |
| 18 | Jiliani's pull requests 10 to 17: live game, shared colours for its models, faces, phone, storage list | 8bbc98a, fa5b20b, 8ea3271, 4a70b97, 8f4195e | not run. Expected: Edit 420, Play 128, with Build Neighbourhood |
| 19 | Modern room and Dimas' uniform from the second star | the commit after 3b3f83e | Edit 423 pass outside Unity. Not run in Unity. Expected: Edit 423, Play 133, with Build Neighbourhood |
| 20 | Bantuan keluarga, poses of guests, corrected tests, first batch of the specialist team (f0714e6) | the merge of f0714e6 | Edit 429 pass outside Unity. Not run in Unity. Expected: Edit 429, Play 137, with Build Neighbourhood |

**Waits for David's yes:** the layout plan (PLAN_LAYOUT.md) and the land of the warung, which still needs a plan.

### Earlier
**The batch "a clear first hour, ready for the phone"** (approved 23 December, 11:10 PM) is done and checked in Unity: aab65c5 with scene 4bbb34b, 350 Edit Mode and 93 Play Mode tests.

### Tonight
David, 24 December, 1:35 AM: "continue development overnight see you in the morning". These need no art, no phone and no decision from David. One tested commit each.
| | Step | Commit |
|---|---|---|
| 1 | Sounds for money, bell, requests, broom and street, with a volume button on the pause screen. Calculated by `Core/SoundMaker.cs`, so there is no licence to check | 0021c97, bell corrected in 019a99b |
| 2 | Staff bring towels and sweep, depending on their level | 7a7fe86, promises corrected in 019a99b |
| 3 | Finance page: tax and its date, wages, other costs, net profit | 430acfc |
| 4 | "Keluhan minggu ini" on the phone | 641643a |
| 5 | Phone apps that open step by step, without hiding anything in old saves | 5a69086, clearer mark in eaab815 |
| 6 | Automatic ordering of supplies | c21a64e, easier to find in eaab815 |

All six are done and checked in Unity: **6be5c07 is the stable version** (374 Edit Mode and 97 Play Mode tests, and by hand). Nobody has listened to the sounds yet.

**Not tonight:** Kamar 9 or more, camera or architecture, bed models, guest types, group bookings, merging, installing Android support, buying anything.

### Before that
- **Phase:** 0 to 8 are done and checked in Unity. No new content after this without David. What is left is balancing, testing, performance and corrections.
- **The stable commit of phases 0 to 8:** 5a514d5 with scene 7f6efd7 (Unity on David's Mac: 341 Edit Mode and 90 Play Mode tests, no Console errors, checks by hand). Before it: d023133 with scene 2ecf96f, and 4b682e6 with scene cf7c8eb, phases 0 to 6.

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
| **aab65c5** (family land, icons, calmer screen, scene 4bbb34b) | rule tests pass | Edit 350/350, Play 93/93, by hand |
| 7a7fe86 (sounds and staff help) | Edit 358/358 | Edit 358/358, two Play Mode tests failed and were corrected |
| 019a99b (all six steps, scene 127dbed) | Edit 374/374 | Edit 374/374, Play 95/96. News about an app came before the guest's answer; corrected in eaab815 |
| **6be5c07** (eaab815 with its scene) | Edit 374/374 | First run: Edit 374/374, Play 96/97, the food stall test failed once. Second run: Edit 374/374, Play 97/97, by hand |
| after it (fixed frame time in that test) | compiles | not run |

## Outstanding
- Not seen by hand: the truck since parts are joined, and curtains in Kamar 8.
- Not tested: a real phone, an Android build, performance.
- Known and small: see SESSION_HANDOFF.md.

## How to continue after an interruption
1. Read this file, then SESSION_HANDOFF.md, and fetch `claude/project-thread-fg436x`.
2. Continue with "Current task". The full order from David is in the project chat of 23 December, 5:26 PM.
3. Code can be compiled and the rules tested without Unity: `Core` has no engine references, so its files and `Tests/EditMode` run as an ordinary .NET project with NUnit. Scenes and Play Mode tests need Unity on the Mac.
4. Scene changes come from `Hotel Juragan > Build Neighbourhood`, run on the Mac.
