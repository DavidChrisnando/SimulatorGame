# Session handoff

Rewrite this file at the end of every session. Keep it under one page and describe only the present.

**Updated:** 23 December 2026, 3:30 AM Melbourne, by Claude

## Autonomous session
A second session runs until 1:00 PM on 23 December, Melbourne time. No merges, purchases, Unity installation changes or publishing. Ads are only simulated.

## Where things stand
- Everything is on branch `claude/project-thread-fg436x`, pull request 1, unmerged. PROGRESS.md lists what works and at which commit it was tested.
- **f51713f is the stable version to return to.** In Unity on David's Mac all 198 automatic tests pass, and so do the hand checks.
- **David gave new feedback at 2:44 AM.** FEEDBACK_23_DEC.md has the list, the choices and the state of each part. It comes before the rest of the brief.
- **Written, not run in Unity yet:** Sari's priorities, the AC, the easier start without instalments, the shorter conversations, the hotel's name, the wrap-up of the day, and the storage with its laundry. The scene must be rebuilt for most of them. Rule tests outside Unity pass.
- **A first-time game by simulated touch** in the Editor went well: never stuck, clean Console. Pinch zoom, pause, Main Baru, breakfast orders, refilling paper and delivering a towel work that way too. With the keyboard, answers in a conversation still need the mouse.
- **Limits of the arrow's test:** 20:9, the panels and a new game facing south were checked with its old shape, and the camera was turned in 12 steps. In one direction it overlaps the OK sign of a room but stays readable.
- **Measured pace,** three games on earlier versions, always using Lewati: Kamar 2 was finished after 17.7, about 22.5 and 24.5 minutes. Cleaning now takes 8 seconds instead of 3, which adds about 5 seconds to a day with one room. Details in ECONOMY.md. Those games had the old, harder start.
- **Sari costs a fast player about 7% of the income** and brings no extra guests (ECONOMY.md). The wage stays until David has played.
- **Cash or wallet payment is left out on purpose.** With free instant transfers and one number, "Bisa dipakai", it only adds a tap. It becomes a real choice when a wallet has a cost or a benefit, such as a fee, a delay or guests who only pay by QR. The direction document unlocks it at level 3, together with a bank account and deposits.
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
