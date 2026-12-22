# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, 4:15 AM Melbourne, by Claude

## Autonomous session
A second session runs until 1:00 PM on 23 December, Melbourne time. No merges, purchases, Unity installation changes or publishing. Ads are only simulated.

## Where things stand
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. PROGRESS.md lists what works and at which commit it was tested.
- **43574a9 is the stable version to return to.** In Unity on David's Mac all 185 Edit Mode tests pass there. Of the 46 Play Mode tests, 45 passed at 16c6f9e, and the one that failed passes at 43574a9. The only difference is the name screen, so the 45 weren't repeated. The hand checks found no failures.
- **David gave new feedback at 2:44 AM.** FEEDBACK_23_DEC.md has the list, the choices and the state of each part. It comes before the rest of the brief.
- **Newest polish, not run in Unity yet:** the goal on the left below Lewati, so the hotel's name on the banner stays free, and readable baskets in Pilah Cucian. The scene must be rebuilt. Everything else passed the hand checks at 92a9e1b, with 46 of 47 Play Mode tests. The last one only tapped too early and was corrected in e44e638.
- **A first-time game by simulated touch** in the Editor went well: never stuck, clean Console. Pinch zoom, pause, Main Baru, breakfast orders, refilling paper and delivering a towel work that way too. With the keyboard, answers in a conversation still need the mouse.
- **Limits of the arrow's test:** 20:9, the panels and a new game facing south were checked with its old shape, and the camera was turned in 12 steps. In one direction it overlaps the OK sign of a room but stays readable.
- **Pace:** not measured in Unity since the easier start. Simulated, Kamar 2 comes on day 13 to 15, about a minute per day, so earlier than David's 30 minutes. Details in ECONOMY.md.
- **Sari costs a fast player about 7% of the income** and brings no extra guests (ECONOMY.md). The wage stays until David has played.
- **An e-wallet is left out on purpose,** see "Bank account" in ECONOMY.md.
- The project uses Unity 6000.3.31f1. Scene Fusion is on pull request 4 and isn't part of this branch.
- The partner's colours and dialogue are on pull requests 2 and 3, waiting for the updates in PARTNER_TASKS.md.

## Not tested
A real phone, an Android build, performance.

## Risks
- David's Mac had about 11 GB of free disk space at last check. Android Build Support needs at least 7 GB.
- The save grows by about 1.3 KB per game day (ARCHITECTURE.md). Writing it hasn't been timed on a phone.
- The old 6.7 project "Simulator Game" is not the game project. Never open it in 6000.3.31f1.

## Next actions
1. Run the written parts in Unity (list above).
2. The next open row in FEEDBACK_23_DEC.md.
3. David playtests (T-17). PLAYTEST.md has the route and the questions.
